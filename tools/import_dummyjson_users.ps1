<#
.SYNOPSIS
    Imports 50 sample development/test users from https://dummyjson.com/users?limit=50
    into the QueueSense SQL Server LocalDB Register table.

.DESCRIPTION
    - Requires App_Data/migrations/001_user_module_additive.sql to have been applied.
    - Deduplicates strictly by normalized email (preserves existing records).
    - Marks every imported/matching DummyJSON row with IsDemo=1, ExternalSource='DummyJSON'.
    - Never stores or prints DummyJSON sample passwords; generates a unique random
      PBKDF2-SHA256 hash per row so demo accounts cannot be accessed with public passwords.
    - Never overwrites genuine user records (IsDemo=0) if emails collide.
#>
param(
    [Parameter(Mandatory=$true)]
    [string]$MdfPath,
    [string]$DatabaseName = "QueueSenseDemoImport",
    [string]$ApiUrl = "https://dummyjson.com/users?limit=50",
    [switch]$DetachOnComplete
)

$ErrorActionPreference = "Stop"

function New-UnusablePbkdf2Hash {
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $pwBytes = New-Object byte[] 32
    $salt = New-Object byte[] 16
    $rng.GetBytes($pwBytes)
    $rng.GetBytes($salt)
    $randomPw = [Convert]::ToBase64String($pwBytes) + "Aa1!"
    $pbkdf2 = New-Object System.Security.Cryptography.Rfc2898DeriveBytes(
        $randomPw, $salt, 100000, [System.Security.Cryptography.HashAlgorithmName]::SHA256)
    $hash = $pbkdf2.GetBytes(32)
    $pbkdf2.Dispose()
    $rng.Dispose()
    return "PBKDF2-SHA256`$100000`$" + [Convert]::ToBase64String($salt) + "`$" + [Convert]::ToBase64String($hash)
}

Write-Host "Fetching sample users from $ApiUrl ..."
$response = Invoke-RestMethod -Uri $ApiUrl -Method Get -TimeoutSec 30
if (-not $response.users -or $response.users.Count -eq 0) {
    throw "No users returned from DummyJSON API."
}

$resolvedMdf = (Resolve-Path $MdfPath).Path
$connStr = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=$resolvedMdf;Integrated Security=True;Initial Catalog=$DatabaseName;Connect Timeout=30"
$inserted = 0
$updatedDemo = 0
$skippedReal = 0

$con = New-Object System.Data.SqlClient.SqlConnection $connStr
try {
    $con.Open()
    foreach ($u in $response.users) {
        $email = ("" + $u.email).Trim().ToLowerInvariant()
        if ([string]::IsNullOrWhiteSpace($email)) { continue }

        $fullName = (("" + $u.firstName).Trim() + " " + ("" + $u.lastName).Trim()).Trim()
        if ($fullName.Length -gt 100) { $fullName = $fullName.Substring(0, 100) }
        $phone = ("" + $u.phone).Trim()
        if ($phone.Length -gt 15) { $phone = $phone.Substring(0, 15) }
        $extId = "" + $u.id

        $chk = $con.CreateCommand()
        $chk.CommandText = "SELECT Id, ISNULL(IsDemo, 0) AS IsDemo, ISNULL(ExternalSource, '') AS ExternalSource FROM dbo.Register WHERE LTRIM(RTRIM(LOWER(Email))) = @Email"
        $chk.Parameters.Add("@Email", [System.Data.SqlDbType]::NVarChar, 150).Value = $email
        $da = New-Object System.Data.SqlClient.SqlDataAdapter $chk
        $dt = New-Object System.Data.DataTable
        $da.Fill($dt) | Out-Null

        if ($dt.Rows.Count -gt 0) {
            $existingId = [int]$dt.Rows[0]["Id"]
            $existingIsDemo = [bool]$dt.Rows[0]["IsDemo"]
            $existingSource = "" + $dt.Rows[0]["ExternalSource"]
            if ($existingIsDemo -or $existingSource -eq "DummyJSON" -or $email.EndsWith("@x.dummyjson.com") -or $email.EndsWith("@dummyjson.com")) {
                $upd = $con.CreateCommand()
                $upd.CommandText = "UPDATE dbo.Register SET IsDemo = 1, ExternalSource = 'DummyJSON', ExternalId = @ExtId, Password = @Hash, AccountStatus = ISNULL(AccountStatus, 'Active'), UpdatedAt = GETDATE() WHERE Id = @Id"
                $upd.Parameters.Add("@ExtId", [System.Data.SqlDbType]::NVarChar, 50).Value = $extId
                $upd.Parameters.Add("@Hash", [System.Data.SqlDbType]::NVarChar, 255).Value = (New-UnusablePbkdf2Hash)
                $upd.Parameters.Add("@Id", [System.Data.SqlDbType]::Int).Value = $existingId
                $upd.ExecuteNonQuery() | Out-Null
                $updatedDemo++
            } else {
                $skippedReal++
            }
            continue
        }

        $ins = $con.CreateCommand()
        $ins.CommandText = @"
INSERT INTO dbo.Register(Name, Email, Phone, Password, Image, AccountStatus, IsDemo, ExternalSource, ExternalId, CreatedAt)
VALUES(@Name, @Email, @Phone, @Password, '', 'Active', 1, 'DummyJSON', @ExtId, GETDATE())
"@
        $ins.Parameters.Add("@Name", [System.Data.SqlDbType]::NVarChar, 100).Value = $fullName
        $ins.Parameters.Add("@Email", [System.Data.SqlDbType]::NVarChar, 150).Value = $email
        $ins.Parameters.Add("@Phone", [System.Data.SqlDbType]::NVarChar, 15).Value = $phone
        $ins.Parameters.Add("@Password", [System.Data.SqlDbType]::NVarChar, 255).Value = (New-UnusablePbkdf2Hash)
        $ins.Parameters.Add("@ExtId", [System.Data.SqlDbType]::NVarChar, 50).Value = $extId
        $ins.ExecuteNonQuery() | Out-Null
        $inserted++
    }

    $statsCmd = $con.CreateCommand()
    $statsCmd.CommandText = "SELECT SUM(CASE WHEN ISNULL(IsDemo,0)=0 THEN 1 ELSE 0 END) AS RealCnt, SUM(CASE WHEN ISNULL(IsDemo,0)=1 THEN 1 ELSE 0 END) AS DemoCnt FROM dbo.Register"
    $rdr = $statsCmd.ExecuteReader()
    if ($rdr.Read()) {
        Write-Host "Import complete. Inserted: $inserted | Updated existing demo: $updatedDemo | Skipped real collision: $skippedReal"
        Write-Host "Database totals -> Real users: $($rdr['RealCnt']) | Demo users: $($rdr['DemoCnt'])"
    }
    $rdr.Close()
} finally {
    if ($con.State -eq 'Open') { $con.Close() }
    if ($DetachOnComplete) {
        $mcon = New-Object System.Data.SqlClient.SqlConnection "Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True"
        $mcon.Open()
        $mcmd = $mcon.CreateCommand()
        $mcmd.CommandText = "IF DB_ID('$DatabaseName') IS NOT NULL BEGIN ALTER DATABASE [$DatabaseName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; EXEC sp_detach_db '$DatabaseName'; END"
        $mcmd.ExecuteNonQuery() | Out-Null
        $mcon.Close()
    }
}
