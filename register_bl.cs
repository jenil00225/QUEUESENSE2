using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;

namespace QueueSense
{
    /// <summary>
    /// Shared user, admin auth, Admin dashboard statistics, and DummyJSON demo importer logic.
    /// </summary>
    public class register_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        // ------------------------------------------------------------------
        // Authentication (Admin & Genuine Users)
        // ------------------------------------------------------------------

        public bool AuthenticateAdmin(string email, string plainPassword, out int adminId, out string adminName, out string normalizedEmail)
        {
            adminId = 0;
            adminName = string.Empty;
            normalizedEmail = string.Empty;

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 Id, Name, Email, PasswordHash FROM dbo.Admins " +
                "WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em) AND IsActive=1", con))
            {
                cmd.Parameters.AddWithValue("@em", (email ?? string.Empty).Trim());
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return false;
                    if (!app_security.VerifyPassword(plainPassword, r["PasswordHash"].ToString())) return false;

                    adminId = Convert.ToInt32(r["Id"]);
                    adminName = r["Name"].ToString();
                    normalizedEmail = r["Email"].ToString();
                    return true;
                }
            }
        }

        public bool AuthenticateUser(string email, string plainPassword, out int userId, out string userName, out string normalizedEmail, out string failReason)
        {
            userId = 0;
            userName = string.Empty;
            normalizedEmail = string.Empty;
            failReason = string.Empty;

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 Id, Name, Email, Password, ISNULL(IsActive,1) AS IsActive, ISNULL(IsDemo,0) AS IsDemo " +
                "FROM dbo.Register WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
            {
                cmd.Parameters.AddWithValue("@em", (email ?? string.Empty).Trim());
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return false;
                    if (Convert.ToBoolean(r["IsDemo"]))
                    {
                        failReason = "Demo sample records cannot sign in.";
                        return false;
                    }
                    if (!Convert.ToBoolean(r["IsActive"]))
                    {
                        failReason = "Your account has been deactivated by an administrator.";
                        return false;
                    }
                    if (!app_security.VerifyPassword(plainPassword, r["Password"].ToString())) return false;

                    userId = Convert.ToInt32(r["Id"]);
                    userName = r["Name"].ToString();
                    normalizedEmail = r["Email"].ToString();
                    return true;
                }
            }
        }

        public bool EmailExists(string email, int excludeId = 0)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Register WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em) AND Id <> @exId", con))
            {
                cmd.Parameters.AddWithValue("@em", (email ?? string.Empty).Trim());
                cmd.Parameters.Add("@exId", SqlDbType.Int).Value = excludeId;
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // ------------------------------------------------------------------
        // CRUD Operations (Parameterized + Safe Hashing)
        // ------------------------------------------------------------------

        public void insert(string nm, string em, string pn, string pass, string img, bool isDemo = false, bool isActive = true)
        {
            string storedPw;
            if (isDemo)
            {
                storedPw = app_security.DemoLockedPassword;
                isActive = false;
            }
            else
            {
                storedPw = pass != null && pass.StartsWith("PBKDF2$", StringComparison.Ordinal)
                    ? pass
                    : app_security.HashPassword(string.IsNullOrWhiteSpace(pass) ? Guid.NewGuid().ToString("N") : pass.Trim());
            }

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Register(Name, Email, Phone, Password, Image, IsActive, IsDemo) " +
                "VALUES(@nm, @em, @pn, @pw, @img, @act, @demo)", con))
            {
                cmd.Parameters.AddWithValue("@nm", (nm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@em", (em ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@pn", app_security.NormalizePhone(pn));
                cmd.Parameters.AddWithValue("@pw", storedPw);
                cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                cmd.Parameters.Add("@act", SqlDbType.Bit).Value = isActive;
                cmd.Parameters.Add("@demo", SqlDbType.Bit).Value = isDemo;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet select()
        {
            return selectFiltered(string.Empty, "GenuineAll");
        }

        public DataSet selectFiltered(string search, string mode)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Id, Name, Email, Phone, Image, ISNULL(IsActive,1) AS IsActive, ISNULL(IsDemo,0) AS IsDemo, CreatedAt, " +
                "CASE WHEN ISNULL(IsActive,1)=1 AND ISNULL(IsDemo,0)=0 THEN 'Active' ELSE 'Inactive' END AS AccountStatus " +
                "FROM dbo.Register " +
                "WHERE (@q='' OR Name LIKE '%' + @q + '%' OR Email LIKE '%' + @q + '%' OR Phone LIKE '%' + @q + '%') " +
                "AND ( " +
                "  (@mode IN ('Active','GenuineActive') AND ISNULL(IsDemo,0)=0 AND ISNULL(IsActive,1)=1) OR " +
                "  (@mode IN ('Inactive','GenuineInactive') AND (ISNULL(IsActive,1)=0 OR ISNULL(IsDemo,0)=1)) OR " +
                "  (@mode='GenuineAll' AND ISNULL(IsDemo,0)=0) OR " +
                "  (@mode='DemoOnly' AND ISNULL(IsDemo,0)=1) OR " +
                "  (@mode='All') " +
                ") " +
                "ORDER BY CASE WHEN ISNULL(IsActive,1)=1 AND ISNULL(IsDemo,0)=0 THEN 0 ELSE 1 END, Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@q", (search ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@mode", string.IsNullOrWhiteSpace(mode) ? "All" : mode);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyId(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Id, Name, Email, Phone, Image, ISNULL(IsActive,1) AS IsActive, ISNULL(IsDemo,0) AS IsDemo FROM dbo.Register WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyEmail(string eml)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Id, Name, Email, Phone, Image, ISNULL(IsActive,1) AS IsActive, ISNULL(IsDemo,0) AS IsDemo " +
                "FROM dbo.Register WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@em", (eml ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void update(int id, string nm, string em, string pn, string newPlainPasswordOrBlank, string img, bool? isActive = null)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                string sql = "UPDATE dbo.Register SET Name=@nm, Email=@em, Phone=@pn, Image=@img";
                bool hasNewPass = !string.IsNullOrWhiteSpace(newPlainPasswordOrBlank);
                if (hasNewPass) sql += ", Password=@pw";
                if (isActive.HasValue) sql += ", IsActive=@act";
                sql += " WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmd.Parameters.AddWithValue("@nm", (nm ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@em", (em ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@pn", app_security.NormalizePhone(pn));
                    cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                    if (hasNewPass)
                    {
                        string hash = newPlainPasswordOrBlank.StartsWith("PBKDF2$", StringComparison.Ordinal)
                            ? newPlainPasswordOrBlank
                            : app_security.HashPassword(newPlainPasswordOrBlank.Trim());
                        cmd.Parameters.AddWithValue("@pw", hash);
                    }
                    if (isActive.HasValue)
                    {
                        cmd.Parameters.Add("@act", SqlDbType.Bit).Value = isActive.Value;
                    }
                    cmd.ExecuteNonQuery();
                }

                // Keep UserId-linked historical tables aligned on name/email update
                using (SqlCommand syncQ = new SqlCommand("UPDATE dbo.Queue SET CustomerName=@nm WHERE UserId=@uid", con))
                {
                    syncQ.Parameters.AddWithValue("@nm", (nm ?? string.Empty).Trim());
                    syncQ.Parameters.Add("@uid", SqlDbType.Int).Value = id;
                    syncQ.ExecuteNonQuery();
                }
                using (SqlCommand syncF = new SqlCommand("UPDATE dbo.Favorites SET UserEmail=@em WHERE UserId=@uid", con))
                {
                    syncF.Parameters.AddWithValue("@em", (em ?? string.Empty).Trim());
                    syncF.Parameters.Add("@uid", SqlDbType.Int).Value = id;
                    syncF.ExecuteNonQuery();
                }
            }
        }

        public void SetUserActiveStatus(int id, bool isActive)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Register SET IsActive=@act WHERE Id=@id AND ISNULL(IsDemo,0)=0", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@act", SqlDbType.Bit).Value = isActive;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    foreach (string tbl in new[] { "Queue", "Review", "Complaint" })
                    {
                        using (SqlCommand clr = new SqlCommand("UPDATE dbo." + tbl + " SET UserId=NULL WHERE UserId=@id", con, tx))
                        {
                            clr.Parameters.Add("@id", SqlDbType.Int).Value = id;
                            clr.ExecuteNonQuery();
                        }
                    }
                    using (SqlCommand delFav = new SqlCommand("DELETE FROM dbo.Favorites WHERE UserId=@id", con, tx))
                    {
                        delFav.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        delFav.ExecuteNonQuery();
                    }
                    using (SqlCommand delUsr = new SqlCommand("DELETE FROM dbo.Register WHERE Id=@id", con, tx))
                    {
                        delUsr.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        delUsr.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }

        // ------------------------------------------------------------------
        // DummyJSON Development Importer (https://dummyjson.com/users?limit=50)
        // Idempotent, isolated (IsDemo=1, IsActive=0, Password='!DEMO_LOCKED!')
        // ------------------------------------------------------------------

        public void ImportDummyJsonUsers(
            HttpServerUtility server,
            int limit,
            string actorAdminEmail,
            out int importedCount,
            out int skippedCount,
            out int failedCount,
            out string statusMessage)
        {
            importedCount = 0;
            skippedCount = 0;
            failedCount = 0;
            statusMessage = string.Empty;

            if (limit <= 0 || limit > 50) limit = 50;
            string url = "https://dummyjson.com/users?limit=" + limit;
            string json = string.Empty;

            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "GET";
                req.Timeout = 10000;
                req.ReadWriteTimeout = 10000;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
                {
                    json = sr.ReadToEnd();
                }
            }
            catch (WebException wex)
            {
                statusMessage = "DummyJSON API request failed or timed out: " + wex.Message;
                return;
            }
            catch (Exception ex)
            {
                statusMessage = "Error connecting to DummyJSON API: " + ex.Message;
                return;
            }

            JavaScriptSerializer js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            Dictionary<string, object> root = js.DeserializeObject(json) as Dictionary<string, object>;
            if (root == null || !root.ContainsKey("users"))
            {
                statusMessage = "Unexpected response format returned by DummyJSON API.";
                return;
            }

            object[] users = root["users"] as object[];
            if (users == null || users.Length == 0)
            {
                statusMessage = "DummyJSON returned 0 sample records.";
                return;
            }

            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                foreach (object item in users)
                {
                    try
                    {
                        Dictionary<string, object> u = item as Dictionary<string, object>;
                        if (u == null) { failedCount++; continue; }

                        string first = u.ContainsKey("firstName") && u["firstName"] != null ? u["firstName"].ToString().Trim() : "";
                        string last = u.ContainsKey("lastName") && u["lastName"] != null ? u["lastName"].ToString().Trim() : "";
                        string name = (first + " " + last).Trim();
                        if (name.Length > 100) name = name.Substring(0, 100);

                        string email = u.ContainsKey("email") && u["email"] != null ? u["email"].ToString().Trim() : "";
                        if (!app_security.IsValidEmail(email)) { failedCount++; continue; }

                        string rawPhone = u.ContainsKey("phone") && u["phone"] != null ? u["phone"].ToString() : "";
                        string phone = app_security.NormalizePhone(rawPhone);
                        if (phone.Length > 10) phone = phone.Substring(phone.Length - 10);
                        if (string.IsNullOrEmpty(phone)) phone = "9000000000";

                        using (SqlCommand chk = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.Register WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
                        {
                            chk.Parameters.AddWithValue("@em", email);
                            if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                            {
                                skippedCount++;
                                continue;
                            }
                        }

                        // Intentionally ignore DummyJSON password field so sample passwords are never usable
                        using (SqlCommand ins = new SqlCommand(
                            "INSERT INTO dbo.Register(Name, Email, Phone, Password, Image, IsActive, IsDemo) " +
                            "VALUES(@nm, @em, @pn, @pw, '', 0, 1)", con))
                        {
                            ins.Parameters.AddWithValue("@nm", string.IsNullOrEmpty(name) ? "Demo User" : name);
                            ins.Parameters.AddWithValue("@em", email);
                            ins.Parameters.AddWithValue("@pn", phone);
                            ins.Parameters.AddWithValue("@pw", app_security.DemoLockedPassword);
                            ins.ExecuteNonQuery();
                            importedCount++;
                        }
                    }
                    catch
                    {
                        failedCount++;
                    }
                }
            }

            app_security.LogAudit(
                "admin",
                actorAdminEmail,
                "ImportDummyJsonUsers",
                "Register",
                limit.ToString(),
                "Imported=" + importedCount + ", Skipped=" + skippedCount + ", Failed=" + failedCount);

            statusMessage = string.Format(
                "DummyJSON import complete: {0} imported as Demo (IsDemo=1), {1} duplicate(s) skipped, {2} failed.",
                importedCount, skippedCount, failedCount);
        }

        // ------------------------------------------------------------------
        // Admin Platform Statistics (Excludes IsDemo=1 records)
        // ------------------------------------------------------------------

        public DataSet GetAdminDashboardStats()
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();

                using (SqlCommand c0 = new SqlCommand(
                    "SELECT " +
                    "(SELECT COUNT(*) FROM dbo.Register WHERE ISNULL(IsDemo,0)=0) AS GenuineUsers, " +
                    "(SELECT COUNT(*) FROM dbo.Register WHERE ISNULL(IsDemo,0)=1) AS DemoUsers, " +
                    "(SELECT COUNT(*) FROM dbo.Business) AS TotalBusinesses, " +
                    "(SELECT COUNT(*) FROM dbo.Business WHERE Status='Pending') AS PendingBusinesses, " +
                    "(SELECT COUNT(*) FROM dbo.Category WHERE Status='Active') AS ActiveCategories, " +
                    "(SELECT COUNT(*) FROM dbo.Queue) AS TotalTokens, " +
                    "(SELECT COUNT(*) FROM dbo.Queue WHERE Status='Waiting') AS WaitingTokens, " +
                    "(SELECT COUNT(*) FROM dbo.Queue WHERE Status='Serving') AS ServingTokens, " +
                    "(SELECT COUNT(*) FROM dbo.Complaint WHERE Status='Pending') AS OpenComplaints, " +
                    "(SELECT COUNT(*) FROM dbo.Review) AS TotalReviews", con))
                using (SqlDataAdapter da0 = new SqlDataAdapter(c0))
                {
                    DataTable dtSummary = new DataTable("Summary");
                    da0.Fill(dtSummary);
                    ds.Tables.Add(dtSummary);
                }

                // Category-wise bookings, average wait time & business count
                using (SqlCommand c1 = new SqlCommand(
                    "SELECT c.CategoryName, " +
                    "COUNT(DISTINCT b.Id) AS BusinessCount, " +
                    "COUNT(q.Id) AS TotalBookings, " +
                    "SUM(CASE WHEN q.Status='Completed' THEN 1 ELSE 0 END) AS CompletedBookings, " +
                    "ISNULL(AVG(CASE WHEN q.ServingStartedAt IS NOT NULL AND q.CreatedAt IS NOT NULL THEN CAST(DATEDIFF(MINUTE, q.CreatedAt, q.ServingStartedAt) AS FLOAT) END), 0) AS AvgWaitMinutes " +
                    "FROM dbo.Category c " +
                    "LEFT JOIN dbo.Business b ON (b.CatId=c.Id OR LTRIM(RTRIM(LOWER(b.Category)))=LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                    "LEFT JOIN dbo.Queue q ON (q.BusinessId=b.Id OR LTRIM(RTRIM(LOWER(q.BusinessName)))=LTRIM(RTRIM(LOWER(b.BusinessName)))) " +
                    "GROUP BY c.CategoryName ORDER BY TotalBookings DESC, BusinessCount DESC", con))
                using (SqlDataAdapter da1 = new SqlDataAdapter(c1))
                {
                    DataTable dtCat = new DataTable("CategoryAnalytics");
                    da1.Fill(dtCat);
                    ds.Tables.Add(dtCat);
                }
            }
            return ds;
        }
    }
}
