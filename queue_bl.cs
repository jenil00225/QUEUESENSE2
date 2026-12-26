using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace QueueSense
{
    public class queue_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        // =====================================================================
        // Existing CRUD Signatures (Parameterized + Using Disposal)
        // =====================================================================

        public void insert(string tkn, string cnm, string bnm, string srv, string st, string tm)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Queue(TokenNumber, CustomerName, BusinessName, ServiceName, Status, JoinedTime) " +
                    "VALUES(@TokenNumber, @CustomerName, @BusinessName, @ServiceName, @Status, @JoinedTime)", con))
                {
                    cmd.Parameters.Add("@TokenNumber", SqlDbType.NVarChar, 50).Value = (tkn ?? "").Trim();
                    cmd.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = (cnm ?? "").Trim();
                    cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 100).Value = (srv ?? "").Trim();
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "Waiting").Trim();
                    cmd.Parameters.Add("@JoinedTime", SqlDbType.NVarChar, 50).Value = (tm ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Queue ORDER BY Id DESC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectProductionOnly()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Queue WHERE ISNULL(IsDemo, 0) = 0 ORDER BY Id DESC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyBusiness(string bnm)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Queue WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BusinessName))) " +
                "AND ISNULL(IsDemo, 0) = 0 ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public DataSet selectbyUser(string cnm)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Queue WHERE LTRIM(RTRIM(LOWER(CustomerName))) = LTRIM(RTRIM(LOWER(@CustomerName))) ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = (cnm ?? "").Trim();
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
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Queue WHERE Id = @Id", con))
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

        public void update(int id, string tkn, string cnm, string bnm, string srv, string st, string tm)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Queue SET TokenNumber = @TokenNumber, CustomerName = @CustomerName, " +
                    "BusinessName = @BusinessName, ServiceName = @ServiceName, Status = @Status, JoinedTime = @JoinedTime " +
                    "WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@TokenNumber", SqlDbType.NVarChar, 50).Value = (tkn ?? "").Trim();
                    cmd.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = (cnm ?? "").Trim();
                    cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 100).Value = (srv ?? "").Trim();
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "").Trim();
                    cmd.Parameters.Add("@JoinedTime", SqlDbType.NVarChar, 50).Value = (tm ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void delete(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.Queue WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // =====================================================================
        // Secure Online Token Creation, Atomic Sequencing, Live Position & Cancel
        // =====================================================================

        internal static string GenerateNextTokenNumberAtomic(SqlConnection con, SqlTransaction tx, int businessId, string businessName)
        {
            string prefix = "T-";
            using (var pCmd = new SqlCommand("SELECT TOP 1 TokenPrefix FROM dbo.Settings ORDER BY Id ASC", con, tx))
            {
                object pVal = pCmd.ExecuteScalar();
                if (pVal != null && pVal != DBNull.Value && !string.IsNullOrWhiteSpace(pVal.ToString()))
                {
                    prefix = pVal.ToString().Trim();
                }
            }

            DateTime today = DateTime.Today;
            int lastNo = 0;
            bool rowExists = false;

            using (var sel = new SqlCommand(
                "SELECT LastNumber FROM dbo.QueueTokenSequence WITH (UPDLOCK, HOLDLOCK) " +
                "WHERE BusinessId = @BizId AND QueueDate = @QDate", con, tx))
            {
                sel.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                sel.Parameters.Add("@QDate", SqlDbType.Date).Value = today;
                object val = sel.ExecuteScalar();
                if (val != null && val != DBNull.Value)
                {
                    lastNo = Convert.ToInt32(val);
                    rowExists = true;
                }
            }

            if (!rowExists)
            {
                // Seed above any pre-existing token number to prevent collisions.
                int seedMax = 100;
                using (var mCmd = new SqlCommand(
                    "SELECT TokenNumber FROM dbo.Queue WHERE BusinessId = @BizId OR LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName)))", con, tx))
                {
                    mCmd.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                    mCmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                    using (var rdr = mCmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Match m = Regex.Match(rdr["TokenNumber"].ToString(), @"(\d+)$");
                            int parsed;
                            if (m.Success && int.TryParse(m.Groups[1].Value, out parsed) && parsed > seedMax)
                            {
                                seedMax = parsed;
                            }
                        }
                    }
                }
                lastNo = seedMax + 1;

                using (var ins = new SqlCommand(
                    "INSERT INTO dbo.QueueTokenSequence(BusinessId, QueueDate, LastNumber) VALUES(@BizId, @QDate, @LastNo)", con, tx))
                {
                    ins.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                    ins.Parameters.Add("@QDate", SqlDbType.Date).Value = today;
                    ins.Parameters.Add("@LastNo", SqlDbType.Int).Value = lastNo;
                    ins.ExecuteNonQuery();
                }
            }
            else
            {
                lastNo++;
                using (var upd = new SqlCommand(
                    "UPDATE dbo.QueueTokenSequence SET LastNumber = @LastNo WHERE BusinessId = @BizId AND QueueDate = @QDate", con, tx))
                {
                    upd.Parameters.Add("@LastNo", SqlDbType.Int).Value = lastNo;
                    upd.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                    upd.Parameters.Add("@QDate", SqlDbType.Date).Value = today;
                    upd.ExecuteNonQuery();
                }
            }

            return prefix + lastNo.ToString();
        }

        public bool createOnlineToken(
            int userId, string userEmail, string customerName, bool isDemoUser,
            int businessId, string serviceName,
            out int tokenId, out string tokenNumber, out string emailNote, out string error)
        {
            tokenId = 0;
            tokenNumber = "";
            emailNote = "";
            error = "";

            string cleanService = (serviceName ?? "").Trim();
            string cleanEmail = (userEmail ?? "").Trim().ToLowerInvariant();
            string cleanName = (customerName ?? "").Trim();

            if (userId <= 0 || string.IsNullOrEmpty(cleanEmail))
            {
                error = "Please sign in again before booking a queue token.";
                return false;
            }
            if (isDemoUser)
            {
                error = "Demo/test accounts cannot join real business queues.";
                return false;
            }
            if (businessId <= 0)
            {
                error = "Please select a valid active business.";
                return false;
            }
            if (cleanService == "")
            {
                error = "Please select an available service.";
                return false;
            }

            string bizName = "";
            int position = 1;
            int estWaitMinutes = 0;

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    // 1. Validate business is active and category is active, and queue is not paused
                    bool isPaused = false;
                    string pauseReason = "";
                    using (var bCmd = new SqlCommand(
                        "SELECT b.BusinessName, b.Status, ISNULL(b.IsQueuePaused, 0) AS IsQueuePaused, ISNULL(b.QueuePausedReason, '') AS QueuePausedReason, c.Status AS CatStatus " +
                        "FROM dbo.Business b WITH (UPDLOCK, HOLDLOCK) " +
                        "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                        "WHERE b.Id = @BizId", con, tx))
                    {
                        bCmd.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                        using (var rdr = bCmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                rdr.Close();
                                error = "The selected business does not exist or is no longer active.";
                                tx.Rollback();
                                return false;
                            }
                            string bStatus = rdr["Status"].ToString().Trim();
                            string cStatus = rdr["CatStatus"].ToString().Trim();
                            if (!bStatus.Equals("Active", StringComparison.OrdinalIgnoreCase) ||
                                !cStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
                            {
                                rdr.Close();
                                error = "This business is currently inactive and cannot accept new tokens.";
                                tx.Rollback();
                                return false;
                            }
                            bizName = rdr["BusinessName"].ToString();
                            isPaused = Convert.ToBoolean(rdr["IsQueuePaused"]);
                            pauseReason = rdr["QueuePausedReason"].ToString();
                        }
                    }

                    if (isPaused)
                    {
                        error = "This queue is currently paused" + (pauseReason != "" ? (": " + pauseReason) : ". Please try again once it resumes.");
                        tx.Rollback();
                        return false;
                    }

                    // 2. Validate selected service is active for this business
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
                            error = "The selected service is not currently available at this business.";
                            tx.Rollback();
                            return false;
                        }
                    }

                    // 3. Prevent duplicate active token (Waiting/Serving) for same user at same business & service
                    using (var dup = new SqlCommand(
                        "SELECT TOP 1 TokenNumber FROM dbo.Queue WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE (UserId = @UserId OR LTRIM(RTRIM(LOWER(UserEmail))) = @Email) " +
                        "AND (BusinessId = @BizId OR LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName)))) " +
                        "AND LTRIM(RTRIM(LOWER(ServiceName))) = LTRIM(RTRIM(LOWER(@ServiceName))) " +
                        "AND LTRIM(RTRIM(LOWER(Status))) IN ('waiting', 'serving')", con, tx))
                    {
                        dup.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        dup.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = cleanEmail;
                        dup.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                        dup.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = bizName;
                        dup.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 100).Value = cleanService;
                        object existingToken = dup.ExecuteScalar();
                        if (existingToken != null && existingToken != DBNull.Value)
                        {
                            error = "You already have an active token (" + existingToken.ToString() + ") for " + cleanService + " at " + bizName + ".";
                            tx.Rollback();
                            return false;
                        }
                    }

                    // 4. Generate atomic unique token number
                    tokenNumber = GenerateNextTokenNumberAtomic(con, tx, businessId, bizName);
                    string joinedTime = DateTime.Now.ToString("hh:mm tt");

                    // 5. Insert token
                    using (var ins = new SqlCommand(
                        "INSERT INTO dbo.Queue(TokenNumber, CustomerName, BusinessName, ServiceName, Status, JoinedTime, " +
                        "UserId, UserEmail, BusinessId, TokenSource, IsDemo, CreatedAt, CreatedByRole) " +
                        "OUTPUT INSERTED.Id " +
                        "VALUES(@TokenNumber, @CustomerName, @BusinessName, @ServiceName, 'Waiting', @JoinedTime, " +
                        "@UserId, @UserEmail, @BusinessId, 'Online', @IsDemo, GETDATE(), 'user')", con, tx))
                    {
                        ins.Parameters.Add("@TokenNumber", SqlDbType.NVarChar, 50).Value = tokenNumber;
                        ins.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = cleanName;
                        ins.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = bizName;
                        ins.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 100).Value = cleanService;
                        ins.Parameters.Add("@JoinedTime", SqlDbType.NVarChar, 50).Value = joinedTime;
                        ins.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        ins.Parameters.Add("@UserEmail", SqlDbType.NVarChar, 150).Value = cleanEmail;
                        ins.Parameters.Add("@BusinessId", SqlDbType.Int).Value = businessId;
                        ins.Parameters.Add("@IsDemo", SqlDbType.Bit).Value = isDemoUser;
                        tokenId = Convert.ToInt32(ins.ExecuteScalar());
                    }

                    tx.Commit();
                }

                // Compute live position and estimated wait
                int activeCounters;
                double avgMins;
                GetCounterStats(con, bizName, out activeCounters, out avgMins);
                int peopleAhead = GetPeopleAheadCount(con, businessId, bizName, tokenId, false);
                position = peopleAhead + 1;
                estWaitMinutes = (activeCounters > 0 && avgMins > 0)
                    ? (int)Math.Max(1, Math.Round((position * avgMins) / activeCounters))
                    : -1;

                // Record notifications (respecting AutoNotifications setting)
                bool autoNotif = true;
                try
                {
                    using (var stCmd = new SqlCommand("SELECT TOP 1 AutoNotifications FROM dbo.Settings ORDER BY Id ASC", con))
                    {
                        object stVal = stCmd.ExecuteScalar();
                        if (stVal != null && stVal != DBNull.Value) autoNotif = Convert.ToBoolean(stVal);
                    }
                }
                catch { }

                if (autoNotif)
                {
                    var notif = new notification_bl();
                    string etaText = estWaitMinutes > 0 ? (estWaitMinutes + " mins") : "available soon";
                    notif.insertForUser(cleanEmail, cleanName,
                        "Queue Token Generated",
                        "Token " + tokenNumber + " booked at " + bizName + " (" + cleanService + "). Position: #" + position + ", Est. wait: " + etaText + ".",
                        "success");
                    notif.insert("business", bizName,
                        "New Online Customer in Queue",
                        cleanName + " joined queue with Token " + tokenNumber + " for " + cleanService + ".",
                        "info");

                    if (position <= 2)
                    {
                        notif.insertForUser(cleanEmail, cleanName,
                            "Your Turn Is Approaching",
                            "Token " + tokenNumber + " at " + bizName + " is #" + position + " in line. Please stay ready.",
                            "warning");
                        UpdateLastNotifiedPosition(con, tokenId, position);
                    }

                    string html = security_email_helper.BuildEmailHtml(
                        "Token Confirmed: " + tokenNumber,
                        "Your online queue token has been generated.\n\n" +
                        "Business: " + bizName + "\n" +
                        "Service: " + cleanService + "\n" +
                        "Token Number: " + tokenNumber + "\n" +
                        "Queue Position: #" + position + "\n" +
                        "Estimated Wait: " + etaText + "\n" +
                        "Status: Waiting");
                    security_email_helper.TrySendEmail(cleanEmail, "QueueSense — Token Confirmed (" + tokenNumber + ")", html, "TokenCreated", out emailNote);
                }
            }
            return true;
        }

        public DataTable selectByUserAccount(int userId, string userEmail, bool isDemoUser, string statusFilter = "all")
        {
            DataTable dt = new DataTable();
            if (userId <= 0 && string.IsNullOrWhiteSpace(userEmail)) return dt;

            string sql = @"
                SELECT q.*,
                       ISNULL(q.TokenSource, 'Online') AS SourceLabel,
                       ISNULL(b.IsQueuePaused, 0) AS IsQueuePaused,
                       ISNULL(b.QueuePausedReason, '') AS QueuePausedReason
                FROM dbo.Queue q
                LEFT JOIN dbo.Business b
                    ON (q.BusinessId = b.Id OR LTRIM(RTRIM(LOWER(q.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName))))
                WHERE (q.UserId = @UserId OR (@Email <> '' AND LTRIM(RTRIM(LOWER(q.UserEmail))) = @Email))
                  AND ISNULL(q.IsDemo, 0) = @IsDemo";

            string filter = (statusFilter ?? "all").Trim().ToLowerInvariant();
            if (filter == "active")
                sql += " AND LTRIM(RTRIM(LOWER(q.Status))) IN ('waiting', 'serving')";
            else if (filter == "completed")
                sql += " AND LTRIM(RTRIM(LOWER(q.Status))) = 'completed'";
            else if (filter == "cancelled")
                sql += " AND LTRIM(RTRIM(LOWER(q.Status))) = 'cancelled'";

            sql += " ORDER BY q.Id DESC";

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@IsDemo", SqlDbType.Bit).Value = isDemoUser;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                dt.Columns.Add("NowServingToken", typeof(string));
                dt.Columns.Add("QueuePosition", typeof(int));
                dt.Columns.Add("EstimatedWaitDisplay", typeof(string));
                dt.Columns.Add("CanCancel", typeof(bool));

                foreach (DataRow row in dt.Rows)
                {
                    string st = row["Status"].ToString().Trim();
                    int tokId = Convert.ToInt32(row["Id"]);
                    int bizId = row["BusinessId"] != DBNull.Value ? Convert.ToInt32(row["BusinessId"]) : 0;
                    string bizName = row["BusinessName"].ToString();
                    bool isPaused = row["IsQueuePaused"] != DBNull.Value && Convert.ToBoolean(row["IsQueuePaused"]);

                    if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase) || st.Equals("Serving", StringComparison.OrdinalIgnoreCase))
                    {
                        string nowServing = GetNowServingToken(con, bizId, bizName, isDemoUser);
                        row["NowServingToken"] = nowServing;
                        if (st.Equals("Serving", StringComparison.OrdinalIgnoreCase))
                        {
                            row["QueuePosition"] = 0;
                            row["EstimatedWaitDisplay"] = "Now Serving";
                            row["CanCancel"] = false;
                        }
                        else
                        {
                            int ahead = GetPeopleAheadCount(con, bizId, bizName, tokId, isDemoUser);
                            int pos = ahead + 1;
                            row["QueuePosition"] = pos;
                            if (isPaused)
                            {
                                row["EstimatedWaitDisplay"] = "Paused";
                            }
                            else
                            {
                                int activeCounters;
                                double avgMins;
                                GetCounterStats(con, bizName, out activeCounters, out avgMins);
                                if (activeCounters > 0 && avgMins > 0)
                                {
                                    int mins = (int)Math.Max(1, Math.Round((pos * avgMins) / activeCounters));
                                    row["EstimatedWaitDisplay"] = mins + " min" + (mins == 1 ? "" : "s");
                                }
                                else
                                {
                                    row["EstimatedWaitDisplay"] = "Est. pending";
                                }
                            }
                            row["CanCancel"] = true;
                        }
                    }
                    else
                    {
                        row["NowServingToken"] = "-";
                        row["QueuePosition"] = 0;
                        row["EstimatedWaitDisplay"] = "-";
                        row["CanCancel"] = false;
                    }
                }
            }
            return dt;
        }

        public DataRow getTokenDetailsForUser(int tokenId, int userId, string userEmail, bool isDemoUser)
        {
            if (tokenId <= 0 || (userId <= 0 && string.IsNullOrWhiteSpace(userEmail))) return null;

            DataTable dt = selectByUserAccount(userId, userEmail, isDemoUser, "all");
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt32(row["Id"]) == tokenId)
                    return row;
            }
            return null;
        }

        public bool cancelTokenByUser(int tokenId, int userId, string userEmail, bool isDemoUser, string reason, out string error)
        {
            error = "";
            if (tokenId <= 0 || (userId <= 0 && string.IsNullOrWhiteSpace(userEmail)))
            {
                error = "Unauthorized cancellation request.";
                return false;
            }

            string cleanEmail = (userEmail ?? "").Trim().ToLowerInvariant();
            string cleanReason = string.IsNullOrWhiteSpace(reason) ? "Cancelled by customer" : reason.Trim();
            if (cleanReason.Length > 250) cleanReason = cleanReason.Substring(0, 250);

            string tokenNo = "";
            string bizName = "";
            string serviceName = "";
            string customerName = "";
            int bizId = 0;

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (var sel = new SqlCommand(
                        "SELECT TokenNumber, BusinessName, BusinessId, ServiceName, CustomerName, Status, UserId, UserEmail, ISNULL(IsDemo,0) AS IsDemo " +
                        "FROM dbo.Queue WITH (UPDLOCK, HOLDLOCK) WHERE Id = @Id", con, tx))
                    {
                        sel.Parameters.Add("@Id", SqlDbType.Int).Value = tokenId;
                        using (var rdr = sel.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                rdr.Close();
                                error = "Token not found.";
                                tx.Rollback();
                                return false;
                            }
                            int rowUid = rdr["UserId"] != DBNull.Value ? Convert.ToInt32(rdr["UserId"]) : 0;
                            string rowEmail = rdr["UserEmail"] != DBNull.Value ? rdr["UserEmail"].ToString().Trim().ToLowerInvariant() : "";
                            bool rowDemo = Convert.ToBoolean(rdr["IsDemo"]);

                            bool isOwner = (rowUid > 0 && rowUid == userId) || (rowEmail != "" && rowEmail == cleanEmail);
                            if (!isOwner || rowDemo != isDemoUser)
                            {
                                rdr.Close();
                                error = "You are not authorized to cancel this token.";
                                tx.Rollback();
                                return false;
                            }

                            string status = rdr["Status"].ToString().Trim();
                            if (!status.Equals("Waiting", StringComparison.OrdinalIgnoreCase))
                            {
                                rdr.Close();
                                error = "Only tokens in 'Waiting' status can be cancelled. Current status: " + status + ".";
                                tx.Rollback();
                                return false;
                            }

                            tokenNo = rdr["TokenNumber"].ToString();
                            bizName = rdr["BusinessName"].ToString();
                            bizId = rdr["BusinessId"] != DBNull.Value ? Convert.ToInt32(rdr["BusinessId"]) : 0;
                            serviceName = rdr["ServiceName"].ToString();
                            customerName = rdr["CustomerName"].ToString();
                        }
                    }

                    using (var upd = new SqlCommand(
                        "UPDATE dbo.Queue SET Status = 'Cancelled', CancelledAt = GETDATE(), CancelReason = @Reason " +
                        "WHERE Id = @Id", con, tx))
                    {
                        upd.Parameters.Add("@Reason", SqlDbType.NVarChar, 250).Value = cleanReason;
                        upd.Parameters.Add("@Id", SqlDbType.Int).Value = tokenId;
                        upd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }

                var notif = new notification_bl();
                notif.insertForUser(cleanEmail, customerName,
                    "Token Cancelled",
                    "Your Token " + tokenNo + " at " + bizName + " (" + serviceName + ") was cancelled.",
                    "warning");
                notif.insert("business", bizName,
                    "Token Cancelled by Customer",
                    customerName + " cancelled Token " + tokenNo + " (" + serviceName + ").",
                    "warning");

                if (!isDemoUser && security_email_helper.IsValidEmail(cleanEmail))
                {
                    string mailStatus;
                    string html = security_email_helper.BuildEmailHtml(
                        "Token Cancelled: " + tokenNo,
                        "Your queue token has been cancelled as requested.\n\n" +
                        "Business: " + bizName + "\nService: " + serviceName + "\nReason: " + cleanReason);
                    security_email_helper.TrySendEmail(cleanEmail, "QueueSense — Token Cancelled (" + tokenNo + ")", html, "TokenCancelled", out mailStatus);
                }

                RefreshPositionNotifications(con, bizId, bizName, isDemoUser);
            }
            return true;
        }

        internal static void RefreshPositionNotifications(SqlConnection con, int businessId, string businessName, bool isDemoQueue)
        {
            if (isDemoQueue) return;

            var waiting = new DataTable();
            using (var cmd = new SqlCommand(
                "SELECT Id, TokenNumber, CustomerName, UserEmail, ServiceName, LastNotifiedPosition " +
                "FROM dbo.Queue " +
                "WHERE (BusinessId = @BizId OR LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName)))) " +
                "AND ISNULL(IsDemo, 0) = 0 AND LTRIM(RTRIM(LOWER(Status))) = 'waiting' " +
                "ORDER BY Id ASC", con))
            {
                cmd.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(waiting);
                }
            }

            var notif = new notification_bl();
            for (int i = 0; i < waiting.Rows.Count; i++)
            {
                int pos = i + 1;
                DataRow r = waiting.Rows[i];
                int tokId = Convert.ToInt32(r["Id"]);
                int lastPos = r["LastNotifiedPosition"] != DBNull.Value ? Convert.ToInt32(r["LastNotifiedPosition"]) : 0;
                if (lastPos == pos) continue;

                string tokenNo = r["TokenNumber"].ToString();
                string cName = r["CustomerName"].ToString();
                string uEmail = r["UserEmail"] != DBNull.Value ? r["UserEmail"].ToString() : "";

                if (pos <= 2)
                {
                    string title = "Your Turn Is Approaching";
                    string msg = "Token " + tokenNo + " at " + businessName + " is now #" + pos + " in line. Please proceed near the counter.";
                    notif.insertForUser(uEmail, cName, title, msg, "warning");
                    if (security_email_helper.IsValidEmail(uEmail))
                    {
                        string ms;
                        security_email_helper.TrySendEmail(uEmail, "QueueSense — Turn Approaching (" + tokenNo + ")",
                            security_email_helper.BuildEmailHtml(title, msg), "TurnApproaching", out ms);
                    }
                }
                else if (lastPos > 0 && pos < lastPos)
                {
                    notif.insertForUser(uEmail, cName, "Queue Position Updated",
                        "Token " + tokenNo + " at " + businessName + " moved up to position #" + pos + ".", "info");
                }

                UpdateLastNotifiedPosition(con, tokId, pos);
            }
        }

        private static void UpdateLastNotifiedPosition(SqlConnection con, int tokenId, int pos)
        {
            using (var cmd = new SqlCommand("UPDATE dbo.Queue SET LastNotifiedPosition = @Pos WHERE Id = @Id", con))
            {
                cmd.Parameters.Add("@Pos", SqlDbType.Int).Value = pos;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = tokenId;
                cmd.ExecuteNonQuery();
            }
        }

        private static string GetNowServingToken(SqlConnection con, int businessId, string businessName, bool isDemo)
        {
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 TokenNumber FROM dbo.Queue " +
                "WHERE (BusinessId = @BizId OR LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName)))) " +
                "AND ISNULL(IsDemo, 0) = @IsDemo AND LTRIM(RTRIM(LOWER(Status))) = 'serving' " +
                "ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                cmd.Parameters.Add("@IsDemo", SqlDbType.Bit).Value = isDemo;
                object val = cmd.ExecuteScalar();
                return val != null && val != DBNull.Value ? val.ToString() : "None";
            }
        }

        private static int GetPeopleAheadCount(SqlConnection con, int businessId, string businessName, int tokenId, bool isDemo)
        {
            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Queue " +
                "WHERE (BusinessId = @BizId OR LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName)))) " +
                "AND ISNULL(IsDemo, 0) = @IsDemo AND LTRIM(RTRIM(LOWER(Status))) = 'waiting' AND Id < @TokenId", con))
            {
                cmd.Parameters.Add("@BizId", SqlDbType.Int).Value = businessId;
                cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                cmd.Parameters.Add("@IsDemo", SqlDbType.Bit).Value = isDemo;
                cmd.Parameters.Add("@TokenId", SqlDbType.Int).Value = tokenId;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static void GetCounterStats(SqlConnection con, string businessName, out int activeCounters, out double avgMinutes)
        {
            activeCounters = 0;
            avgMinutes = 0;
            double sum = 0;
            int count = 0;
            using (var cmd = new SqlCommand(
                "SELECT AvgTime FROM dbo.Counter " +
                "WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName))) AND ISNULL(Status, 'Active') = 'Active'", con))
            {
                cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        activeCounters++;
                        Match m = Regex.Match(rdr["AvgTime"] != DBNull.Value ? rdr["AvgTime"].ToString() : "", @"\d+(\.\d+)?");
                        double val;
                        if (m.Success && double.TryParse(m.Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out val) && val > 0)
                        {
                            sum += val;
                            count++;
                        }
                    }
                }
            }
            if (count > 0) avgMinutes = sum / count;
        }
    }
}
