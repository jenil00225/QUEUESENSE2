using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace QueueSense
{
    /// <summary>
    /// THE SINGLE SHARED BUSINESS LOGIC FILE FOR THE ENTIRE BUSINESS MODULE.
    /// All Business pages and Business-domain operations (auth, profile, services,
    /// walk-in token creation, queue pause/resume, live operational state, status
    /// updates & notifications) MUST live in this file.
    /// </summary>
    public class business_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        // =====================================================================
        // Existing CRUD Signatures (Parameterized + Using Disposal + PBKDF2)
        // =====================================================================

        public void insert(int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string pass, string st, string img)
        {
            string storedPass = security_email_helper.IsHashedPassword(pass)
                ? pass
                : security_email_helper.HashPassword(pass);

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Business(CatId, FullName, Phone, Email, BusinessName, Category, Address, Capacity, OpenTime, CloseTime, Password, Status, Image) " +
                    "VALUES(@CatId, @FullName, @Phone, @Email, @BusinessName, @Category, @Address, @Capacity, @OpenTime, @CloseTime, @Password, @Status, @Image)", con))
                {
                    cmd.Parameters.Add("@CatId", SqlDbType.Int).Value = cid;
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = (fnm ?? "").Trim();
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 50).Value = (phn ?? "").Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (eml ?? "").Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = (cat ?? "").Trim();
                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 250).Value = (addr ?? "").Trim();
                    cmd.Parameters.Add("@Capacity", SqlDbType.NVarChar, 50).Value = (cap ?? "").Trim();
                    cmd.Parameters.Add("@OpenTime", SqlDbType.NVarChar, 50).Value = (optm ?? "").Trim();
                    cmd.Parameters.Add("@CloseTime", SqlDbType.NVarChar, 50).Value = (cltm ?? "").Trim();
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = storedPass;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "Pending").Trim();
                    cmd.Parameters.Add("@Image", SqlDbType.NVarChar, -1).Value = (img ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Business ORDER BY Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectActiveExplore()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon " +
                "FROM dbo.Business b " +
                "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status = 'Active' AND c.Status = 'Active' " +
                "ORDER BY b.BusinessName ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyCategoryId(int cid)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon " +
                "FROM dbo.Business b " +
                "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status = 'Active' AND c.Status = 'Active' AND c.Id = @CatId " +
                "ORDER BY b.BusinessName ASC", con))
            {
                cmd.Parameters.Add("@CatId", SqlDbType.Int).Value = cid;
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public DataSet selectbyCategory(string cat)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon " +
                "FROM dbo.Business b " +
                "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Status = 'Active' AND c.Status = 'Active' AND LTRIM(RTRIM(LOWER(c.CategoryName))) = LTRIM(RTRIM(LOWER(@Cat))) " +
                "ORDER BY b.BusinessName ASC", con))
            {
                cmd.Parameters.Add("@Cat", SqlDbType.NVarChar, 100).Value = (cat ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public DataSet selectbyId(int id)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Business WHERE Id = @Id", con))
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

        public DataSet selectActiveById(int id)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT b.*, ISNULL(c.Icon, '') AS CatIcon " +
                "FROM dbo.Business b " +
                "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE b.Id = @Id AND b.Status = 'Active' AND c.Status = 'Active'", con))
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
                "SELECT * FROM dbo.Business WHERE LTRIM(RTRIM(LOWER(Email))) = LTRIM(RTRIM(LOWER(@Email)))", con))
            {
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (eml ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public void update(int id, int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string pass, string st, string img)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                string finalPass = (pass ?? "").Trim();
                if (finalPass == "")
                {
                    using (var getCmd = new SqlCommand("SELECT Password FROM dbo.Business WHERE Id = @Id", con))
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
                    "UPDATE dbo.Business SET CatId = @CatId, FullName = @FullName, Phone = @Phone, Email = @Email, " +
                    "BusinessName = @BusinessName, Category = @Category, Address = @Address, Capacity = @Capacity, " +
                    "OpenTime = @OpenTime, CloseTime = @CloseTime, Password = @Password, Status = @Status, Image = @Image " +
                    "WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@CatId", SqlDbType.Int).Value = cid;
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = (fnm ?? "").Trim();
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 50).Value = (phn ?? "").Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (eml ?? "").Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = (cat ?? "").Trim();
                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 250).Value = (addr ?? "").Trim();
                    cmd.Parameters.Add("@Capacity", SqlDbType.NVarChar, 50).Value = (cap ?? "").Trim();
                    cmd.Parameters.Add("@OpenTime", SqlDbType.NVarChar, 50).Value = (optm ?? "").Trim();
                    cmd.Parameters.Add("@CloseTime", SqlDbType.NVarChar, 50).Value = (cltm ?? "").Trim();
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = finalPass;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "Pending").Trim();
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
                using (var cmd = new SqlCommand("DELETE FROM dbo.Business WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // =====================================================================
        // Business Authentication & Account Helpers
        // =====================================================================

        public bool emailExists(string email, int excludeBizId = 0)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Business WHERE LTRIM(RTRIM(LOWER(Email))) = LTRIM(RTRIM(LOWER(@Email))) AND Id <> @ExcludeId", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (email ?? "").Trim();
                    cmd.Parameters.Add("@ExcludeId", SqlDbType.Int).Value = excludeBizId;
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public void updatePasswordHash(int businessId, string passwordHash)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("UPDATE dbo.Business SET Password = @Password WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = passwordHash;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = businessId;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool authenticateBusiness(string email, string plainPassword, out DataRow bizRow, out string statusError)
        {
            bizRow = null;
            statusError = "";

            DataSet ds = selectbyEmail(email);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return false;

            DataRow row = ds.Tables[0].Rows[0];
            string storedPass = row["Password"] != DBNull.Value ? row["Password"].ToString() : "";

            bool needsRehash;
            if (!security_email_helper.VerifyPassword(plainPassword, storedPass, out needsRehash))
                return false;

            string status = row["Status"] != DBNull.Value ? row["Status"].ToString().Trim() : "Pending";
            if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                statusError = "Your Business account status is '" + status + "'. Please wait for Admin activation.";
                return false;
            }

            if (needsRehash)
            {
                updatePasswordHash(Convert.ToInt32(row["Id"]), security_email_helper.HashPassword(plainPassword));
            }

            bizRow = row;
            return true;
        }

        // =====================================================================
        // Active Business & Service Discovery (for Explore / Compare / Details)
        // =====================================================================

        public DataTable selectActiveExploreFiltered(int categoryId, string categoryName, string searchQuery, string serviceFilter, string sortBy)
        {
            string sql = @"
                SELECT b.Id, b.CatId, b.BusinessName, b.Category, b.Address, b.Phone,
                       b.Capacity, b.OpenTime, b.CloseTime, b.Status, b.Image,
                       ISNULL(b.IsQueuePaused, 0) AS IsQueuePaused,
                       ISNULL(b.QueuePausedReason, '') AS QueuePausedReason,
                       ISNULL(c.Icon, '') AS CatIcon
                FROM dbo.Business b
                INNER JOIN dbo.Category c
                    ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName))))
                WHERE b.Status = 'Active' AND c.Status = 'Active'";

            if (categoryId > 0)
            {
                sql += " AND c.Id = @CatId";
            }
            else if (!string.IsNullOrWhiteSpace(categoryName))
            {
                sql += " AND LTRIM(RTRIM(LOWER(c.CategoryName))) = LTRIM(RTRIM(LOWER(@CatName)))";
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                sql += " AND (LOWER(b.BusinessName) LIKE @Search OR LOWER(b.Category) LIKE @Search OR LOWER(ISNULL(b.Address,'')) LIKE @Search " +
                       " OR EXISTS (SELECT 1 FROM dbo.Counter ct WHERE LTRIM(RTRIM(LOWER(ct.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName))) AND ISNULL(ct.Status,'Active')='Active' AND LOWER(ct.ServiceName) LIKE @Search))";
            }

            if (!string.IsNullOrWhiteSpace(serviceFilter))
            {
                sql += " AND EXISTS (SELECT 1 FROM dbo.Counter ct WHERE LTRIM(RTRIM(LOWER(ct.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName))) AND ISNULL(ct.Status,'Active')='Active' AND LTRIM(RTRIM(LOWER(ct.ServiceName))) = LTRIM(RTRIM(LOWER(@ServiceFilter))))";
            }

            sql += " ORDER BY b.BusinessName ASC";

            DataTable raw = new DataTable();
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(sql, con))
                {
                    if (categoryId > 0) cmd.Parameters.Add("@CatId", SqlDbType.Int).Value = categoryId;
                    else if (!string.IsNullOrWhiteSpace(categoryName)) cmd.Parameters.Add("@CatName", SqlDbType.NVarChar, 100).Value = categoryName.Trim();
                    if (!string.IsNullOrWhiteSpace(searchQuery)) cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = "%" + searchQuery.Trim().ToLowerInvariant() + "%";
                    if (!string.IsNullOrWhiteSpace(serviceFilter)) cmd.Parameters.Add("@ServiceFilter", SqlDbType.NVarChar, 150).Value = serviceFilter.Trim();

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(raw);
                    }
                }

                raw.Columns.Add("WaitingCount", typeof(int));
                raw.Columns.Add("NowServingToken", typeof(string));
                raw.Columns.Add("ActiveCounters", typeof(int));
                raw.Columns.Add("EstimatedWaitMinutes", typeof(int));
                raw.Columns.Add("EstimatedWaitDisplay", typeof(string));
                raw.Columns.Add("ServicesSummary", typeof(string));
                raw.Columns.Add("QueueStateLabel", typeof(string));

                foreach (DataRow row in raw.Rows)
                {
                    int bizId = Convert.ToInt32(row["Id"]);
                    string bizName = row["BusinessName"].ToString();
                    bool isPaused = Convert.ToBoolean(row["IsQueuePaused"]);

                    DataRow state = getQueueOperationalStateRow(con, bizId, bizName, isPaused, row["QueuePausedReason"].ToString());
                    row["WaitingCount"] = Convert.ToInt32(state["WaitingCount"]);
                    row["NowServingToken"] = state["NowServingToken"].ToString();
                    row["ActiveCounters"] = Convert.ToInt32(state["ActiveCounters"]);
                    row["EstimatedWaitMinutes"] = Convert.ToInt32(state["EstimatedWaitMinutes"]);
                    row["EstimatedWaitDisplay"] = state["EstimatedWaitDisplay"].ToString();
                    row["ServicesSummary"] = state["ServicesSummary"].ToString();
                    row["QueueStateLabel"] = isPaused ? "Paused" : (Convert.ToInt32(state["ActiveCounters"]) > 0 ? "Open" : "No Active Counter");
                }
            }

            if (string.Equals(sortBy, "wait", StringComparison.OrdinalIgnoreCase))
            {
                DataView dv = raw.DefaultView;
                dv.Sort = "IsQueuePaused ASC, EstimatedWaitMinutes ASC, WaitingCount ASC, BusinessName ASC";
                return dv.ToTable();
            }
            if (string.Equals(sortBy, "name", StringComparison.OrdinalIgnoreCase))
            {
                DataView dv = raw.DefaultView;
                dv.Sort = "BusinessName ASC";
                return dv.ToTable();
            }
            return raw;
        }

        public DataTable selectActiveServicesByCategory(int categoryId, string categoryName)
        {
            string sql = @"
                SELECT DISTINCT LTRIM(RTRIM(ct.ServiceName)) AS ServiceName
                FROM dbo.Counter ct
                INNER JOIN dbo.Business b
                    ON LTRIM(RTRIM(LOWER(ct.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName)))
                INNER JOIN dbo.Category c
                    ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName))))
                WHERE b.Status = 'Active' AND c.Status = 'Active'
                  AND ISNULL(ct.Status, 'Active') = 'Active'
                  AND LTRIM(RTRIM(ISNULL(ct.ServiceName, ''))) <> ''";

            if (categoryId > 0) sql += " AND c.Id = @CatId";
            else if (!string.IsNullOrWhiteSpace(categoryName)) sql += " AND LTRIM(RTRIM(LOWER(c.CategoryName))) = LTRIM(RTRIM(LOWER(@CatName)))";
            sql += " ORDER BY ServiceName ASC";

            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (categoryId > 0) cmd.Parameters.Add("@CatId", SqlDbType.Int).Value = categoryId;
                else if (!string.IsNullOrWhiteSpace(categoryName)) cmd.Parameters.Add("@CatName", SqlDbType.NVarChar, 100).Value = categoryName.Trim();

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable getBusinessActiveServices(int businessId, string businessName)
        {
            string resolvedName = (businessName ?? "").Trim();
            using (var con = new SqlConnection(s))
            {
                con.Open();
                if (resolvedName == "" && businessId > 0)
                {
                    using (var bCmd = new SqlCommand("SELECT BusinessName FROM dbo.Business WHERE Id = @Id", con))
                    {
                        bCmd.Parameters.Add("@Id", SqlDbType.Int).Value = businessId;
                        object val = bCmd.ExecuteScalar();
                        if (val != null && val != DBNull.Value) resolvedName = val.ToString();
                    }
                }

                using (var cmd = new SqlCommand(
                    "SELECT Id, CounterName, LTRIM(RTRIM(ServiceName)) AS ServiceName, StaffName, AvgTime, Status " +
                    "FROM dbo.Counter " +
                    "WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName))) " +
                    "  AND ISNULL(Status, 'Active') = 'Active' " +
                    "  AND LTRIM(RTRIM(ISNULL(ServiceName, ''))) <> '' " +
                    "ORDER BY ServiceName ASC, CounterName ASC", con))
                {
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = resolvedName;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public bool isServiceAvailableForBusiness(int businessId, string businessName, string serviceName)
        {
            if (string.IsNullOrWhiteSpace(serviceName)) return false;
            DataTable services = getBusinessActiveServices(businessId, businessName);
            foreach (DataRow row in services.Rows)
            {
                if (string.Equals(row["ServiceName"].ToString().Trim(), serviceName.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // =====================================================================
        // Business Queue Operations (Pause/Resume, Walk-In, Operational State,
        // Status Updates & Turn Notifications) — ready for Business UI teammate
        // =====================================================================

        public bool setQueuePaused(int businessId, bool isPaused, string reason, out string error)
        {
            error = "";
            if (businessId <= 0)
            {
                error = "Invalid business ID.";
                return false;
            }

            string cleanReason = isPaused ? (reason ?? "Queue temporarily paused by staff.").Trim() : "";
            if (cleanReason.Length > 250) cleanReason = cleanReason.Substring(0, 250);

            using (var con = new SqlConnection(s))
            {
                con.Open();
                string bizName = "";
                using (var get = new SqlCommand("SELECT BusinessName FROM dbo.Business WHERE Id = @Id AND Status = 'Active'", con))
                {
                    get.Parameters.Add("@Id", SqlDbType.Int).Value = businessId;
                    object val = get.ExecuteScalar();
                    if (val == null || val == DBNull.Value)
                    {
                        error = "Active business not found.";
                        return false;
                    }
                    bizName = val.ToString();
                }

                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Business SET IsQueuePaused = @Paused, QueuePausedReason = @Reason, " +
                    "QueuePausedAt = CASE WHEN @Paused = 1 THEN GETDATE() ELSE NULL END, " +
                    "QueueUpdatedAt = GETDATE() WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Paused", SqlDbType.Bit).Value = isPaused;
                    cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 250).Value = string.IsNullOrEmpty(cleanReason) ? (object)DBNull.Value : cleanReason;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = businessId;
                    cmd.ExecuteNonQuery();
                }

                // Notify waiting customers of pause/resume state
                string title = isPaused ? "Queue Paused" : "Queue Resumed";
                string msg = isPaused
                    ? "The queue at " + bizName + " is temporarily paused. " + cleanReason
                    : "The queue at " + bizName + " has resumed normal service.";
                string nType = isPaused ? "warning" : "info";

                using (var sel = new SqlCommand(
                    "SELECT CustomerName, UserEmail FROM dbo.Queue " +
                    "WHERE (BusinessId = @BizId OR LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName)))) " +
                    "AND LTRIM(RTRIM(LOWER(Status))) = 'waiting' AND ISNULL(IsDemo, 0) = 0", con))
                {
                    sel.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                    sel.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = bizName;
                    using (var da = new SqlDataAdapter(sel))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        var notif = new notification_bl();
                        foreach (DataRow r in dt.Rows)
                        {
                            string uEmail = r["UserEmail"] != DBNull.Value ? r["UserEmail"].ToString() : "";
                            string cName = r["CustomerName"] != DBNull.Value ? r["CustomerName"].ToString() : "";
                            notif.insertForUser(uEmail, cName, title, msg, nType);
                        }
                    }
                }
            }
            return true;
        }

        public DataRow getQueueOperationalState(int businessId)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT Id, BusinessName, Status, ISNULL(IsQueuePaused, 0) AS IsQueuePaused, " +
                    "ISNULL(QueuePausedReason, '') AS QueuePausedReason FROM dbo.Business WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = businessId;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count == 0) return null;
                        DataRow b = dt.Rows[0];
                        return getQueueOperationalStateRow(con, businessId, b["BusinessName"].ToString(),
                            Convert.ToBoolean(b["IsQueuePaused"]), b["QueuePausedReason"].ToString());
                    }
                }
            }
        }

        private DataRow getQueueOperationalStateRow(SqlConnection con, int businessId, string businessName, bool isPaused, string pauseReason)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("BusinessId", typeof(int));
            dt.Columns.Add("BusinessName", typeof(string));
            dt.Columns.Add("IsQueuePaused", typeof(bool));
            dt.Columns.Add("QueuePausedReason", typeof(string));
            dt.Columns.Add("NowServingToken", typeof(string));
            dt.Columns.Add("NowServingService", typeof(string));
            dt.Columns.Add("WaitingCount", typeof(int));
            dt.Columns.Add("ActiveCounters", typeof(int));
            dt.Columns.Add("AvgServiceMinutes", typeof(double));
            dt.Columns.Add("EstimatedWaitMinutes", typeof(int));
            dt.Columns.Add("EstimatedWaitDisplay", typeof(string));
            dt.Columns.Add("ServicesSummary", typeof(string));

            int waiting = 0;
            string nowServing = "None";
            string nowServingSrv = "";

            using (var cmd = new SqlCommand(
                "SELECT TokenNumber, ServiceName, Status FROM dbo.Queue " +
                "WHERE (BusinessId = @BizId OR LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName)))) " +
                "AND ISNULL(IsDemo, 0) = 0 " +
                "AND LTRIM(RTRIM(LOWER(Status))) IN ('serving', 'waiting') " +
                "ORDER BY CASE WHEN LTRIM(RTRIM(LOWER(Status))) = 'serving' THEN 0 ELSE 1 END, Id ASC", con))
            {
                cmd.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string st = rdr["Status"].ToString().Trim();
                        if (st.Equals("Serving", StringComparison.OrdinalIgnoreCase) && nowServing == "None")
                        {
                            nowServing = rdr["TokenNumber"].ToString();
                            nowServingSrv = rdr["ServiceName"].ToString();
                        }
                        else if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase))
                        {
                            waiting++;
                        }
                    }
                }
            }

            int activeCounters = 0;
            double sumMinutes = 0;
            int validMinutes = 0;
            var svcNames = new System.Collections.Generic.List<string>();

            using (var cmd = new SqlCommand(
                "SELECT ServiceName, AvgTime FROM dbo.Counter " +
                "WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName))) " +
                "AND ISNULL(Status, 'Active') = 'Active'", con))
            {
                cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        activeCounters++;
                        string svc = (rdr["ServiceName"] != DBNull.Value ? rdr["ServiceName"].ToString() : "").Trim();
                        if (svc != "" && !svcNames.Exists(x => x.Equals(svc, StringComparison.OrdinalIgnoreCase)))
                        {
                            svcNames.Add(svc);
                        }
                        double mins = ParseMinutes(rdr["AvgTime"] != DBNull.Value ? rdr["AvgTime"].ToString() : "");
                        if (mins > 0)
                        {
                            sumMinutes += mins;
                            validMinutes++;
                        }
                    }
                }
            }

            double avgMins = validMinutes > 0 ? (sumMinutes / validMinutes) : 0;
            int estWait = 0;
            string estDisplay;
            if (isPaused)
            {
                estWait = -1;
                estDisplay = "Queue Paused";
            }
            else if (waiting == 0)
            {
                estWait = 0;
                estDisplay = "No wait";
            }
            else if (activeCounters > 0 && avgMins > 0)
            {
                estWait = (int)Math.Max(1, Math.Round((waiting * avgMins) / activeCounters));
                estDisplay = estWait + " min" + (estWait == 1 ? "" : "s");
            }
            else
            {
                estWait = 9999;
                estDisplay = "Est. unavailable";
            }

            dt.Rows.Add(
                businessId,
                businessName ?? "",
                isPaused,
                pauseReason ?? "",
                nowServing,
                nowServingSrv,
                waiting,
                activeCounters,
                avgMins,
                estWait,
                estDisplay,
                svcNames.Count > 0 ? string.Join(", ", svcNames.ToArray()) : "No active services"
            );
            return dt.Rows[0];
        }

        /// <summary>
        /// Walk-in token generation method for Business staff UI (leaves Business UI untouched).
        /// Uses the same atomic sequence table as online customer bookings.
        /// </summary>
        public bool createWalkInToken(int businessId, string customerName, string serviceName, string staffUser,
            out int tokenId, out string tokenNumber, out string error)
        {
            tokenId = 0;
            tokenNumber = "";
            error = "";

            string cleanCustomer = (customerName ?? "").Trim();
            string cleanService = (serviceName ?? "").Trim();
            if (cleanCustomer.Length < 2 || cleanCustomer.Length > 100)
            {
                error = "Walk-in customer name must be between 2 and 100 characters.";
                return false;
            }
            if (cleanService == "")
            {
                error = "Please select a valid service.";
                return false;
            }

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    string bizName = "";
                    bool isPaused = false;
                    using (var bCmd = new SqlCommand(
                        "SELECT BusinessName, Status, ISNULL(IsQueuePaused, 0) AS IsQueuePaused " +
                        "FROM dbo.Business WITH (UPDLOCK, HOLDLOCK) WHERE Id = @Id", con, tx))
                    {
                        bCmd.Parameters.Add("@Id", SqlDbType.Int).Value = businessId;
                        using (var rdr = bCmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                rdr.Close();
                                error = "Business not found.";
                                tx.Rollback();
                                return false;
                            }
                            if (!rdr["Status"].ToString().Trim().Equals("Active", StringComparison.OrdinalIgnoreCase))
                            {
                                rdr.Close();
                                error = "Cannot issue walk-in tokens while business status is inactive.";
                                tx.Rollback();
                                return false;
                            }
                            bizName = rdr["BusinessName"].ToString();
                            isPaused = Convert.ToBoolean(rdr["IsQueuePaused"]);
                        }
                    }

                    if (isPaused)
                    {
                        error = "Queue is currently paused. Resume the queue before issuing new walk-in tokens.";
                        tx.Rollback();
                        return false;
                    }

                    using (var sCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Counter " +
                        "WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName))) " +
                        "AND ISNULL(Status, 'Active') = 'Active' " +
                        "AND LTRIM(RTRIM(LOWER(ServiceName))) = LTRIM(RTRIM(LOWER(@ServiceName)))", con, tx))
                    {
                        sCmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = bizName;
                        sCmd.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 100).Value = cleanService;
                        if (Convert.ToInt32(sCmd.ExecuteScalar()) == 0)
                        {
                            error = "Selected service is not currently active for this business.";
                            tx.Rollback();
                            return false;
                        }
                    }

                    tokenNumber = queue_bl.GenerateNextTokenNumberAtomic(con, tx, businessId, bizName);
                    string joinedTime = DateTime.Now.ToString("hh:mm tt");

                    using (var ins = new SqlCommand(
                        "INSERT INTO dbo.Queue(TokenNumber, CustomerName, BusinessName, ServiceName, Status, JoinedTime, " +
                        "UserId, UserEmail, BusinessId, TokenSource, IsDemo, CreatedAt, CreatedByRole) " +
                        "OUTPUT INSERTED.Id " +
                        "VALUES(@TokenNumber, @CustomerName, @BusinessName, @ServiceName, 'Waiting', @JoinedTime, " +
                        "NULL, NULL, @BusinessId, 'WalkIn', 0, GETDATE(), 'business')", con, tx))
                    {
                        ins.Parameters.Add("@TokenNumber", SqlDbType.NVarChar, 50).Value = tokenNumber;
                        ins.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = cleanCustomer;
                        ins.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = bizName;
                        ins.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 100).Value = cleanService;
                        ins.Parameters.Add("@JoinedTime", SqlDbType.NVarChar, 50).Value = joinedTime;
                        ins.Parameters.Add("@BusinessId", SqlDbType.Int).Value = businessId;
                        tokenId = Convert.ToInt32(ins.ExecuteScalar());
                    }

                    tx.Commit();

                    var notif = new notification_bl();
                    notif.insert("business", bizName, "Walk-In Token Issued", "Token " + tokenNumber + " issued to walk-in customer " + cleanCustomer + " for " + cleanService + ".", "info");
                    return true;
                }
            }
        }

        /// <summary>
        /// Business-side status update (Serving / Completed / Cancelled / Waiting) with
        /// ownership verification, completion/cancel timestamps, turn-approaching alerts,
        /// and best-effort email notifications.
        /// </summary>
        public bool updateTokenStatusAndNotify(int tokenId, int businessId, string newStatus, string staffNote, out string error)
        {
            error = "";
            string cleanStatus = (newStatus ?? "").Trim();
            if (!cleanStatus.Equals("Waiting", StringComparison.OrdinalIgnoreCase) &&
                !cleanStatus.Equals("Serving", StringComparison.OrdinalIgnoreCase) &&
                !cleanStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) &&
                !cleanStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                error = "Invalid token status.";
                return false;
            }

            string tokenNo = "";
            string bizName = "";
            string customerName = "";
            string userEmail = "";
            string serviceName = "";
            bool isDemo = false;

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var sel = new SqlCommand(
                    "SELECT TokenNumber, BusinessName, CustomerName, UserEmail, ServiceName, ISNULL(IsDemo, 0) AS IsDemo, BusinessId " +
                    "FROM dbo.Queue WHERE Id = @Id", con))
                {
                    sel.Parameters.Add("@Id", SqlDbType.Int).Value = tokenId;
                    using (var rdr = sel.ExecuteReader())
                    {
                        if (!rdr.Read())
                        {
                            error = "Token not found.";
                            return false;
                        }
                        int rowBizId = rdr["BusinessId"] != DBNull.Value ? Convert.ToInt32(rdr["BusinessId"]) : 0;
                        if (rowBizId != 0 && rowBizId != businessId)
                        {
                            error = "Unauthorized: token belongs to another business.";
                            return false;
                        }
                        tokenNo = rdr["TokenNumber"].ToString();
                        bizName = rdr["BusinessName"].ToString();
                        customerName = rdr["CustomerName"].ToString();
                        userEmail = rdr["UserEmail"] != DBNull.Value ? rdr["UserEmail"].ToString() : "";
                        serviceName = rdr["ServiceName"].ToString();
                        isDemo = Convert.ToBoolean(rdr["IsDemo"]);
                    }
                }

                // Double-check BusinessId ownership when legacy row had NULL BusinessId
                using (var bCheck = new SqlCommand("SELECT BusinessName FROM dbo.Business WHERE Id = @Id", con))
                {
                    bCheck.Parameters.Add("@Id", SqlDbType.Int).Value = businessId;
                    object val = bCheck.ExecuteScalar();
                    if (val == null || !string.Equals(val.ToString().Trim(), bizName.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        error = "Unauthorized: token belongs to another business.";
                        return false;
                    }
                }

                using (var upd = new SqlCommand(
                    "UPDATE dbo.Queue SET Status = @Status, BusinessId = @BizId, " +
                    "CompletedAt = CASE WHEN @Status = 'Completed' THEN GETDATE() ELSE CompletedAt END, " +
                    "CancelledAt = CASE WHEN @Status = 'Cancelled' THEN GETDATE() ELSE CancelledAt END, " +
                    "CancelReason = CASE WHEN @Status = 'Cancelled' THEN @Note ELSE CancelReason END " +
                    "WHERE Id = @Id", con))
                {
                    upd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = cleanStatus;
                    upd.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                    upd.Parameters.Add("@Note", SqlDbType.NVarChar, 250).Value = string.IsNullOrWhiteSpace(staffNote) ? (object)DBNull.Value : staffNote.Trim();
                    upd.Parameters.Add("@Id", SqlDbType.Int).Value = tokenId;
                    upd.ExecuteNonQuery();
                }

                string title = "Queue Status: " + cleanStatus;
                string msg = "Your Token " + tokenNo + " at " + bizName + " (" + serviceName + ") is now " + cleanStatus + ".";
                if (!string.IsNullOrWhiteSpace(staffNote)) msg += " Note: " + staffNote.Trim();
                string nType = cleanStatus == "Completed" || cleanStatus == "Serving" ? "success" : (cleanStatus == "Cancelled" ? "warning" : "info");

                var notif = new notification_bl();
                notif.insertForUser(userEmail, customerName, title, msg, nType);

                if (!string.IsNullOrWhiteSpace(userEmail) && !isDemo)
                {
                    string mailStatus;
                    string eventType = cleanStatus == "Completed" ? "TokenCompleted"
                        : (cleanStatus == "Cancelled" ? "TokenCancelled" : "QueueUpdate");
                    string html = security_email_helper.BuildEmailHtml(title, msg);
                    security_email_helper.TrySendEmail(userEmail, "QueueSense — " + title + " (" + tokenNo + ")", html, eventType, out mailStatus);
                }

                queue_bl.RefreshPositionNotifications(con, businessId, bizName, isDemo);
            }
            return true;
        }

        private static double ParseMinutes(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0;
            Match m = Regex.Match(raw, @"\d+(\.\d+)?");
            double val;
            if (m.Success && double.TryParse(m.Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out val))
                return val;
            return 0;
        }
    }
}
