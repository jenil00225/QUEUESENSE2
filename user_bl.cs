using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    /// <summary>
    /// Single centralized Business Logic class for the entire User Panel
    /// (authentication, profile, password management, queue booking, my queue,
    /// history, favorites, reviews, complaints, and notifications).
    /// </summary>
    public class user_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        // ------------------------------------------------------------------
        // Authentication, Registration, Profile & Password Management
        // ------------------------------------------------------------------

        public bool AuthenticateUser(string email, string plainPassword, out int userId, out string userName, out string normalizedEmail, out string failReason)
        {
            userId = 0;
            userName = string.Empty;
            normalizedEmail = string.Empty;
            failReason = string.Empty;

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 Id, Name, Email, Password, ISNULL(IsActive,1) AS IsActive " +
                "FROM dbo.Register WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
            {
                cmd.Parameters.AddWithValue("@em", (email ?? string.Empty).Trim());
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return false;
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

        public bool BusinessEmailExists(string email)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Business WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
            {
                cmd.Parameters.AddWithValue("@em", (email ?? string.Empty).Trim());
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void RegisterUser(string nm, string em, string pn, string pass, string img, bool isActive = true)
        {
            string storedPw = pass != null && pass.StartsWith("PBKDF2$", StringComparison.Ordinal)
                ? pass
                : app_security.HashPassword(string.IsNullOrWhiteSpace(pass) ? Guid.NewGuid().ToString("N") : pass.Trim());

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Register(Name, Email, Phone, Password, Image, IsActive) " +
                "VALUES(@nm, @em, @pn, @pw, @img, @act)", con))
            {
                cmd.Parameters.AddWithValue("@nm", (nm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@em", (em ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@pn", app_security.NormalizePhone(pn));
                cmd.Parameters.AddWithValue("@pw", storedPw);
                cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                cmd.Parameters.Add("@act", SqlDbType.Bit).Value = isActive;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet GetUserById(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Id, Name, Email, Phone, Image, ISNULL(IsActive,1) AS IsActive FROM dbo.Register WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet GetUserByEmail(string eml)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Id, Name, Email, Phone, Image, ISNULL(IsActive,1) AS IsActive " +
                "FROM dbo.Register WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@em", (eml ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void UpdateUserProfile(int id, string nm, string em, string pn, string newPlainPasswordOrBlank, string img, bool? isActive = null)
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

        public bool ChangeUserPassword(int userId, string currentPlainPassword, string newPlainPassword, string confirmPlainPassword, out string errorMsg)
        {
            errorMsg = string.Empty;
            if (userId <= 0) { errorMsg = "Session expired. Please sign in again."; return false; }
            if (string.IsNullOrEmpty(currentPlainPassword)) { errorMsg = "Please enter your current password."; return false; }
            if (string.IsNullOrEmpty(newPlainPassword)) { errorMsg = "Please enter a new password."; return false; }
            if (string.IsNullOrEmpty(confirmPlainPassword)) { errorMsg = "Please confirm your new password."; return false; }

            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    con.Open();
                    string storedHash = string.Empty;
                    using (SqlCommand sel = new SqlCommand("SELECT TOP 1 Password FROM dbo.Register WHERE Id=@id", con))
                    {
                        sel.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                        object val = sel.ExecuteScalar();
                        if (val == null || val == DBNull.Value)
                        {
                            errorMsg = "User account not found.";
                            return false;
                        }
                        storedHash = val.ToString();
                    }

                    // 1. Always verify current password against the database FIRST
                    if (!app_security.VerifyPassword(currentPlainPassword, storedHash))
                    {
                        errorMsg = "Current password is incorrect.";
                        return false;
                    }

                    // 2. Validate new password confirmation, strength, and difference from current
                    if (newPlainPassword != confirmPlainPassword) { errorMsg = "New password and confirm password do not match."; return false; }
                    if (newPlainPassword.Length < 8) { errorMsg = "New password must be at least 8 characters long."; return false; }

                    bool hasUpper = false, hasLower = false, hasDigit = false;
                    foreach (char ch in newPlainPassword)
                    {
                        if (char.IsUpper(ch)) hasUpper = true;
                        else if (char.IsLower(ch)) hasLower = true;
                        else if (char.IsDigit(ch)) hasDigit = true;
                    }
                    if (!hasUpper || !hasLower || !hasDigit)
                    {
                        errorMsg = "New password must contain at least one uppercase letter, one lowercase letter, and one number.";
                        return false;
                    }
                    if (currentPlainPassword == newPlainPassword)
                    {
                        errorMsg = "New password must be different from your current password.";
                        return false;
                    }

                    // 3. Only update database after ALL checks pass
                    using (SqlCommand upd = new SqlCommand("UPDATE dbo.Register SET Password=@pw WHERE Id=@id", con))
                    {
                        upd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                        upd.Parameters.AddWithValue("@pw", app_security.HashPassword(newPlainPassword));
                        if (upd.ExecuteNonQuery() <= 0)
                        {
                            errorMsg = "Unable to update password. Please try again.";
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (SqlException)
            {
                errorMsg = "A database error occurred while updating your password. Please try again later.";
                return false;
            }
        }

        // ------------------------------------------------------------------
        // Business, Category, Service & Crowd Discovery (Read-Only for Users)
        // ------------------------------------------------------------------

        public DataSet GetActiveBusinesses()
        {
            return Query(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM dbo.Business b " +
                "LEFT JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status='Active' ORDER BY b.Id DESC");
        }

        public DataSet GetBusinessesByCategoryId(int cid)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM dbo.Business b " +
                "LEFT JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status='Active' AND b.CatId=@cid ORDER BY b.Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@cid", SqlDbType.Int).Value = cid;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet GetBusinessesByCategory(string cat)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM dbo.Business b " +
                "LEFT JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status='Active' AND LOWER(LTRIM(RTRIM(b.Category)))=LOWER(@cat) ORDER BY b.Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@cat", (cat ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet GetBusinessDetailsWithIcon(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM dbo.Business b " +
                "LEFT JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Id=@id AND b.Status='Active'", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet GetActiveCategories()
        {
            return Query("SELECT * FROM dbo.Category WHERE Status='Active' ORDER BY CategoryName");
        }

        public DataSet GetCategoryById(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Category WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet GetBusinessCounters(string businessName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Counter WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn) ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@bn", (businessName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet GetAllCrowdRecords()
        {
            return Query(
                "SELECT Id, BusinessName, CurrentOccupancy, MaxCapacity, CrowdLevel, UpdatedTime, BusinessId FROM (" +
                "  SELECT *, ROW_NUMBER() OVER (PARTITION BY LOWER(LTRIM(RTRIM(BusinessName))) ORDER BY Id DESC) AS rn " +
                "  FROM dbo.Crowd" +
                ") t WHERE t.rn = 1 ORDER BY Id DESC");
        }

        public DataSet GetAllQueues()
        {
            return Query("SELECT *, ISNULL(QueueType,'Online') AS QueueTypeDisplay FROM dbo.Queue ORDER BY Id DESC");
        }

        // ------------------------------------------------------------------
        // Queue Booking, My Queue & Queue History
        // ------------------------------------------------------------------

        public bool BookOnlineToken(int userId, string customerName, string businessName, string serviceName, out string tokenNo, out string errorMsg)
        {
            tokenNo = string.Empty;
            errorMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(businessName) || string.IsNullOrWhiteSpace(serviceName))
            {
                errorMsg = "Please choose a valid business and service.";
                return false;
            }

            int bizId = 0;
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    bool paused = false;
                    string bizStatus = string.Empty;

                    using (SqlCommand bCmd = new SqlCommand(
                        "SELECT TOP 1 Id, Status, ISNULL(QueuePaused,0) AS QueuePaused FROM dbo.Business WITH (HOLDLOCK) " +
                        "WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)", con, tx))
                    {
                        bCmd.Parameters.AddWithValue("@bn", businessName.Trim());
                        using (SqlDataReader r = bCmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                errorMsg = "Selected business was not found.";
                                return false;
                            }
                            bizId = Convert.ToInt32(r["Id"]);
                            bizStatus = r["Status"].ToString().Trim();
                            paused = Convert.ToBoolean(r["QueuePaused"]);
                        }
                    }

                    if (!bizStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                        errorMsg = "This business is not currently accepting queue bookings.";
                        return false;
                    }
                    if (paused)
                    {
                        errorMsg = "This business has temporarily paused its queue. Please try again shortly.";
                        return false;
                    }

                    using (SqlCommand dupCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Queue WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE (UserId=@uid OR (@uid=0 AND LOWER(LTRIM(RTRIM(CustomerName)))=LOWER(@cnm))) " +
                        "AND (BusinessId=@bid OR LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) " +
                        "AND Status IN ('Waiting','Serving')", con, tx))
                    {
                        dupCmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                        dupCmd.Parameters.AddWithValue("@cnm", (customerName ?? string.Empty).Trim());
                        dupCmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        dupCmd.Parameters.AddWithValue("@bn", businessName.Trim());
                        if (Convert.ToInt32(dupCmd.ExecuteScalar()) > 0)
                        {
                            errorMsg = "You already have an active token at " + businessName.Trim() + ".";
                            return false;
                        }
                    }

                    string prefix = "T-";
                    using (SqlCommand pCmd = new SqlCommand("SELECT TOP 1 TokenPrefix FROM dbo.Settings ORDER BY Id ASC", con, tx))
                    {
                        object pVal = pCmd.ExecuteScalar();
                        if (pVal != null && pVal != DBNull.Value && !string.IsNullOrWhiteSpace(pVal.ToString()))
                        {
                            prefix = pVal.ToString().Trim();
                        }
                    }

                    using (SqlCommand maxCmd = new SqlCommand("SELECT ISNULL(MAX(Id), 0) FROM dbo.Queue WITH (UPDLOCK, HOLDLOCK)", con, tx))
                    {
                        int nextNum = 101 + Convert.ToInt32(maxCmd.ExecuteScalar());
                        tokenNo = prefix + nextNum;
                    }

                    string joinedTime = DateTime.Now.ToString("hh:mm tt");
                    using (SqlCommand ins = new SqlCommand(
                        "INSERT INTO dbo.Queue(TokenNumber, CustomerName, BusinessName, ServiceName, Status, JoinedTime, BusinessId, UserId, QueueType, CreatedAt) " +
                        "VALUES(@tkn, @cnm, @bnm, @srv, 'Waiting', @tm, @bid, @uid, 'Online', GETDATE())", con, tx))
                    {
                        ins.Parameters.AddWithValue("@tkn", tokenNo);
                        ins.Parameters.AddWithValue("@cnm", (customerName ?? string.Empty).Trim());
                        ins.Parameters.AddWithValue("@bnm", businessName.Trim());
                        ins.Parameters.AddWithValue("@srv", serviceName.Trim());
                        ins.Parameters.AddWithValue("@tm", joinedTime);
                        ins.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        ins.Parameters.Add("@uid", SqlDbType.Int).Value = userId > 0 ? (object)userId : DBNull.Value;
                        ins.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }

            SyncCrowdOccupancy(bizId, businessName);
            CreateNotification("user", customerName, "Queue Token Generated", "Token " + tokenNo + " booked at " + businessName + " (" + serviceName + ").", "success");
            CreateNotification("business", businessName, "New Customer in Queue", customerName + " joined queue with Token " + tokenNo + " for " + serviceName + ".", "info");
            return true;
        }

        public DataSet GetUserQueues(int userId, string fallbackCustomerName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT q.*, ISNULL(q.QueueType,'Online') AS QueueTypeDisplay, " +
                "CASE WHEN q.Status='Waiting' THEN " +
                "  1 + (SELECT COUNT(*) FROM dbo.Queue q2 WHERE q2.Status='Waiting' AND q2.Id < q.Id AND (q2.BusinessName=q.BusinessName OR (q2.BusinessId IS NOT NULL AND q2.BusinessId=q.BusinessId))) " +
                "ELSE 0 END AS QueuePosition, " +
                "CASE WHEN q.Status='Waiting' THEN " +
                "  (1 + (SELECT COUNT(*) FROM dbo.Queue q2 WHERE q2.Status='Waiting' AND q2.Id < q.Id AND (q2.BusinessName=q.BusinessName OR (q2.BusinessId IS NOT NULL AND q2.BusinessId=q.BusinessId)))) * " +
                "  ISNULL((SELECT TOP 1 CASE WHEN ISNULL(c.DurationMinutes,0) > 0 THEN c.DurationMinutes ELSE 12 END FROM dbo.Counter c WHERE LOWER(LTRIM(RTRIM(c.BusinessName)))=LOWER(LTRIM(RTRIM(q.BusinessName))) AND LOWER(LTRIM(RTRIM(c.ServiceName)))=LOWER(LTRIM(RTRIM(q.ServiceName))) AND c.Status='Active'), 12) " +
                "ELSE 0 END AS EstWaitMinutes " +
                "FROM dbo.Queue q " +
                "WHERE (q.UserId=@uid AND @uid > 0) OR (q.UserId IS NULL AND LOWER(LTRIM(RTRIM(q.CustomerName)))=LOWER(@cnm)) " +
                "ORDER BY q.Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.AddWithValue("@cnm", (fallbackCustomerName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow GetUserQueueByIdOwned(int id, int userId, string fallbackCustomerName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Queue WHERE Id=@id " +
                "AND ((UserId=@uid AND @uid > 0) OR (UserId IS NULL AND LOWER(LTRIM(RTRIM(CustomerName)))=LOWER(@cnm)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.AddWithValue("@cnm", (fallbackCustomerName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
        }

        public bool CancelTokenOwned(int id, int userId, string fallbackCustomerName, out string errorMsg)
        {
            errorMsg = string.Empty;
            DataRow row = GetUserQueueByIdOwned(id, userId, fallbackCustomerName);
            if (row == null)
            {
                errorMsg = "You do not have permission to cancel this token.";
                return false;
            }
            string currentStatus = row["Status"].ToString().Trim();
            if (!currentStatus.Equals("Waiting", StringComparison.OrdinalIgnoreCase))
            {
                errorMsg = "Only waiting tokens can be cancelled (current status: " + currentStatus + ").";
                return false;
            }

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Queue SET Status='Cancelled', CompletedAt=GETDATE() WHERE Id=@id AND Status='Waiting'", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }

            string bnm = row["BusinessName"].ToString();
            string tkn = row["TokenNumber"].ToString();
            int bizId = row["BusinessId"] != DBNull.Value ? Convert.ToInt32(row["BusinessId"]) : 0;
            SyncCrowdOccupancy(bizId, bnm);
            CreateNotification("business", bnm, "Token Cancelled by Customer", (fallbackCustomerName ?? "Customer") + " cancelled waiting token " + tkn + ".", "warning");
            return true;
        }

        public bool UpdateOwnedService(int id, int userId, string fallbackCustomerName, string businessName, string serviceName, out string errorMsg)
        {
            errorMsg = string.Empty;
            DataRow row = GetUserQueueByIdOwned(id, userId, fallbackCustomerName);
            if (row == null)
            {
                errorMsg = "You do not have permission to modify this token.";
                return false;
            }
            if (!row["Status"].ToString().Equals("Waiting", StringComparison.OrdinalIgnoreCase))
            {
                errorMsg = "Only waiting tokens can be edited.";
                return false;
            }

            int bizId = 0;
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlCommand b = new SqlCommand("SELECT TOP 1 Id FROM dbo.Business WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)", con))
                {
                    b.Parameters.AddWithValue("@bn", (businessName ?? string.Empty).Trim());
                    object res = b.ExecuteScalar();
                    if (res != null && res != DBNull.Value) bizId = Convert.ToInt32(res);
                }

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE dbo.Queue SET BusinessName=@bn, BusinessId=@bid, ServiceName=@srv WHERE Id=@id AND Status='Waiting'", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmd.Parameters.AddWithValue("@bn", (businessName ?? string.Empty).Trim());
                    cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId > 0 ? (object)bizId : DBNull.Value;
                    cmd.Parameters.AddWithValue("@srv", (serviceName ?? string.Empty).Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            return true;
        }

        // ------------------------------------------------------------------
        // Favorites
        // ------------------------------------------------------------------

        public void AddFavorite(string userEmail, int bizId, int? userId = null)
        {
            if (IsFavorite(userEmail, bizId)) return;
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int resolvedUid = userId ?? 0;
                if (resolvedUid <= 0 && !string.IsNullOrWhiteSpace(userEmail))
                {
                    using (SqlCommand u = new SqlCommand("SELECT TOP 1 Id FROM dbo.Register WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
                    {
                        u.Parameters.AddWithValue("@em", userEmail.Trim());
                        object res = u.ExecuteScalar();
                        if (res != null && res != DBNull.Value) resolvedUid = Convert.ToInt32(res);
                    }
                }

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO dbo.Favorites(UserEmail, BusinessId, UserId) VALUES(@em, @bid, @uid)", con))
                {
                    cmd.Parameters.AddWithValue("@em", (userEmail ?? string.Empty).Trim());
                    cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = resolvedUid > 0 ? (object)resolvedUid : DBNull.Value;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool IsFavorite(string userEmail, int bizId)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Favorites WHERE LOWER(LTRIM(RTRIM(UserEmail)))=LOWER(@em) AND BusinessId=@bid", con))
            {
                cmd.Parameters.AddWithValue("@em", (userEmail ?? string.Empty).Trim());
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void ToggleFavorite(string userEmail, int bizId, int? userId = null)
        {
            if (IsFavorite(userEmail, bizId))
                RemoveFavoriteByBusiness(userEmail, bizId);
            else
                AddFavorite(userEmail, bizId, userId);
        }

        public DataSet GetUserFavorites(string userEmail)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT f.Id AS FavId, b.*, ISNULL(c.Icon, '') AS CatIcon " +
                "FROM dbo.Favorites f " +
                "INNER JOIN dbo.Business b ON f.BusinessId = b.Id " +
                "LEFT JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE LOWER(LTRIM(RTRIM(f.UserEmail)))=LOWER(@em) AND b.Status='Active' " +
                "ORDER BY f.Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@em", (userEmail ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void RemoveFavoriteByBusiness(string userEmail, int bizId)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM dbo.Favorites WHERE LOWER(LTRIM(RTRIM(UserEmail)))=LOWER(@em) AND BusinessId=@bid", con))
            {
                cmd.Parameters.AddWithValue("@em", (userEmail ?? string.Empty).Trim());
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool RemoveFavoriteByIdOwned(int favId, string userEmail)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM dbo.Favorites WHERE Id=@id AND LOWER(LTRIM(RTRIM(UserEmail)))=LOWER(@em)", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = favId;
                cmd.Parameters.AddWithValue("@em", (userEmail ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ------------------------------------------------------------------
        // Reviews
        // ------------------------------------------------------------------

        public void SubmitReview(string bnm, string unm, string rt, string cmt, string rpl = "Pending", int? userId = null)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int bizId = 0;
                using (SqlCommand b = new SqlCommand("SELECT TOP 1 Id FROM dbo.Business WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)", con))
                {
                    b.Parameters.AddWithValue("@bn", (bnm ?? string.Empty).Trim());
                    object res = b.ExecuteScalar();
                    if (res != null && res != DBNull.Value) bizId = Convert.ToInt32(res);
                }

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO dbo.Review(BusinessName, UserName, Rating, Comment, Reply, BusinessId, UserId) " +
                    "VALUES(@bn, @un, @rt, @cmt, @rpl, @bid, @uid)", con))
                {
                    cmd.Parameters.AddWithValue("@bn", (bnm ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@un", (unm ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@rt", (rt ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@cmt", (cmt ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@rpl", string.IsNullOrWhiteSpace(rpl) ? "Pending" : rpl.Trim());
                    cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId > 0 ? (object)bizId : DBNull.Value;
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId.HasValue && userId.Value > 0 ? (object)userId.Value : DBNull.Value;
                    cmd.ExecuteNonQuery();
                }
            }

            CreateNotification("business", bnm, "New Customer Review", unm + " rated your business " + rt + " stars.", "info");
        }

        public DataSet GetUserReviews(int userId, string fallbackUserName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Review " +
                "WHERE (UserId=@uid AND @uid > 0) OR (UserId IS NULL AND LOWER(LTRIM(RTRIM(UserName)))=LOWER(@unm)) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.AddWithValue("@unm", (fallbackUserName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow GetUserReviewByIdOwned(int id, int userId, string fallbackUserName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Review WHERE Id=@id " +
                "AND ((UserId=@uid AND @uid > 0) OR (UserId IS NULL AND LOWER(LTRIM(RTRIM(UserName)))=LOWER(@unm)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.AddWithValue("@unm", (fallbackUserName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
        }

        public bool UpdateReviewOwned(int id, int userId, string fallbackUserName, string bnm, string rt, string cmt)
        {
            if (GetUserReviewByIdOwned(id, userId, fallbackUserName) == null) return false;
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Review SET BusinessName=@bn, Rating=@rt, Comment=@cmt WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@bn", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rt", (rt ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cmt", (cmt ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteReviewOwned(int id, int userId, string fallbackUserName)
        {
            if (GetUserReviewByIdOwned(id, userId, fallbackUserName) == null) return false;
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Review WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ------------------------------------------------------------------
        // Complaints
        // ------------------------------------------------------------------

        public void SubmitComplaint(string vn, string cmp, string iss, string pri, string st = "Pending", int? userId = null)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int bizId = 0;
                using (SqlCommand b = new SqlCommand("SELECT TOP 1 Id FROM dbo.Business WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@vn)", con))
                {
                    b.Parameters.AddWithValue("@vn", (vn ?? string.Empty).Trim());
                    object res = b.ExecuteScalar();
                    if (res != null && res != DBNull.Value) bizId = Convert.ToInt32(res);
                }

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO dbo.Complaint(Venue, Complainant, Issue, Priority, Status, BusinessId, UserId) " +
                    "VALUES(@vn, @cmp, @iss, @pri, @st, @bid, @uid)", con))
                {
                    cmd.Parameters.AddWithValue("@vn", (vn ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@cmp", (cmp ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@iss", (iss ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@pri", (pri ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Pending" : st.Trim());
                    cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId > 0 ? (object)bizId : DBNull.Value;
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId.HasValue && userId.Value > 0 ? (object)userId.Value : DBNull.Value;
                    cmd.ExecuteNonQuery();
                }
            }

            CreateNotification("business", vn, "New Complaint Filed", cmp + " raised a " + pri + " priority complaint.", "warning");
            CreateNotification("admin", "Superadmin", "New User Complaint", cmp + " filed a complaint against " + vn + ".", "warning");
        }

        public DataSet GetUserComplaints(int userId, string fallbackComplainant)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Complaint " +
                "WHERE (UserId=@uid AND @uid > 0) OR (UserId IS NULL AND LOWER(LTRIM(RTRIM(Complainant)))=LOWER(@cmp)) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.AddWithValue("@cmp", (fallbackComplainant ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow GetUserComplaintByIdOwned(int id, int userId, string fallbackComplainant)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Complaint WHERE Id=@id " +
                "AND ((UserId=@uid AND @uid > 0) OR (UserId IS NULL AND LOWER(LTRIM(RTRIM(Complainant)))=LOWER(@cmp)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.AddWithValue("@cmp", (fallbackComplainant ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
        }

        public bool UpdateComplaintOwned(int id, int userId, string fallbackComplainant, string vn, string iss, string pri)
        {
            if (GetUserComplaintByIdOwned(id, userId, fallbackComplainant) == null) return false;
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Complaint SET Venue=@vn, Issue=@iss, Priority=@pri WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@vn", (vn ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@iss", (iss ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@pri", (pri ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteComplaintOwned(int id, int userId, string fallbackComplainant)
        {
            if (GetUserComplaintByIdOwned(id, userId, fallbackComplainant) == null) return false;
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Complaint WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ------------------------------------------------------------------
        // Notifications
        // ------------------------------------------------------------------

        public void CreateNotification(string role, string rec, string ttl, string msg, string tp)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Notifications(Role, Recipient, Title, Message, Type, IsRead) " +
                "VALUES(@r, @rc, @t, @m, @p, 0)", con))
            {
                cmd.Parameters.AddWithValue("@r", (role ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rc", (rec ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@t", (ttl ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@m", (msg ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@p", string.IsNullOrWhiteSpace(tp) ? "info" : tp.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet GetUserNotifications(string uName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Notifications " +
                "WHERE LOWER(LTRIM(RTRIM(Role)))='user' AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@rc", (uName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public int GetUserUnreadNotificationCount(string uName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Notifications " +
                "WHERE IsRead=0 AND LOWER(LTRIM(RTRIM(Role)))='user' AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.AddWithValue("@rc", (uName ?? string.Empty).Trim());
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool MarkNotificationReadOwned(int id, string uName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Notifications SET IsRead=1 WHERE Id=@id AND LOWER(LTRIM(RTRIM(Role)))='user' AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@rc", (uName ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public void MarkAllUserNotificationsRead(string uName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Notifications SET IsRead=1 WHERE LOWER(LTRIM(RTRIM(Role)))='user' AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.AddWithValue("@rc", (uName ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool DeleteNotificationOwned(int id, string uName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM dbo.Notifications WHERE Id=@id AND LOWER(LTRIM(RTRIM(Role)))='user' AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@rc", (uName ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private void SyncCrowdOccupancy(int bizId, string bizName)
        {
            string bn = (bizName ?? string.Empty).Trim();
            if (bizId <= 0 && bn == "") return;

            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    con.Open();

                    int liveOcc = 0;
                    using (SqlCommand cOcc = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Queue WHERE (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn))) AND Status IN ('Waiting', 'Serving')", con))
                    {
                        cOcc.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        cOcc.Parameters.AddWithValue("@bn", bn);
                        liveOcc = Convert.ToInt32(cOcc.ExecuteScalar());
                    }

                    int maxCap = 50;
                    int existingId = 0;
                    using (SqlCommand cCrowd = new SqlCommand(
                        "SELECT TOP 1 Id, MaxCapacity FROM dbo.Crowd WHERE BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) ORDER BY Id DESC", con))
                    {
                        cCrowd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        cCrowd.Parameters.AddWithValue("@bn", bn);
                        using (SqlDataReader r = cCrowd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                existingId = Convert.ToInt32(r["Id"]);
                                int parsedCap;
                                if (int.TryParse(r["MaxCapacity"].ToString().Trim(), out parsedCap) && parsedCap > 0)
                                    maxCap = parsedCap;
                            }
                        }
                    }

                    if (existingId == 0)
                    {
                        using (SqlCommand cBiz = new SqlCommand(
                            "SELECT TOP 1 Capacity FROM dbo.Business WHERE Id=@bid OR LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)", con))
                        {
                            cBiz.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                            cBiz.Parameters.AddWithValue("@bn", bn);
                            object res = cBiz.ExecuteScalar();
                            int parsedCap;
                            if (res != null && res != DBNull.Value && int.TryParse(res.ToString().Trim(), out parsedCap) && parsedCap > 0)
                                maxCap = parsedCap;
                        }
                    }

                    double pct = maxCap > 0 ? (liveOcc * 100.0) / maxCap : 0;
                    string level = pct >= 80 ? "High" : (pct >= 50 ? "Moderate" : "Low");
                    string updatedTime = DateTime.Now.ToString("hh:mm tt");

                    if (existingId > 0)
                    {
                        using (SqlCommand upd = new SqlCommand(
                            "UPDATE dbo.Crowd SET CurrentOccupancy=@occ, MaxCapacity=@cap, CrowdLevel=@lvl, UpdatedTime=@tm WHERE Id=@id", con))
                        {
                            upd.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                            upd.Parameters.AddWithValue("@occ", liveOcc.ToString());
                            upd.Parameters.AddWithValue("@cap", maxCap.ToString());
                            upd.Parameters.AddWithValue("@lvl", level);
                            upd.Parameters.AddWithValue("@tm", updatedTime);
                            upd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (SqlCommand ins = new SqlCommand(
                            "INSERT INTO dbo.Crowd(BusinessName, CurrentOccupancy, MaxCapacity, CrowdLevel, UpdatedTime, BusinessId) VALUES(@bn, @occ, @cap, @lvl, @tm, @bid)", con))
                        {
                            ins.Parameters.AddWithValue("@bn", bn);
                            ins.Parameters.AddWithValue("@occ", liveOcc.ToString());
                            ins.Parameters.AddWithValue("@cap", maxCap.ToString());
                            ins.Parameters.AddWithValue("@lvl", level);
                            ins.Parameters.AddWithValue("@tm", updatedTime);
                            ins.Parameters.Add("@bid", SqlDbType.Int).Value = bizId > 0 ? (object)bizId : DBNull.Value;
                            ins.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (SqlException)
            {
                // Keep booking/cancellation resilient if crowd sync fails
            }
        }

        private DataSet Query(string sql)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }
    }
}
