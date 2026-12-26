using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    /// <summary>
    /// Single shared Business Logic class for the entire Business module
    /// (plus parameterized Admin/Public Business directory queries).
    /// All pages under /business/ call ONLY this class.
    /// </summary>
    public class business_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        // ------------------------------------------------------------------
        // Authentication & Registration / Profile
        // ------------------------------------------------------------------

        public bool AuthenticateBusiness(
            string email,
            string plainPassword,
            out int bizId,
            out string bizName,
            out string category,
            out string status,
            out string normalizedEmail)
        {
            bizId = 0;
            bizName = string.Empty;
            category = string.Empty;
            status = string.Empty;
            normalizedEmail = string.Empty;

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 Id, BusinessName, Category, Status, Email, Password " +
                "FROM dbo.Business WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
            {
                cmd.Parameters.AddWithValue("@em", (email ?? string.Empty).Trim());
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return false;
                    string storedHash = r["Password"].ToString();
                    if (!app_security.VerifyPassword(plainPassword, storedHash)) return false;

                    bizId = Convert.ToInt32(r["Id"]);
                    bizName = r["BusinessName"].ToString();
                    category = r["Category"].ToString();
                    status = r["Status"].ToString().Trim();
                    normalizedEmail = r["Email"].ToString();
                    return true;
                }
            }
        }

        public bool EmailExists(string email, int excludeId = 0)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Business WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em) AND Id <> @exId", con))
            {
                cmd.Parameters.AddWithValue("@em", (email ?? string.Empty).Trim());
                cmd.Parameters.Add("@exId", SqlDbType.Int).Value = excludeId;
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int GetCategoryIdByName(string categoryName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 Id FROM dbo.Category WHERE LOWER(LTRIM(RTRIM(CategoryName)))=LOWER(@cn)", con))
            {
                cmd.Parameters.AddWithValue("@cn", (categoryName ?? string.Empty).Trim());
                con.Open();
                object res = cmd.ExecuteScalar();
                return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
            }
        }

        public void insert(int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string pass, string st, string img)
        {
            int resolvedCid = cid > 0 ? cid : GetCategoryIdByName(cat);
            string passHash = pass != null && pass.StartsWith("PBKDF2$", StringComparison.Ordinal)
                ? pass
                : app_security.HashPassword(string.IsNullOrWhiteSpace(pass) ? Guid.NewGuid().ToString("N") : pass.Trim());

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Business(CatId, FullName, Phone, Email, BusinessName, Category, Address, Capacity, OpenTime, CloseTime, Password, Status, Image, QueuePaused) " +
                "VALUES(@cid, @fnm, @phn, @eml, @bnm, @cat, @addr, @cap, @op, @cl, @pw, @st, @img, 0)", con))
            {
                cmd.Parameters.Add("@cid", SqlDbType.Int).Value = resolvedCid > 0 ? (object)resolvedCid : DBNull.Value;
                cmd.Parameters.AddWithValue("@fnm", (fnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@phn", (phn ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@eml", (eml ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@bnm", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cat", (cat ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@addr", (addr ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cap", (cap ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@op", (optm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cl", (cltm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@pw", passHash);
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Pending" : st.Trim());
                cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet select()
        {
            return Query("SELECT * FROM dbo.Business ORDER BY Id DESC");
        }

        public DataSet selectFiltered(string search, string statusFilter, string categoryFilter)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Business " +
                "WHERE (@q='' OR BusinessName LIKE '%' + @q + '%' OR FullName LIKE '%' + @q + '%' OR Email LIKE '%' + @q + '%') " +
                "AND (@st='All' OR LTRIM(RTRIM(Status))=@st) " +
                "AND (@cat='All' OR LTRIM(RTRIM(LOWER(Category)))=LOWER(@cat)) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@q", (search ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(statusFilter) ? "All" : statusFilter.Trim());
                cmd.Parameters.AddWithValue("@cat", string.IsNullOrWhiteSpace(categoryFilter) ? "All" : categoryFilter.Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectActiveExplore()
        {
            return Query(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM dbo.Business b " +
                "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status='Active' AND c.Status='Active'");
        }

        public DataSet selectbyCategoryId(int cid)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM dbo.Business b " +
                "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status='Active' AND c.Status='Active' AND c.Id=@cid", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@cid", SqlDbType.Int).Value = cid;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyCategory(string cat)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM dbo.Business b " +
                "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status='Active' AND c.Status='Active' AND LTRIM(RTRIM(LOWER(c.CategoryName)))=LTRIM(RTRIM(LOWER(@cat)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@cat", (cat ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectDetailsWithIcon(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM dbo.Business b " +
                "LEFT JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyId(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Business WHERE Id=@id", con))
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Business WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em)", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@em", (eml ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void update(int id, int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string passOrBlank, string st, string img)
        {
            int resolvedCid = cid > 0 ? cid : GetCategoryIdByName(cat);
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                string sql =
                    "UPDATE dbo.Business SET CatId=@cid, FullName=@fnm, Phone=@phn, Email=@eml, BusinessName=@bnm, " +
                    "Category=@cat, Address=@addr, Capacity=@cap, OpenTime=@op, CloseTime=@cl, Status=@st, Image=@img";

                bool updatePass = !string.IsNullOrWhiteSpace(passOrBlank);
                if (updatePass)
                {
                    sql += ", Password=@pw";
                }
                sql += " WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@cid", SqlDbType.Int).Value = resolvedCid > 0 ? (object)resolvedCid : DBNull.Value;
                    cmd.Parameters.AddWithValue("@fnm", (fnm ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@phn", (phn ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@eml", (eml ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@bnm", (bnm ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@cat", (cat ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@addr", (addr ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@cap", (cap ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@op", (optm ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@cl", (cltm ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Active" : st.Trim());
                    cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                    if (updatePass)
                    {
                        string hash = passOrBlank.StartsWith("PBKDF2$", StringComparison.Ordinal)
                            ? passOrBlank
                            : app_security.HashPassword(passOrBlank.Trim());
                        cmd.Parameters.AddWithValue("@pw", hash);
                    }
                    cmd.ExecuteNonQuery();
                }

                // Keep name-joined historical columns synchronized via BusinessId FK
                SyncBusinessNameReferences(con, id, (bnm ?? string.Empty).Trim());
            }
        }

        public bool UpdateBusinessProfileOwned(
            int bizId,
            string fullName,
            string phone,
            string email,
            string bizName,
            string categoryName,
            string address,
            string capacity,
            string openTime,
            string closeTime,
            string newPlainPassword,
            string imagePath,
            out string errorMsg)
        {
            errorMsg = string.Empty;
            if (!app_security.IsValidEmail(email))
            {
                errorMsg = "Please enter a valid business email address.";
                return false;
            }
            if (!app_security.IsValidPhone(phone))
            {
                errorMsg = "Please enter a valid contact phone number (7-15 digits).";
                return false;
            }
            if (EmailExists(email, bizId))
            {
                errorMsg = "Another business already uses this email address.";
                return false;
            }

            DataSet dsCurrent = selectbyId(bizId);
            if (dsCurrent.Tables.Count == 0 || dsCurrent.Tables[0].Rows.Count == 0)
            {
                errorMsg = "Business account not found.";
                return false;
            }

            string currentStatus = dsCurrent.Tables[0].Rows[0]["Status"].ToString();
            int cid = GetCategoryIdByName(categoryName);
            // Password updates are handled exclusively via ChangeBusinessPassword with current-password verification
            update(bizId, cid, fullName, app_security.NormalizePhone(phone), email, bizName, categoryName, address, capacity, openTime, closeTime, "", currentStatus, imagePath);
            return true;
        }

        // Simple ADO.NET helper: fetch stored password hash for a business
        public string selectBusinessPassword(int id)
        {
            using (SqlConnection con = getcon())
            using (SqlCommand cmd = new SqlCommand("select top 1 Password from dbo.Business where Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                object res = cmd.ExecuteScalar();
                return res != null && res != DBNull.Value ? res.ToString() : null;
            }
        }

        // Simple ADO.NET helper: update password hash for a business
        public int updateBusinessPassword(int id, string newHash)
        {
            using (SqlConnection con = getcon())
            using (SqlCommand cmd = new SqlCommand("update dbo.Business set Password=@pw where Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@pw", newHash);
                return cmd.ExecuteNonQuery();
            }
        }

        public bool ChangeBusinessPassword(
            int bizId,
            string currentPlainPassword,
            string newPlainPassword,
            string confirmPlainPassword,
            out string errorMsg)
        {
            errorMsg = "";

            if (bizId <= 0) { errorMsg = "Session expired. Please sign in again."; return false; }
            if (string.IsNullOrEmpty(currentPlainPassword)) { errorMsg = "Please enter your current password."; return false; }
            if (string.IsNullOrEmpty(newPlainPassword)) { errorMsg = "Please enter a new password."; return false; }
            if (string.IsNullOrEmpty(confirmPlainPassword)) { errorMsg = "Please confirm your new password."; return false; }

            try
            {
                // 1. Always verify current password against the database FIRST before checking new-password rules
                string storedHash = selectBusinessPassword(bizId);
                if (storedHash == null) { errorMsg = "Business account not found."; return false; }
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
                string newHash = app_security.HashPassword(newPlainPassword);
                if (updateBusinessPassword(bizId, newHash) <= 0)
                {
                    errorMsg = "Unable to update password. Please try again.";
                    return false;
                }
                return true;
            }
            catch (SqlException)
            {
                errorMsg = "A database error occurred while updating your password. Please try again later.";
                return false;
            }
        }

        public void UpdateStatusAdmin(int id, string newStatus, string adminEmail)
        {
            string bnm = string.Empty;
            DataSet ds = selectbyId(id);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                bnm = ds.Tables[0].Rows[0]["BusinessName"].ToString();
            }

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Business SET Status=@st WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@st", newStatus);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            if (!string.IsNullOrEmpty(bnm))
            {
                string tp = newStatus == "Active" ? "success" : "warning";
                InsertNotification("business", bnm, "Account Status: " + newStatus, "Administrator changed your account status to " + newStatus + ".", tp);
            }

            app_security.LogAudit("admin", adminEmail, "BusinessStatusChange", "Business", id.ToString(), bnm + " status set to " + newStatus);
        }

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    foreach (string table in new[] { "Queue", "Counter", "Crowd", "Review", "Complaint" })
                    {
                        using (SqlCommand clr = new SqlCommand("UPDATE dbo." + table + " SET BusinessId=NULL WHERE BusinessId=@id", con, tx))
                        {
                            clr.Parameters.Add("@id", SqlDbType.Int).Value = id;
                            clr.ExecuteNonQuery();
                        }
                    }
                    using (SqlCommand delFav = new SqlCommand("DELETE FROM dbo.Favorites WHERE BusinessId=@id", con, tx))
                    {
                        delFav.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        delFav.ExecuteNonQuery();
                    }
                    using (SqlCommand delBiz = new SqlCommand("DELETE FROM dbo.Business WHERE Id=@id", con, tx))
                    {
                        delBiz.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        delBiz.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }

        private static void SyncBusinessNameReferences(SqlConnection con, int bizId, string newBizName)
        {
            if (string.IsNullOrEmpty(newBizName)) return;
            foreach (string tbl in new[] { "Queue", "Counter", "Crowd", "Review" })
            {
                using (SqlCommand c = new SqlCommand("UPDATE dbo." + tbl + " SET BusinessName=@bn WHERE BusinessId=@bid", con))
                {
                    c.Parameters.AddWithValue("@bn", newBizName);
                    c.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                    c.ExecuteNonQuery();
                }
            }
        }

        // ------------------------------------------------------------------
        // Business Dashboard, Notifications & Categories (for /business/*)
        // ------------------------------------------------------------------

        public DataSet GetActiveCategories()
        {
            return Query("SELECT Id, CategoryName, Icon, Capacity FROM dbo.Category WHERE Status='Active' ORDER BY CategoryName");
        }

        public DataSet GetBusinessNotifications(string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Notifications " +
                "WHERE LOWER(LTRIM(RTRIM(Role)))='business' AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@rc", (bizName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public int GetBusinessUnreadNotificationCount(string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Notifications " +
                "WHERE IsRead=0 AND LOWER(LTRIM(RTRIM(Role)))='business' AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.AddWithValue("@rc", (bizName ?? string.Empty).Trim());
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void MarkAllBusinessNotificationsRead(string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Notifications SET IsRead=1 WHERE LOWER(LTRIM(RTRIM(Role)))='business' AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.AddWithValue("@rc", (bizName ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ------------------------------------------------------------------
        // Business Queue Operations (Single Source inside business_bl.cs)
        // ------------------------------------------------------------------

        public bool IsQueuePaused(int bizId)
        {
            if (bizId <= 0) return false;
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(QueuePaused, 0) FROM dbo.Business WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = bizId;
                con.Open();
                object res = cmd.ExecuteScalar();
                return res != null && res != DBNull.Value && Convert.ToBoolean(res);
            }
        }

        public void SetQueuePaused(int bizId, bool paused)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Business SET QueuePaused=@p WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = bizId;
                cmd.Parameters.Add("@p", SqlDbType.Bit).Value = paused;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet GetQueuesByBusiness(int bizId, string bizName, string statusFilter = "All", string queueTypeFilter = "All")
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Queue " +
                "WHERE (BusinessId=@bid OR (@bid=0 AND LTRIM(RTRIM(LOWER(BusinessName)))=LOWER(@bn))) " +
                "AND (@st='All' OR LTRIM(RTRIM(Status))=@st) " +
                "AND (@qt='All' OR ISNULL(QueueType,'Online')=@qt) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(statusFilter) ? "All" : statusFilter.Trim());
                cmd.Parameters.AddWithValue("@qt", string.IsNullOrWhiteSpace(queueTypeFilter) ? "All" : queueTypeFilter.Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow GetQueueByIdOwned(int queueId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Queue WHERE Id=@qid AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@qid", SqlDbType.Int).Value = queueId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
        }

        public bool GenerateWalkInToken(int bizId, string bizName, string customerName, string serviceName, out string tokenNo, out string errorMsg)
        {
            tokenNo = string.Empty;
            errorMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(customerName))
            {
                errorMsg = "Please enter customer name for walk-in token.";
                return false;
            }
            if (IsQueuePaused(bizId))
            {
                errorMsg = "Queue is currently paused. Resume the queue before issuing new walk-in tokens.";
                return false;
            }

            string prefix = GetTokenPrefix();
            string joinedTime = DateTime.Now.ToString("hh:mm tt");

            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (SqlCommand maxCmd = new SqlCommand("SELECT ISNULL(MAX(Id), 0) FROM dbo.Queue WITH (UPDLOCK, HOLDLOCK)", con, tx))
                    {
                        int nextNum = 101 + Convert.ToInt32(maxCmd.ExecuteScalar());
                        tokenNo = prefix + nextNum;
                    }

                    using (SqlCommand ins = new SqlCommand(
                        "INSERT INTO dbo.Queue(TokenNumber, CustomerName, BusinessName, ServiceName, Status, JoinedTime, BusinessId, UserId, QueueType, CreatedAt) " +
                        "VALUES(@tkn, @cnm, @bnm, @srv, 'Waiting', @tm, @bid, NULL, 'Walk-in', GETDATE())", con, tx))
                    {
                        ins.Parameters.AddWithValue("@tkn", tokenNo);
                        ins.Parameters.AddWithValue("@cnm", customerName.Trim());
                        ins.Parameters.AddWithValue("@bnm", (bizName ?? string.Empty).Trim());
                        ins.Parameters.AddWithValue("@srv", string.IsNullOrWhiteSpace(serviceName) ? "General" : serviceName.Trim());
                        ins.Parameters.AddWithValue("@tm", joinedTime);
                        ins.Parameters.Add("@bid", SqlDbType.Int).Value = bizId > 0 ? (object)bizId : DBNull.Value;
                        ins.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }

            SyncCrowdOccupancy(bizId, bizName);
            return true;
        }

        public bool CallNextToken(int bizId, string bizName, out string calledToken, out string errorMsg)
        {
            calledToken = string.Empty;
            errorMsg = string.Empty;

            if (IsQueuePaused(bizId))
            {
                errorMsg = "Queue is currently paused. Resume queue before calling the next customer.";
                return false;
            }

            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    int activeCounters = 1;
                    using (SqlCommand cntCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Counter WITH (HOLDLOCK) WHERE (BusinessId=@bid OR LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) AND Status='Active' AND ISNULL(IsActive,1)=1", con, tx))
                    {
                        cntCmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        cntCmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        int c = Convert.ToInt32(cntCmd.ExecuteScalar());
                        if (c > 0) activeCounters = c;
                    }

                    using (SqlCommand srvCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Queue WITH (UPDLOCK, HOLDLOCK) WHERE (BusinessId=@bid OR LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) AND Status='Serving'", con, tx))
                    {
                        srvCmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        srvCmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        int currentlyServing = Convert.ToInt32(srvCmd.ExecuteScalar());
                        if (currentlyServing >= activeCounters)
                        {
                            errorMsg = "All " + activeCounters + " active counter(s) are already serving a customer. Complete or skip an active token first.";
                            return false;
                        }
                    }

                    int nextId = 0;
                    string cust = string.Empty;
                    string srv = string.Empty;
                    using (SqlCommand nextCmd = new SqlCommand(
                        "SELECT TOP 1 Id, TokenNumber, CustomerName, ServiceName FROM dbo.Queue WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE (BusinessId=@bid OR LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) AND Status='Waiting' ORDER BY Id ASC", con, tx))
                    {
                        nextCmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        nextCmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        using (SqlDataReader r = nextCmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                errorMsg = "No waiting tokens available in the queue.";
                                return false;
                            }
                            nextId = Convert.ToInt32(r["Id"]);
                            calledToken = r["TokenNumber"].ToString();
                            cust = r["CustomerName"].ToString();
                            srv = r["ServiceName"].ToString();
                        }
                    }

                    using (SqlCommand upd = new SqlCommand(
                        "UPDATE dbo.Queue SET Status='Serving', ServingStartedAt=ISNULL(ServingStartedAt, GETDATE()) WHERE Id=@id AND Status='Waiting'", con, tx))
                    {
                        upd.Parameters.Add("@id", SqlDbType.Int).Value = nextId;
                        if (upd.ExecuteNonQuery() == 0)
                        {
                            errorMsg = "Token was already claimed by another counter.";
                            return false;
                        }
                    }

                    tx.Commit();
                    NotifyCustomerIfOnline(cust, calledToken, bizName, srv, "Serving");
                    return true;
                }
            }
        }

        public bool UpdateQueueStatusOwned(int queueId, int bizId, string bizName, string newStatus, string serviceName, string customerName, out string errorMsg)
        {
            errorMsg = string.Empty;
            DataRow current = GetQueueByIdOwned(queueId, bizId, bizName);
            if (current == null)
            {
                errorMsg = "Unauthorized or missing queue token.";
                return false;
            }

            string prevStatus = current["Status"].ToString().Trim();
            string tokenNo = current["TokenNumber"].ToString();

            // Prevent setting multiple conflicting Serving tokens beyond counter capacity
            if (string.Equals(newStatus, "Serving", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(prevStatus, "Serving", StringComparison.OrdinalIgnoreCase))
            {
                using (SqlConnection conChk = new SqlConnection(s))
                {
                    conChk.Open();
                    int activeCounters = 1;
                    using (SqlCommand c1 = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Counter WHERE (BusinessId=@bid OR LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) AND Status='Active' AND ISNULL(IsActive,1)=1", conChk))
                    {
                        c1.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        c1.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        int cntVal = Convert.ToInt32(c1.ExecuteScalar());
                        if (cntVal > 0) activeCounters = cntVal;
                    }
                    using (SqlCommand c2 = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Queue WHERE (BusinessId=@bid OR LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) AND Status='Serving' AND Id <> @qid", conChk))
                    {
                        c2.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        c2.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        c2.Parameters.Add("@qid", SqlDbType.Int).Value = queueId;
                        if (Convert.ToInt32(c2.ExecuteScalar()) >= activeCounters)
                        {
                            errorMsg = "Cannot mark Serving: all " + activeCounters + " active counter(s) are currently busy.";
                            return false;
                        }
                    }
                }
            }

            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Queue SET CustomerName=@cnm, ServiceName=@srv, Status=@st, " +
                "ServingStartedAt = CASE WHEN @st='Serving' THEN ISNULL(ServingStartedAt, GETDATE()) ELSE ServingStartedAt END, " +
                "CompletedAt = CASE WHEN @st IN ('Completed','Cancelled','Skipped') THEN GETDATE() ELSE CompletedAt END " +
                "WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = queueId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cnm", string.IsNullOrWhiteSpace(customerName) ? current["CustomerName"].ToString() : customerName.Trim());
                cmd.Parameters.AddWithValue("@srv", string.IsNullOrWhiteSpace(serviceName) ? current["ServiceName"].ToString() : serviceName.Trim());
                cmd.Parameters.AddWithValue("@st", newStatus);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            SyncCrowdOccupancy(bizId, bizName);

            NotifyCustomerIfOnline(
                string.IsNullOrWhiteSpace(customerName) ? current["CustomerName"].ToString() : customerName.Trim(),
                tokenNo,
                bizName,
                string.IsNullOrWhiteSpace(serviceName) ? current["ServiceName"].ToString() : serviceName.Trim(),
                newStatus);

            return true;
        }

        public bool DeleteQueueOwned(int queueId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM dbo.Queue WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = queueId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ------------------------------------------------------------------
        // Business Services & Counters
        // ------------------------------------------------------------------

        public DataSet GetCountersByBusiness(int bizId, string bizName, string categoryFilter = "All")
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Counter " +
                "WHERE (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn))) " +
                "AND (@cat='All' OR LOWER(LTRIM(RTRIM(ISNULL(CategoryName,''))))=LOWER(@cat)) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cat", string.IsNullOrWhiteSpace(categoryFilter) ? "All" : categoryFilter.Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow GetCounterByIdOwned(int counterId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Counter WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = counterId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
        }

        public void SaveCounterOwned(int? counterId, int bizId, string bizName, string categoryName, string counterName, string serviceName, string staffName, int durationMin, string status)
        {
            int catId = GetCategoryIdByName(categoryName);
            bool isActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);
            string avgText = durationMin + " min";

            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                if (counterId.HasValue && counterId.Value > 0)
                {
                    using (SqlCommand upd = new SqlCommand(
                        "UPDATE dbo.Counter SET BusinessId=@bid, BusinessName=@bn, CategoryId=@cid, CategoryName=@cname, " +
                        "CounterName=@cnm, ServiceName=@srv, StaffName=@stf, AvgTime=@avg, DurationMinutes=@dur, Status=@st, IsActive=@act " +
                        "WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
                    {
                        upd.Parameters.Add("@id", SqlDbType.Int).Value = counterId.Value;
                        upd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        upd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        upd.Parameters.Add("@cid", SqlDbType.Int).Value = catId > 0 ? (object)catId : DBNull.Value;
                        upd.Parameters.AddWithValue("@cname", (categoryName ?? string.Empty).Trim());
                        upd.Parameters.AddWithValue("@cnm", (counterName ?? string.Empty).Trim());
                        upd.Parameters.AddWithValue("@srv", (serviceName ?? string.Empty).Trim());
                        upd.Parameters.AddWithValue("@stf", (staffName ?? string.Empty).Trim());
                        upd.Parameters.AddWithValue("@avg", avgText);
                        upd.Parameters.Add("@dur", SqlDbType.Int).Value = durationMin > 0 ? durationMin : 15;
                        upd.Parameters.AddWithValue("@st", isActive ? "Active" : "Inactive");
                        upd.Parameters.Add("@act", SqlDbType.Bit).Value = isActive;
                        upd.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (SqlCommand ins = new SqlCommand(
                        "INSERT INTO dbo.Counter(BusinessName, CounterName, ServiceName, StaffName, AvgTime, Status, BusinessId, CategoryId, CategoryName, DurationMinutes, IsActive) " +
                        "VALUES(@bn, @cnm, @srv, @stf, @avg, @st, @bid, @cid, @cname, @dur, @act)", con))
                    {
                        ins.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        ins.Parameters.AddWithValue("@cnm", (counterName ?? string.Empty).Trim());
                        ins.Parameters.AddWithValue("@srv", (serviceName ?? string.Empty).Trim());
                        ins.Parameters.AddWithValue("@stf", (staffName ?? string.Empty).Trim());
                        ins.Parameters.AddWithValue("@avg", avgText);
                        ins.Parameters.AddWithValue("@st", isActive ? "Active" : "Inactive");
                        ins.Parameters.Add("@bid", SqlDbType.Int).Value = bizId > 0 ? (object)bizId : DBNull.Value;
                        ins.Parameters.Add("@cid", SqlDbType.Int).Value = catId > 0 ? (object)catId : DBNull.Value;
                        ins.Parameters.AddWithValue("@cname", (categoryName ?? string.Empty).Trim());
                        ins.Parameters.Add("@dur", SqlDbType.Int).Value = durationMin > 0 ? durationMin : 15;
                        ins.Parameters.Add("@act", SqlDbType.Bit).Value = isActive;
                        ins.ExecuteNonQuery();
                    }
                }
            }
        }

        public bool ToggleCounterStatusOwned(int counterId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Counter SET Status = CASE WHEN Status='Active' THEN 'Inactive' ELSE 'Active' END, " +
                "IsActive = CASE WHEN Status='Active' THEN 0 ELSE 1 END " +
                "WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = counterId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteCounterOwned(int counterId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM dbo.Counter WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = counterId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ------------------------------------------------------------------
        // Business Crowd Management
        // ------------------------------------------------------------------

        public DataSet GetCrowdByBusiness(int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Crowd WHERE BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow GetCrowdByIdOwned(int crowdId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Crowd WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = crowdId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
        }

        public string ComputeCrowdLevel(int occupancy, int maxCapacity)
        {
            int lowPct = 50;
            int highPct = 80;
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 LowCrowdMaxPct, ModerateCrowdMaxPct FROM dbo.Settings ORDER BY Id ASC", con))
            {
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        lowPct = Convert.ToInt32(r["LowCrowdMaxPct"]);
                        highPct = Convert.ToInt32(r["ModerateCrowdMaxPct"]);
                    }
                }
            }

            if (occupancy < 0) occupancy = 0;
            if (maxCapacity <= 0) maxCapacity = 1;
            double pct = (occupancy * 100.0) / maxCapacity;
            if (pct >= highPct) return "High";
            if (pct >= lowPct) return "Moderate";
            return "Low";
        }

        public int GetLiveOccupancyCount(int bizId, string bizName)
        {
            using (SqlConnection con = getcon())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Queue WHERE (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn))) AND Status IN ('Waiting', 'Serving')", con))
            {
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int GetBusinessMaxCapacity(int bizId, string bizName)
        {
            using (SqlConnection con = getcon())
            {
                using (SqlCommand c1 = new SqlCommand(
                    "SELECT TOP 1 MaxCapacity FROM dbo.Crowd WHERE BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) ORDER BY Id DESC", con))
                {
                    c1.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                    c1.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                    object res = c1.ExecuteScalar();
                    int cap;
                    if (res != null && res != DBNull.Value && int.TryParse(res.ToString().Trim(), out cap) && cap > 0)
                        return cap;
                }
                using (SqlCommand c2 = new SqlCommand(
                    "SELECT TOP 1 Capacity FROM dbo.Business WHERE Id=@bid OR LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)", con))
                {
                    c2.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                    c2.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                    object res = c2.ExecuteScalar();
                    int cap;
                    if (res != null && res != DBNull.Value && int.TryParse(res.ToString().Trim(), out cap) && cap > 0)
                        return cap;
                }
            }
            return 50;
        }

        public void SyncCrowdOccupancy(int bizId, string bizName)
        {
            string bn = (bizName ?? string.Empty).Trim();
            if (bizId <= 0 && bn == "") return;

            try
            {
                int liveOcc = GetLiveOccupancyCount(bizId, bn);
                int maxCap = GetBusinessMaxCapacity(bizId, bn);
                string level = ComputeCrowdLevel(liveOcc, maxCap);
                string updatedTime = DateTime.Now.ToString("hh:mm tt");

                using (SqlConnection con = getcon())
                {
                    int existingId = 0;
                    using (SqlCommand find = new SqlCommand(
                        "SELECT TOP 1 Id FROM dbo.Crowd WHERE BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) ORDER BY Id DESC", con))
                    {
                        find.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        find.Parameters.AddWithValue("@bn", bn);
                        object res = find.ExecuteScalar();
                        if (res != null && res != DBNull.Value) existingId = Convert.ToInt32(res);
                    }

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
                // Keep token operations resilient if crowd sync fails
            }
        }

        public void SaveCrowdOwned(int? crowdId, int bizId, string bizName, int occ, int cap)
        {
            string level = ComputeCrowdLevel(occ, cap);
            string updatedTime = DateTime.Now.ToString("hh:mm tt");

            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                if (crowdId.HasValue && crowdId.Value > 0)
                {
                    using (SqlCommand upd = new SqlCommand(
                        "UPDATE dbo.Crowd SET BusinessId=@bid, BusinessName=@bn, CurrentOccupancy=@occ, MaxCapacity=@cap, CrowdLevel=@lvl, UpdatedTime=@tm " +
                        "WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
                    {
                        upd.Parameters.Add("@id", SqlDbType.Int).Value = crowdId.Value;
                        upd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        upd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        upd.Parameters.AddWithValue("@occ", occ.ToString());
                        upd.Parameters.AddWithValue("@cap", cap.ToString());
                        upd.Parameters.AddWithValue("@lvl", level);
                        upd.Parameters.AddWithValue("@tm", updatedTime);
                        upd.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (SqlCommand ins = new SqlCommand(
                        "INSERT INTO dbo.Crowd(BusinessName, CurrentOccupancy, MaxCapacity, CrowdLevel, UpdatedTime, BusinessId) " +
                        "VALUES(@bn, @occ, @cap, @lvl, @tm, @bid)", con))
                    {
                        ins.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                        ins.Parameters.AddWithValue("@occ", occ.ToString());
                        ins.Parameters.AddWithValue("@cap", cap.ToString());
                        ins.Parameters.AddWithValue("@lvl", level);
                        ins.Parameters.AddWithValue("@tm", updatedTime);
                        ins.Parameters.Add("@bid", SqlDbType.Int).Value = bizId > 0 ? (object)bizId : DBNull.Value;
                        ins.ExecuteNonQuery();
                    }
                }
            }
        }

        public bool DeleteCrowdOwned(int crowdId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM dbo.Crowd WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = crowdId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ------------------------------------------------------------------
        // Business Reviews
        // ------------------------------------------------------------------

        public DataSet GetReviewsByBusiness(int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Review WHERE BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)) ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow GetReviewByIdOwned(int reviewId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Review WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = reviewId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
        }

        public bool ReplyToReviewOwned(int reviewId, int bizId, string bizName, string replyText)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Review SET Reply=@rpl WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = reviewId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rpl", (replyText ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteReviewOwned(int reviewId, int bizId, string bizName)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM dbo.Review WHERE Id=@id AND (BusinessId=@bid OR (BusinessId IS NULL AND LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn)))", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = reviewId;
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                cmd.Parameters.AddWithValue("@bn", (bizName ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ------------------------------------------------------------------
        // Business Reports, Analytics & Category Comparison
        // ------------------------------------------------------------------

        // Simple ADO.NET analytics helper: fetch DataTable with parameterized SqlDataAdapter
        private DataTable fillTable(SqlConnection con, string tableName, string sql, Action<SqlCommand> addParams)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (addParams != null) addParams(cmd);
                DataTable dt = new DataTable(tableName);
                da.Fill(dt);
                return dt;
            }
        }

        public DataSet GetAnalyticsBundle(int bizId, string bizName, string categoryName, DateTime? fromDate, DateTime? toDate)
        {
            DataSet ds = new DataSet();
            DateTime start = fromDate.HasValue ? fromDate.Value.Date : DateTime.Today.AddDays(-30);
            DateTime end = toDate.HasValue ? toDate.Value.Date.AddDays(1) : DateTime.Today.AddDays(1);
            string bn = (bizName ?? "").Trim();
            string cat = (categoryName ?? "").Trim();

            using (SqlConnection con = getcon())
            {
                ds.Tables.Add(fillTable(con, "Tokens",
                    "select Id, TokenNumber, CustomerName, ServiceName, Status, isnull(QueueType,'Online') as QueueType, " +
                    "JoinedTime, isnull(CreatedAt, getdate()) as CreatedAt, ServingStartedAt, CompletedAt " +
                    "from dbo.Queue where (BusinessId=@bid or (BusinessId is null and lower(ltrim(rtrim(BusinessName)))=lower(@bn))) " +
                    "and isnull(CreatedAt, getdate()) >= @start and isnull(CreatedAt, getdate()) < @end order by Id desc",
                    c => {
                        c.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        c.Parameters.AddWithValue("@bn", bn);
                        c.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
                        c.Parameters.Add("@end", SqlDbType.DateTime).Value = end;
                    }));

                ds.Tables.Add(fillTable(con, "Counters",
                    "select Id, CounterName, ServiceName, isnull(DurationMinutes, 15) as DurationMinutes, Status from dbo.Counter " +
                    "where BusinessId=@bid or (BusinessId is null and lower(ltrim(rtrim(BusinessName)))=lower(@bn))",
                    c => {
                        c.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        c.Parameters.AddWithValue("@bn", bn);
                    }));

                ds.Tables.Add(fillTable(con, "Reviews",
                    "select Rating from dbo.Review where BusinessId=@bid or (BusinessId is null and lower(ltrim(rtrim(BusinessName)))=lower(@bn))",
                    c => {
                        c.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        c.Parameters.AddWithValue("@bn", bn);
                    }));

                ds.Tables.Add(fillTable(con, "Crowd",
                    "select top 1 CrowdLevel, CurrentOccupancy, MaxCapacity from dbo.Crowd " +
                    "where BusinessId=@bid or (BusinessId is null and lower(ltrim(rtrim(BusinessName)))=lower(@bn)) order by Id desc",
                    c => {
                        c.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        c.Parameters.AddWithValue("@bn", bn);
                    }));

                ds.Tables.Add(fillTable(con, "CategoryCompare",
                    "select b.BusinessName, b.Category, b.Capacity, " +
                    "isnull((select count(*) from dbo.Queue q where (q.BusinessId=b.Id or (q.BusinessId is null and q.BusinessName=b.BusinessName))), 0) as TotalTokens, " +
                    "isnull((select count(*) from dbo.Queue q where (q.BusinessId=b.Id or (q.BusinessId is null and q.BusinessName=b.BusinessName)) and q.Status='Waiting'), 0) as WaitingTokens, " +
                    "(select avg(try_cast(r.Rating as float)) from dbo.Review r where (r.BusinessId=b.Id or (r.BusinessId is null and r.BusinessName=b.BusinessName))) as AvgRating, " +
                    "(select count(*) from dbo.Review r where (r.BusinessId=b.Id or (r.BusinessId is null and r.BusinessName=b.BusinessName))) as ReviewCount " +
                    "from dbo.Business b where b.Status='Active' and (@cat='' or lower(ltrim(rtrim(b.Category)))=lower(@cat)) order by TotalTokens desc",
                    c => c.Parameters.AddWithValue("@cat", cat)));

                ds.Tables.Add(fillTable(con, "DailyStats",
                    "select cast(isnull(CreatedAt, getdate()) as date) as StatDate, count(*) as TotalCount, " +
                    "sum(case when Status='Completed' then 1 else 0 end) as CompletedCount, " +
                    "sum(case when Status='Cancelled' then 1 else 0 end) as CancelledCount, " +
                    "sum(case when Status='Waiting' then 1 else 0 end) as WaitingCount " +
                    "from dbo.Queue where (BusinessId=@bid or (BusinessId is null and lower(ltrim(rtrim(BusinessName)))=lower(@bn))) " +
                    "and isnull(CreatedAt, getdate()) >= @start and isnull(CreatedAt, getdate()) < @end " +
                    "group by cast(isnull(CreatedAt, getdate()) as date) order by StatDate asc",
                    c => {
                        c.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        c.Parameters.AddWithValue("@bn", bn);
                        c.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
                        c.Parameters.Add("@end", SqlDbType.DateTime).Value = end;
                    }));

                ds.Tables.Add(fillTable(con, "HourlyStats",
                    "select datepart(hour, isnull(CreatedAt, getdate())) as HourOfDay, count(*) as TokenCount " +
                    "from dbo.Queue where (BusinessId=@bid or (BusinessId is null and lower(ltrim(rtrim(BusinessName)))=lower(@bn))) " +
                    "and isnull(CreatedAt, getdate()) >= @start and isnull(CreatedAt, getdate()) < @end " +
                    "group by datepart(hour, isnull(CreatedAt, getdate())) order by HourOfDay asc",
                    c => {
                        c.Parameters.Add("@bid", SqlDbType.Int).Value = bizId;
                        c.Parameters.AddWithValue("@bn", bn);
                        c.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
                        c.Parameters.Add("@end", SqlDbType.DateTime).Value = end;
                    }));
            }

            return ds;
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        private string GetTokenPrefix()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 TokenPrefix FROM dbo.Settings ORDER BY Id ASC", con))
            {
                con.Open();
                object res = cmd.ExecuteScalar();
                string pfx = res != null && res != DBNull.Value ? res.ToString().Trim() : "T-";
                return string.IsNullOrEmpty(pfx) ? "T-" : pfx;
            }
        }

        private void NotifyCustomerIfOnline(string customerName, string tokenNo, string bizName, string srvName, string status)
        {
            if (string.IsNullOrWhiteSpace(customerName)) return;
            string tp = (status == "Serving" || status == "Completed") ? "success" : "info";
            InsertNotification(
                "user",
                customerName,
                "Queue Status: " + status,
                "Your Token " + tokenNo + " at " + bizName + " (" + srvName + ") is now " + status + ".",
                tp);
        }

        private void InsertNotification(string role, string rec, string ttl, string msg, string tp)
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
