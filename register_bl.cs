using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class register_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        // Legacy-compatible methods (parameterized + proper disposal + PBKDF2 hashing)
        public void insert(string nm, string em, string pn, string pass, string img)
        {
            string storedPass = security_email_helper.IsHashedPassword(pass)
                ? pass
                : security_email_helper.HashPassword(pass);

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Register(Name, Email, Phone, Password, Image) " +
                    "VALUES(@Name, @Email, @Phone, @Password, @Image)", con))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = (nm ?? "").Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (em ?? "").Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 15).Value = (pn ?? "").Trim();
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = storedPass;
                    cmd.Parameters.Add("@Image", SqlDbType.NVarChar, -1).Value = (img ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Register ORDER BY Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectRealUsersOnly()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Register WHERE ISNULL(IsDemo, 0) = 0 ORDER BY Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectDemoUsersOnly()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Register WHERE ISNULL(IsDemo, 0) = 1 ORDER BY Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyId(int id)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Register WHERE Id = @Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public DataSet selectbyEmail(string eml)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Register WHERE LTRIM(RTRIM(LOWER(Email))) = LTRIM(RTRIM(LOWER(@Email)))", con))
            {
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (eml ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public void update(int id, string nm, string em, string pn, string pass, string img)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                string finalPass = (pass ?? "").Trim();
                if (finalPass == "")
                {
                    using (var getCmd = new SqlCommand("SELECT Password FROM dbo.Register WHERE Id = @Id", con))
                    {
                        getCmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        object existing = getCmd.ExecuteScalar();
                        finalPass = existing != null && existing != DBNull.Value ? existing.ToString() : "";
                    }
                }
                else if (!security_email_helper.IsHashedPassword(finalPass))
                {
                    finalPass = security_email_helper.HashPassword(finalPass);
                }

                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Register SET Name = @Name, Email = @Email, Phone = @Phone, Password = @Password, Image = @Image WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = (nm ?? "").Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (em ?? "").Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 15).Value = (pn ?? "").Trim();
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = finalPass;
                    cmd.Parameters.Add("@Image", SqlDbType.NVarChar, -1).Value = (img ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void delete(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.Register WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // =====================================================================
        // Enhanced Auth, Registration, Profile, Demo & Password Reset Methods
        // =====================================================================

        public bool registerEmailExists(string email, int excludeUserId = 0)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Register " +
                    "WHERE LTRIM(RTRIM(LOWER(Email))) = LTRIM(RTRIM(LOWER(@Email))) AND Id <> @ExcludeId", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (email ?? "").Trim();
                    cmd.Parameters.Add("@ExcludeId", SqlDbType.Int).Value = excludeUserId;
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public bool emailExistsAnyRole(string email, int excludeUserId = 0, int excludeBizId = 0)
        {
            string norm = (email ?? "").Trim().ToLowerInvariant();
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Register WHERE LTRIM(RTRIM(LOWER(Email))) = @Email AND Id <> @ExUser", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = norm;
                    cmd.Parameters.Add("@ExUser", SqlDbType.Int).Value = excludeUserId;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return true;
                }
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Business WHERE LTRIM(RTRIM(LOWER(Email))) = @Email AND Id <> @ExBiz", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = norm;
                    cmd.Parameters.Add("@ExBiz", SqlDbType.Int).Value = excludeBizId;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return true;
                }
                try
                {
                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.AdminAccounts WHERE LTRIM(RTRIM(LOWER(Email))) = @Email", con))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = norm;
                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return true;
                    }
                }
                catch { }
            }
            return false;
        }

        public bool registerUser(string name, string email, string phone, string plainPassword, string imagePath,
            bool isDemo, string externalSource, string externalId, out int newId, out string error)
        {
            newId = 0;
            error = "";
            string cleanName = (name ?? "").Trim();
            string cleanEmail = (email ?? "").Trim().ToLowerInvariant();
            string cleanPhone = (phone ?? "").Trim();

            if (cleanName.Length < 2 || cleanName.Length > 100)
            {
                error = "Full name must be between 2 and 100 characters.";
                return false;
            }
            if (!security_email_helper.IsValidEmail(cleanEmail))
            {
                error = "Please enter a valid email address.";
                return false;
            }
            if (!security_email_helper.IsValidPhone(cleanPhone))
            {
                error = "Please enter a valid phone number (7 to 15 digits).";
                return false;
            }
            if (!isDemo)
            {
                string passErr;
                if (!security_email_helper.IsStrongPassword(plainPassword, out passErr))
                {
                    error = passErr;
                    return false;
                }
            }
            if (emailExistsAnyRole(cleanEmail))
            {
                error = "An account with this email address already exists.";
                return false;
            }

            string passwordHash = isDemo
                ? security_email_helper.GenerateUnusableRandomPasswordHash()
                : security_email_helper.HashPassword(plainPassword);

            try
            {
                using (var con = new SqlConnection(s))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.Register(Name, Email, Phone, Password, Image, AccountStatus, IsDemo, ExternalSource, ExternalId, CreatedAt) " +
                        "OUTPUT INSERTED.Id " +
                        "VALUES(@Name, @Email, @Phone, @Password, @Image, 'Active', @IsDemo, @ExternalSource, @ExternalId, GETDATE())", con))
                    {
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = cleanName;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                        cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 15).Value = cleanPhone;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = passwordHash;
                        cmd.Parameters.Add("@Image", SqlDbType.NVarChar, -1).Value = (imagePath ?? "").Trim();
                        cmd.Parameters.Add("@IsDemo", SqlDbType.Bit).Value = isDemo;
                        cmd.Parameters.Add("@ExternalSource", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(externalSource) ? (object)DBNull.Value : externalSource;
                        cmd.Parameters.Add("@ExternalId", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(externalId) ? (object)DBNull.Value : externalId;
                        newId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    error = "An account with this email address already exists.";
                    return false;
                }
                error = "Could not create account. Please try again.";
                return false;
            }
        }

        public bool updateProfile(int id, string name, string email, string phone, string imagePath, out string error)
        {
            error = "";
            string cleanName = (name ?? "").Trim();
            string cleanEmail = (email ?? "").Trim().ToLowerInvariant();
            string cleanPhone = (phone ?? "").Trim();

            if (cleanName.Length < 2 || cleanName.Length > 100)
            {
                error = "Full name must be between 2 and 100 characters.";
                return false;
            }
            if (!security_email_helper.IsValidEmail(cleanEmail))
            {
                error = "Please enter a valid email address.";
                return false;
            }
            if (!security_email_helper.IsValidPhone(cleanPhone))
            {
                error = "Please enter a valid phone number (7 to 15 digits).";
                return false;
            }
            if (emailExistsAnyRole(cleanEmail, excludeUserId: id))
            {
                error = "That email address is already registered to another account.";
                return false;
            }

            try
            {
                using (var con = new SqlConnection(s))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(
                        "UPDATE dbo.Register SET Name = @Name, Email = @Email, Phone = @Phone, Image = @Image, UpdatedAt = GETDATE() " +
                        "WHERE Id = @Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = cleanName;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                        cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 15).Value = cleanPhone;
                        cmd.Parameters.Add("@Image", SqlDbType.NVarChar, -1).Value = (imagePath ?? "").Trim();
                        cmd.ExecuteNonQuery();
                    }

                    // Keep denormalized UserEmail references in sync when email changes
                    using (var cmd = new SqlCommand("UPDATE dbo.Queue SET UserEmail = @Email WHERE UserId = @Id", con))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new SqlCommand("UPDATE dbo.Review SET UserEmail = @Email WHERE UserId = @Id", con))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new SqlCommand("UPDATE dbo.Complaint SET UserEmail = @Email WHERE UserId = @Id", con))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    error = "That email address is already registered to another account.";
                    return false;
                }
                error = "Unable to update profile right now.";
                return false;
            }
        }

        public bool changeUserPassword(int userId, string currentPassword, string newPassword, out string error)
        {
            error = "";
            string passErr;
            if (!security_email_helper.IsStrongPassword(newPassword, out passErr))
            {
                error = passErr;
                return false;
            }

            using (var con = new SqlConnection(s))
            {
                con.Open();
                string stored = "";
                using (var cmd = new SqlCommand("SELECT Password FROM dbo.Register WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                    object val = cmd.ExecuteScalar();
                    if (val == null || val == DBNull.Value)
                    {
                        error = "Account not found.";
                        return false;
                    }
                    stored = val.ToString();
                }

                bool dummy;
                if (!security_email_helper.VerifyPassword(currentPassword, stored, out dummy))
                {
                    error = "Current password is incorrect.";
                    return false;
                }

                string newHash = security_email_helper.HashPassword(newPassword);
                using (var cmd = new SqlCommand("UPDATE dbo.Register SET Password = @Password, UpdatedAt = GETDATE() WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = newHash;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                    cmd.ExecuteNonQuery();
                }
            }
            return true;
        }

        public void updatePasswordHash(int userId, string passwordHash)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("UPDATE dbo.Register SET Password = @Password, UpdatedAt = GETDATE() WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = passwordHash;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool authenticateUser(string email, string plainPassword, out DataRow userRow, out string error)
        {
            userRow = null;
            error = "";

            DataSet ds = selectbyEmail(email);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return false;

            DataRow row = ds.Tables[0].Rows[0];
            string storedPass = row["Password"] != DBNull.Value ? row["Password"].ToString() : "";

            bool needsRehash;
            if (!security_email_helper.VerifyPassword(plainPassword, storedPass, out needsRehash))
                return false;

            string status = row.Table.Columns.Contains("AccountStatus") && row["AccountStatus"] != DBNull.Value
                ? row["AccountStatus"].ToString().Trim()
                : "Active";

            if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                error = "Your account status is '" + status + "'. Please contact support.";
                return false;
            }

            if (needsRehash)
            {
                int id = Convert.ToInt32(row["Id"]);
                updatePasswordHash(id, security_email_helper.HashPassword(plainPassword));
            }

            userRow = row;
            return true;
        }

        public bool getUserStatusAndDemo(int userId, out string status, out bool isDemo)
        {
            status = "Active";
            isDemo = false;
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT ISNULL(AccountStatus, 'Active') AS AccountStatus, ISNULL(IsDemo, 0) AS IsDemo FROM dbo.Register WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read()) return false;
                        status = rdr["AccountStatus"].ToString().Trim();
                        isDemo = Convert.ToBoolean(rdr["IsDemo"]);
                        return true;
                    }
                }
            }
        }

        public bool authenticateAdmin(string email, string plainPassword, out DataRow adminRow, out string error)
        {
            adminRow = null;
            error = "";
            string cleanEmail = (email ?? "").Trim();

            try
            {
                using (var con = new SqlConnection(s))
                using (var cmd = new SqlCommand(
                    "SELECT Id, Name, Email, PasswordHash, AccountStatus FROM dbo.AdminAccounts " +
                    "WHERE LTRIM(RTRIM(LOWER(Email))) = LTRIM(RTRIM(LOWER(@Email)))", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count == 0) return false;

                        DataRow row = dt.Rows[0];
                        string storedHash = row["PasswordHash"] != DBNull.Value ? row["PasswordHash"].ToString() : "";
                        bool needsRehash;
                        if (!security_email_helper.VerifyPassword(plainPassword, storedHash, out needsRehash))
                            return false;

                        string status = row["AccountStatus"] != DBNull.Value ? row["AccountStatus"].ToString().Trim() : "Active";
                        if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                        {
                            error = "This administrator account is currently " + status + ".";
                            return false;
                        }

                        if (needsRehash)
                        {
                            con.Open();
                            using (var upd = new SqlCommand(
                                "UPDATE dbo.AdminAccounts SET PasswordHash = @Hash, UpdatedAt = GETDATE() WHERE Id = @Id", con))
                            {
                                upd.Parameters.Add("@Hash", SqlDbType.NVarChar, 255).Value = security_email_helper.HashPassword(plainPassword);
                                upd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(row["Id"]);
                                upd.ExecuteNonQuery();
                            }
                        }

                        adminRow = row;
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // =====================================================================
        // Forgot / Reset Password (Admin, Business, and User)
        // =====================================================================

        public bool findAccountForReset(string email, out string role, out int accountId, out string displayName, out bool isDemo)
        {
            role = "";
            accountId = 0;
            displayName = "";
            isDemo = false;
            string cleanEmail = (email ?? "").Trim().ToLowerInvariant();
            if (!security_email_helper.IsValidEmail(cleanEmail)) return false;

            using (var con = new SqlConnection(s))
            {
                con.Open();

                // 1. AdminAccounts
                try
                {
                    using (var cmd = new SqlCommand(
                        "SELECT TOP 1 Id, Name, AccountStatus FROM dbo.AdminAccounts " +
                        "WHERE LTRIM(RTRIM(LOWER(Email))) = @Email AND AccountStatus = 'Active'", con))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                role = "admin";
                                accountId = Convert.ToInt32(rdr["Id"]);
                                displayName = rdr["Name"].ToString();
                                return true;
                            }
                        }
                    }
                }
                catch { }

                // 2. Business
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 Id, BusinessName, Status FROM dbo.Business " +
                    "WHERE LTRIM(RTRIM(LOWER(Email))) = @Email AND Status = 'Active'", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            role = "business";
                            accountId = Convert.ToInt32(rdr["Id"]);
                            displayName = rdr["BusinessName"].ToString();
                            return true;
                        }
                    }
                }

                // 3. Register (User)
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 Id, Name, ISNULL(AccountStatus, 'Active') AS AccountStatus, ISNULL(IsDemo, 0) AS IsDemo " +
                    "FROM dbo.Register WHERE LTRIM(RTRIM(LOWER(Email))) = @Email", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string st = rdr["AccountStatus"].ToString().Trim();
                            if (!st.Equals("Active", StringComparison.OrdinalIgnoreCase))
                                return false;
                            role = "user";
                            accountId = Convert.ToInt32(rdr["Id"]);
                            displayName = rdr["Name"].ToString();
                            isDemo = Convert.ToBoolean(rdr["IsDemo"]);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool isPasswordResetRateLimited(string email, string requestedIp, int maxAttemptsPerHour)
        {
            if (maxAttemptsPerHour <= 0) maxAttemptsPerHour = 5;
            string cleanEmail = (email ?? "").Trim().ToLowerInvariant();
            string cleanIp = (requestedIp ?? "").Trim();

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.PasswordResetAttempts " +
                    "WHERE AttemptedAt >= DATEADD(HOUR, -1, GETDATE()) " +
                    "AND (LTRIM(RTRIM(LOWER(Email))) = @Email OR (@Ip <> '' AND RequestedIp = @Ip))", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                    cmd.Parameters.Add("@Ip", SqlDbType.NVarChar, 64).Value = cleanIp;
                    return Convert.ToInt32(cmd.ExecuteScalar()) >= maxAttemptsPerHour;
                }
            }
        }

        public void recordPasswordResetAttempt(string email, string requestedIp)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.PasswordResetAttempts(Email, RequestedIp, AttemptedAt) VALUES(@Email, @Ip, GETDATE())", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (email ?? "").Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@Ip", SqlDbType.NVarChar, 64).Value = (requestedIp ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void createPasswordResetToken(string role, int accountId, string email, string tokenHash, DateTime expiresAt, string requestedIp)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    // Invalidate any prior unused tokens for the same account
                    using (var inv = new SqlCommand(
                        "UPDATE dbo.PasswordResetTokens SET UsedAt = GETDATE() " +
                        "WHERE AccountRole = @Role AND AccountId = @AccountId AND UsedAt IS NULL", con, tx))
                    {
                        inv.Parameters.Add("@Role", SqlDbType.VarChar, 20).Value = role;
                        inv.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;
                        inv.ExecuteNonQuery();
                    }

                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.PasswordResetTokens(AccountRole, AccountId, Email, TokenHash, ExpiresAt, UsedAt, RequestedIp, CreatedAt) " +
                        "VALUES(@Role, @AccountId, @Email, @TokenHash, @ExpiresAt, NULL, @Ip, GETDATE())", con, tx))
                    {
                        cmd.Parameters.Add("@Role", SqlDbType.VarChar, 20).Value = role;
                        cmd.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (email ?? "").Trim().ToLowerInvariant();
                        cmd.Parameters.Add("@TokenHash", SqlDbType.NVarChar, 128).Value = tokenHash;
                        cmd.Parameters.Add("@ExpiresAt", SqlDbType.DateTime).Value = expiresAt;
                        cmd.Parameters.Add("@Ip", SqlDbType.NVarChar, 64).Value = (requestedIp ?? "").Trim();
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }

        public bool validatePasswordResetToken(string tokenHash, out DataRow tokenRow, out string error)
        {
            tokenRow = null;
            error = "This password reset link is invalid or has expired.";
            if (string.IsNullOrWhiteSpace(tokenHash)) return false;

            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 Id, AccountRole, AccountId, Email, ExpiresAt, UsedAt " +
                "FROM dbo.PasswordResetTokens WHERE TokenHash = @TokenHash", con))
            {
                cmd.Parameters.Add("@TokenHash", SqlDbType.NVarChar, 128).Value = tokenHash;
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count == 0)
                        return false;

                    DataRow row = dt.Rows[0];
                    if (row["UsedAt"] != DBNull.Value)
                    {
                        error = "This password reset link has already been used. Please request a new one.";
                        return false;
                    }
                    DateTime expiresAt = Convert.ToDateTime(row["ExpiresAt"]);
                    if (DateTime.Now > expiresAt)
                    {
                        error = "This password reset link has expired. Please request a new one.";
                        return false;
                    }

                    tokenRow = row;
                    error = "";
                    return true;
                }
            }
        }

        public bool consumeResetTokenAndUpdatePassword(string tokenHash, string newPlainPassword, out string updatedRole, out string updatedEmail, out string error)
        {
            updatedRole = "";
            updatedEmail = "";
            error = "";

            string passErr;
            if (!security_email_helper.IsStrongPassword(newPlainPassword, out passErr))
            {
                error = passErr;
                return false;
            }

            string newHash = security_email_helper.HashPassword(newPlainPassword);

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    int tokenId = 0;
                    int accountId = 0;

                    using (var sel = new SqlCommand(
                        "SELECT TOP 1 Id, AccountRole, AccountId, Email, ExpiresAt, UsedAt " +
                        "FROM dbo.PasswordResetTokens WITH (UPDLOCK, HOLDLOCK) WHERE TokenHash = @TokenHash", con, tx))
                    {
                        sel.Parameters.Add("@TokenHash", SqlDbType.NVarChar, 128).Value = tokenHash;
                        using (var rdr = sel.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                rdr.Close();
                                error = "This password reset link is invalid or has expired.";
                                tx.Rollback();
                                return false;
                            }
                            if (rdr["UsedAt"] != DBNull.Value)
                            {
                                rdr.Close();
                                error = "This password reset link has already been used. Please request a new one.";
                                tx.Rollback();
                                return false;
                            }
                            if (DateTime.Now > Convert.ToDateTime(rdr["ExpiresAt"]))
                            {
                                rdr.Close();
                                error = "This password reset link has expired. Please request a new one.";
                                tx.Rollback();
                                return false;
                            }
                            tokenId = Convert.ToInt32(rdr["Id"]);
                            updatedRole = rdr["AccountRole"].ToString();
                            accountId = Convert.ToInt32(rdr["AccountId"]);
                            updatedEmail = rdr["Email"].ToString();
                        }
                    }

                    using (var mark = new SqlCommand(
                        "UPDATE dbo.PasswordResetTokens SET UsedAt = GETDATE() WHERE Id = @Id AND UsedAt IS NULL", con, tx))
                    {
                        mark.Parameters.Add("@Id", SqlDbType.Int).Value = tokenId;
                        if (mark.ExecuteNonQuery() != 1)
                        {
                            error = "This password reset link has already been used.";
                            tx.Rollback();
                            return false;
                        }
                    }

                    string updateSql;
                    if (updatedRole.Equals("admin", StringComparison.OrdinalIgnoreCase))
                        updateSql = "UPDATE dbo.AdminAccounts SET PasswordHash = @Hash, UpdatedAt = GETDATE() WHERE Id = @AccountId";
                    else if (updatedRole.Equals("business", StringComparison.OrdinalIgnoreCase))
                        updateSql = "UPDATE dbo.Business SET Password = @Hash WHERE Id = @AccountId";
                    else
                        updateSql = "UPDATE dbo.Register SET Password = @Hash, UpdatedAt = GETDATE() WHERE Id = @AccountId";

                    using (var upd = new SqlCommand(updateSql, con, tx))
                    {
                        upd.Parameters.Add("@Hash", SqlDbType.NVarChar, 255).Value = newHash;
                        upd.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;
                        if (upd.ExecuteNonQuery() != 1)
                        {
                            error = "Account could not be updated. Please contact support.";
                            tx.Rollback();
                            return false;
                        }
                    }

                    // Mark any remaining unused tokens for this account as used.
                    using (var inv = new SqlCommand(
                        "UPDATE dbo.PasswordResetTokens SET UsedAt = GETDATE() WHERE AccountRole = @Role AND AccountId = @AccountId AND UsedAt IS NULL", con, tx))
                    {
                        inv.Parameters.Add("@Role", SqlDbType.VarChar, 20).Value = updatedRole;
                        inv.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;
                        inv.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return true;
                }
            }
        }

        // =====================================================================
        // Demo / DummyJSON Import & Isolation Helpers
        // =====================================================================

        public void upsertDemoUser(string fullName, string email, string phone, string imageRelPath, string externalId, out bool inserted)
        {
            inserted = false;
            string cleanEmail = (email ?? "").Trim().ToLowerInvariant();
            string cleanName = (fullName ?? "").Trim();
            string cleanPhone = (phone ?? "").Trim();
            if (cleanPhone.Length > 15) cleanPhone = cleanPhone.Substring(0, 15);
            if (cleanName.Length > 100) cleanName = cleanName.Substring(0, 100);

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var check = new SqlCommand(
                    "SELECT Id FROM dbo.Register WHERE LTRIM(RTRIM(LOWER(Email))) = @Email", con))
                {
                    check.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                    object existing = check.ExecuteScalar();
                    if (existing != null && existing != DBNull.Value)
                    {
                        // Mark existing matching demo email as demo & ensure unusable random PBKDF2 hash
                        using (var upd = new SqlCommand(
                            "UPDATE dbo.Register SET IsDemo = 1, ExternalSource = 'DummyJSON', ExternalId = @ExternalId, " +
                            "AccountStatus = ISNULL(AccountStatus, 'Active'), UpdatedAt = GETDATE() WHERE Id = @Id", con))
                        {
                            upd.Parameters.Add("@ExternalId", SqlDbType.NVarChar, 50).Value = (externalId ?? "");
                            upd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(existing);
                            upd.ExecuteNonQuery();
                        }
                        inserted = false;
                        return;
                    }
                }

                using (var ins = new SqlCommand(
                    "INSERT INTO dbo.Register(Name, Email, Phone, Password, Image, AccountStatus, IsDemo, ExternalSource, ExternalId, CreatedAt) " +
                    "VALUES(@Name, @Email, @Phone, @Password, @Image, 'Active', 1, 'DummyJSON', @ExternalId, GETDATE())", con))
                {
                    ins.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = cleanName;
                    ins.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                    ins.Parameters.Add("@Phone", SqlDbType.NVarChar, 15).Value = cleanPhone;
                    ins.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = security_email_helper.GenerateUnusableRandomPasswordHash();
                    ins.Parameters.Add("@Image", SqlDbType.NVarChar, -1).Value = (imageRelPath ?? "").Trim();
                    ins.Parameters.Add("@ExternalId", SqlDbType.NVarChar, 50).Value = (externalId ?? "");
                    ins.ExecuteNonQuery();
                }
                inserted = true;
            }
        }

        public void getDemoUserStats(out int realCount, out int demoCount)
        {
            realCount = 0;
            demoCount = 0;
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT " +
                    "SUM(CASE WHEN ISNULL(IsDemo, 0) = 0 THEN 1 ELSE 0 END) AS RealCnt, " +
                    "SUM(CASE WHEN ISNULL(IsDemo, 0) = 1 THEN 1 ELSE 0 END) AS DemoCnt " +
                    "FROM dbo.Register", con))
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        realCount = rdr["RealCnt"] != DBNull.Value ? Convert.ToInt32(rdr["RealCnt"]) : 0;
                        demoCount = rdr["DemoCnt"] != DBNull.Value ? Convert.ToInt32(rdr["DemoCnt"]) : 0;
                    }
                }
            }
        }
    }
}
