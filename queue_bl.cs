using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class queue_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string tkn, string cnm, string bnm, string srv, string st, string tm, int? bizId = null, int? userId = null, string queueType = "Online")
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Queue(TokenNumber, CustomerName, BusinessName, ServiceName, Status, JoinedTime, BusinessId, UserId, QueueType, CreatedAt) " +
                "VALUES(@tkn, @cnm, @bnm, @srv, @st, @tm, @bid, @uid, @qt, GETDATE())", con))
            {
                cmd.Parameters.AddWithValue("@tkn", (tkn ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cnm", (cnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@bnm", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@srv", (srv ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Waiting" : st.Trim());
                cmd.Parameters.AddWithValue("@tm", (tm ?? string.Empty).Trim());
                cmd.Parameters.Add("@bid", SqlDbType.Int).Value = bizId.HasValue && bizId.Value > 0 ? (object)bizId.Value : DBNull.Value;
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId.HasValue && userId.Value > 0 ? (object)userId.Value : DBNull.Value;
                cmd.Parameters.AddWithValue("@qt", string.IsNullOrWhiteSpace(queueType) ? "Online" : queueType.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool BookOnlineToken(int userId, string customerName, string businessName, string serviceName, out string tokenNo, out string errorMsg)
        {
            tokenNo = string.Empty;
            errorMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(businessName) || string.IsNullOrWhiteSpace(serviceName))
            {
                errorMsg = "Please choose a valid business and service.";
                return false;
            }

            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    int bizId = 0;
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

                    // Prevent duplicate waiting/serving token at the same venue & service for the same user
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

            notification_bl notif = new notification_bl();
            notif.insert("user", customerName, "Queue Token Generated", "Token " + tokenNo + " booked at " + businessName + " (" + serviceName + ").", "success");
            notif.insert("business", businessName, "New Customer in Queue", customerName + " joined queue with Token " + tokenNo + " for " + serviceName + ".", "info");
            return true;
        }

        public DataSet select()
        {
            return Query("SELECT *, ISNULL(QueueType,'Online') AS QueueTypeDisplay FROM dbo.Queue ORDER BY Id DESC");
        }

        public DataSet selectFiltered(string bizFilter, string statusFilter, string queueTypeFilter)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT *, ISNULL(QueueType,'Online') AS QueueTypeDisplay FROM dbo.Queue " +
                "WHERE (@biz='' OR BusinessName LIKE '%' + @biz + '%' OR CustomerName LIKE '%' + @biz + '%' OR TokenNumber LIKE '%' + @biz + '%') " +
                "AND (@st='All' OR LTRIM(RTRIM(Status))=@st) " +
                "AND (@qt='All' OR ISNULL(QueueType,'Online')=@qt) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@biz", (bizFilter ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(statusFilter) ? "All" : statusFilter.Trim());
                cmd.Parameters.AddWithValue("@qt", string.IsNullOrWhiteSpace(queueTypeFilter) ? "All" : queueTypeFilter.Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyBusiness(string bnm)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Queue WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn) ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@bn", (bnm ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyUser(string cnm)
        {
            return selectbyUserOwned(0, cnm);
        }

        public DataSet selectbyUserOwned(int userId, string fallbackCustomerName)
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

        public DataSet selectbyId(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Queue WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow selectByIdOwned(int id, int userId, string fallbackCustomerName)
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
            DataRow row = selectByIdOwned(id, userId, fallbackCustomerName);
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
            new notification_bl().insert("business", bnm, "Token Cancelled by Customer", (fallbackCustomerName ?? "Customer") + " cancelled waiting token " + tkn + ".", "warning");
            return true;
        }

        public bool UpdateOwnedService(int id, int userId, string fallbackCustomerName, string businessName, string serviceName, out string errorMsg)
        {
            errorMsg = string.Empty;
            DataRow row = selectByIdOwned(id, userId, fallbackCustomerName);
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

        public void update(int id, string tkn, string cnm, string bnm, string srv, string st, string tm)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Queue SET TokenNumber=@tkn, CustomerName=@cnm, BusinessName=@bnm, ServiceName=@srv, Status=@st, JoinedTime=@tm, " +
                "ServingStartedAt = CASE WHEN @st='Serving' THEN ISNULL(ServingStartedAt, GETDATE()) ELSE ServingStartedAt END, " +
                "CompletedAt = CASE WHEN @st IN ('Completed','Cancelled','Skipped') THEN ISNULL(CompletedAt, GETDATE()) ELSE CompletedAt END " +
                "WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@tkn", (tkn ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cnm", (cnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@bnm", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@srv", (srv ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", (st ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@tm", (tm ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Queue WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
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
