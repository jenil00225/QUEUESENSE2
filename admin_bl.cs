using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    /// <summary>
    /// Single centralized Business Logic class for the entire Admin Panel
    /// (admin authentication, dashboard statistics, user management, business management,
    /// category management, queue & crowd monitoring, complaints & reviews moderation,
    /// notifications, system settings, public CMS content, and report connections).
    /// </summary>
    public class admin_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        // ------------------------------------------------------------------
        // Admin Authentication & Platform Dashboard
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

        public DataSet GetAdminDashboardStats()
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();

                using (SqlCommand c0 = new SqlCommand(
                    "SELECT " +
                    "(SELECT COUNT(*) FROM dbo.Register) AS TotalUsers, " +
                    "(SELECT COUNT(*) FROM dbo.Register WHERE ISNULL(IsActive,1)=1) AS ActiveUsers, " +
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

        // ------------------------------------------------------------------
        // User Management
        // ------------------------------------------------------------------

        public bool UserEmailExists(string email, int excludeId = 0)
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

        public DataSet GetUsersFiltered(string search, string mode)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Id, Name, Email, Phone, Image, ISNULL(IsActive,1) AS IsActive, CreatedAt, " +
                "CASE WHEN ISNULL(IsActive,1)=1 THEN 'Active' ELSE 'Inactive' END AS AccountStatus " +
                "FROM dbo.Register " +
                "WHERE (@q='' OR Name LIKE '%' + @q + '%' OR Email LIKE '%' + @q + '%' OR Phone LIKE '%' + @q + '%') " +
                "AND ( " +
                "  (@mode IN ('Active','GenuineActive') AND ISNULL(IsActive,1)=1) OR " +
                "  (@mode IN ('Inactive','GenuineInactive') AND ISNULL(IsActive,1)=0) OR " +
                "  (@mode IN ('All','GenuineAll')) " +
                ") " +
                "ORDER BY CASE WHEN ISNULL(IsActive,1)=1 THEN 0 ELSE 1 END, Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@q", (search ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@mode", string.IsNullOrWhiteSpace(mode) ? "All" : mode);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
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

        public void CreateUser(string nm, string em, string pn, string pass, string img, bool isActive = true)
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

        public void UpdateUser(int id, string nm, string em, string pn, string newPlainPasswordOrBlank, string img, bool? isActive = null)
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

        public void SetUserActiveStatus(int id, bool isActive)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Register SET IsActive=@act WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@act", SqlDbType.Bit).Value = isActive;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteUser(int id)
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
        // Business Management (Delegated to centralized business_bl.cs)
        // ------------------------------------------------------------------

        public bool BusinessEmailExists(string email, int excludeId = 0)
        {
            return new business_bl().EmailExists(email, excludeId);
        }

        public DataSet GetBusinesses()
        {
            return new business_bl().select();
        }

        public DataSet GetBusinessesFiltered(string search, string statusFilter, string categoryFilter)
        {
            return new business_bl().selectFiltered(search, statusFilter, categoryFilter);
        }

        public DataSet GetBusinessById(int id)
        {
            return new business_bl().selectbyId(id);
        }

        public int GetCategoryIdByName(string categoryName)
        {
            return new business_bl().GetCategoryIdByName(categoryName);
        }

        public void CreateBusiness(int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string pass, string st, string img)
        {
            new business_bl().insert(cid, fnm, phn, eml, bnm, cat, addr, cap, optm, cltm, pass, st, img);
        }

        public void UpdateBusiness(int id, int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string passOrBlank, string st, string img)
        {
            new business_bl().update(id, cid, fnm, phn, eml, bnm, cat, addr, cap, optm, cltm, passOrBlank, st, img);
        }

        public void UpdateBusinessStatusAdmin(int id, string newStatus, string adminEmail)
        {
            new business_bl().UpdateStatusAdmin(id, newStatus, adminEmail);
        }

        public void DeleteBusiness(int id)
        {
            new business_bl().delete(id);
        }

        // ------------------------------------------------------------------
        // Category Management
        // ------------------------------------------------------------------

        public DataSet GetCategories()
        {
            return Query("SELECT * FROM dbo.Category ORDER BY Id DESC");
        }

        public DataSet GetActiveCategories()
        {
            return Query("SELECT * FROM dbo.Category WHERE Status='Active' ORDER BY CategoryName");
        }

        public DataSet GetCategoryPerformance()
        {
            return Query(
                "SELECT c.Id, c.CategoryName, c.Icon, c.Capacity, c.Status, " +
                "COUNT(DISTINCT b.Id) AS BusinessCount, " +
                "COUNT(q.Id) AS TotalBookings, " +
                "ISNULL(AVG(TRY_CAST(r.Rating AS FLOAT)), 0) AS AvgRating " +
                "FROM dbo.Category c " +
                "LEFT JOIN dbo.Business b ON (b.CatId=c.Id OR LTRIM(RTRIM(LOWER(b.Category)))=LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "LEFT JOIN dbo.Queue q ON (q.BusinessId=b.Id OR LTRIM(RTRIM(LOWER(q.BusinessName)))=LTRIM(RTRIM(LOWER(b.BusinessName)))) " +
                "LEFT JOIN dbo.Review r ON (r.BusinessId=b.Id OR LTRIM(RTRIM(LOWER(r.BusinessName)))=LTRIM(RTRIM(LOWER(b.BusinessName)))) " +
                "GROUP BY c.Id, c.CategoryName, c.Icon, c.Capacity, c.Status ORDER BY TotalBookings DESC, c.Id DESC");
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

        public void CreateCategory(string nm, string icon, string cap, string img, string st)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Category(CategoryName, Icon, Capacity, Image, Status) VALUES(@nm, @ic, @cap, @img, @st)", con))
            {
                cmd.Parameters.AddWithValue("@nm", (nm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@ic", (icon ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cap", (cap ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Active" : st.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateCategory(int id, string nm, string icon, string cap, string img, string st)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Category SET CategoryName=@nm, Icon=@ic, Capacity=@cap, Image=@img, Status=@st WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@nm", (nm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@ic", (icon ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cap", (cap ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Active" : st.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteCategory(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    using (SqlCommand clrBiz = new SqlCommand("UPDATE dbo.Business SET CatId=NULL WHERE CatId=@id", con, tx))
                    {
                        clrBiz.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        clrBiz.ExecuteNonQuery();
                    }
                    using (SqlCommand clrCnt = new SqlCommand("UPDATE dbo.Counter SET CategoryId=NULL WHERE CategoryId=@id", con, tx))
                    {
                        clrCnt.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        clrCnt.ExecuteNonQuery();
                    }
                    using (SqlCommand del = new SqlCommand("DELETE FROM dbo.Category WHERE Id=@id", con, tx))
                    {
                        del.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        del.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }

        // ------------------------------------------------------------------
        // Queue & Crowd Monitoring
        // ------------------------------------------------------------------

        public DataSet GetQueues()
        {
            return Query("SELECT *, ISNULL(QueueType,'Online') AS QueueTypeDisplay FROM dbo.Queue ORDER BY Id DESC");
        }

        public DataSet GetQueuesFiltered(string bizFilter, string statusFilter, string queueTypeFilter)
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

        public DataSet GetQueueById(int id)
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

        public void CreateQueueToken(string tkn, string cnm, string bnm, string srv, string st, string tm, int? bizId = null, int? userId = null, string queueType = "Online")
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

        public void UpdateQueueToken(int id, string tkn, string cnm, string bnm, string srv, string st, string tm)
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

        public void DeleteQueueToken(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Queue WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet GetCrowdRecords()
        {
            return Query("SELECT * FROM dbo.Crowd ORDER BY Id DESC");
        }

        // ------------------------------------------------------------------
        // Complaint & Review Moderation
        // ------------------------------------------------------------------

        public DataSet GetComplaints()
        {
            return Query("SELECT * FROM dbo.Complaint ORDER BY Id DESC");
        }

        public DataSet GetComplaintById(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Complaint WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void CreateComplaint(string vn, string cmp, string iss, string pri, string st, int? userId = null)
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
        }

        public void UpdateComplaint(int id, string vn, string cmp, string iss, string pri, string st)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Complaint SET Venue=@vn, Complainant=@cmp, Issue=@iss, Priority=@pri, Status=@st WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@vn", (vn ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cmp", (cmp ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@iss", (iss ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@pri", (pri ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", (st ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteComplaint(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Complaint WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet GetReviews()
        {
            return Query("SELECT * FROM dbo.Review ORDER BY Id DESC");
        }

        public void DeleteReview(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Review WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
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

        public DataSet GetNotificationsByRecipient(string role, string rec)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Notifications " +
                "WHERE LOWER(LTRIM(RTRIM(Role)))=LOWER(@r) AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@r", (role ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rc", (rec ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public int GetUnreadNotificationCount(string role, string rec)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Notifications " +
                "WHERE IsRead=0 AND LOWER(LTRIM(RTRIM(Role)))=LOWER(@r) AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.AddWithValue("@r", (role ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rc", (rec ?? string.Empty).Trim());
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void MarkAllNotificationsRead(string role, string rec)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Notifications SET IsRead=1 WHERE LOWER(LTRIM(RTRIM(Role)))=LOWER(@r) AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.AddWithValue("@r", (role ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rc", (rec ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ------------------------------------------------------------------
        // System Settings & Public CMS Content
        // ------------------------------------------------------------------

        public DataSet GetSettings()
        {
            return Query("SELECT TOP 1 * FROM dbo.Settings ORDER BY Id ASC");
        }

        public void UpdateSettings(string platformName, string supportEmail, int lowPct, int modPct, string tokenPrefix, bool autoNotif, bool allowReg)
        {
            string pnm = string.IsNullOrWhiteSpace(platformName) ? "QueueSense" : platformName.Trim();
            string eml = string.IsNullOrWhiteSpace(supportEmail) ? "admin@queuesense.io" : supportEmail.Trim();
            string pfx = string.IsNullOrWhiteSpace(tokenPrefix) ? "T-" : tokenPrefix.Trim();

            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int existingId = 0;
                using (SqlCommand chk = new SqlCommand("SELECT TOP 1 Id FROM dbo.Settings ORDER BY Id ASC", con))
                {
                    object res = chk.ExecuteScalar();
                    if (res != null && res != DBNull.Value) existingId = Convert.ToInt32(res);
                }

                string sql = existingId > 0
                    ? "UPDATE dbo.Settings SET PlatformName=@pnm, SupportEmail=@eml, LowCrowdMaxPct=@low, ModerateCrowdMaxPct=@mod, TokenPrefix=@pfx, AutoNotifications=@an, AllowRegistrations=@ar, UpdatedAt=GETDATE() WHERE Id=@id"
                    : "INSERT INTO dbo.Settings(PlatformName, SupportEmail, LowCrowdMaxPct, ModerateCrowdMaxPct, TokenPrefix, AutoNotifications, AllowRegistrations) VALUES(@pnm, @eml, @low, @mod, @pfx, @an, @ar)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (existingId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                    cmd.Parameters.AddWithValue("@pnm", pnm);
                    cmd.Parameters.AddWithValue("@eml", eml);
                    cmd.Parameters.Add("@low", SqlDbType.Int).Value = lowPct;
                    cmd.Parameters.Add("@mod", SqlDbType.Int).Value = modPct;
                    cmd.Parameters.AddWithValue("@pfx", pfx);
                    cmd.Parameters.Add("@an", SqlDbType.Bit).Value = autoNotif;
                    cmd.Parameters.Add("@ar", SqlDbType.Bit).Value = allowReg;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ResetSettingsDefaults()
        {
            UpdateSettings("QueueSense", "admin@queuesense.io", 50, 80, "T-", true, true);
        }

        public DataSet GetAboutPage()
        {
            return Query("SELECT TOP 1 * FROM dbo.AboutPage ORDER BY Id ASC");
        }

        public void UpdateAboutPage(
            string badge, string title, string desc,
            string p1Title, string p1Desc,
            string p2Title, string p2Desc,
            string p3Title, string p3Desc,
            string projTitle, string projGuide, string dept, string tech)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int existingId = 0;
                using (SqlCommand chk = new SqlCommand("SELECT TOP 1 Id FROM dbo.AboutPage ORDER BY Id ASC", con))
                {
                    object res = chk.ExecuteScalar();
                    if (res != null && res != DBNull.Value) existingId = Convert.ToInt32(res);
                }

                string sql = existingId > 0
                    ? "UPDATE dbo.AboutPage SET BadgeText=@b, Title=@t, Description=@d, Pillar1Title=@p1t, Pillar1Desc=@p1d, Pillar2Title=@p2t, Pillar2Desc=@p2d, Pillar3Title=@p3t, Pillar3Desc=@p3d, ProjectTitle=@pt, ProjectGuide=@pg, Department=@dp, TechStack=@tc WHERE Id=@id"
                    : "INSERT INTO dbo.AboutPage(BadgeText, Title, Description, Pillar1Title, Pillar1Desc, Pillar2Title, Pillar2Desc, Pillar3Title, Pillar3Desc, ProjectTitle, ProjectGuide, Department, TechStack) VALUES(@b,@t,@d,@p1t,@p1d,@p2t,@p2d,@p3t,@p3d,@pt,@pg,@dp,@tc)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (existingId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                    cmd.Parameters.AddWithValue("@b", (badge ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@t", (title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@d", (desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p1t", (p1Title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p1d", (p1Desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p2t", (p2Title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p2d", (p2Desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p3t", (p3Title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p3d", (p3Desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@pt", (projTitle ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@pg", (projGuide ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@dp", (dept ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@tc", (tech ?? string.Empty).Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet GetHowItWorksHeader()
        {
            return Query("SELECT TOP 1 * FROM dbo.HowItWorksPage ORDER BY Id ASC");
        }

        public void UpdateHowItWorksHeader(string badge, string title, string desc, string ctaTitle, string ctaDesc)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int existingId = 0;
                using (SqlCommand chk = new SqlCommand("SELECT TOP 1 Id FROM dbo.HowItWorksPage ORDER BY Id ASC", con))
                {
                    object res = chk.ExecuteScalar();
                    if (res != null && res != DBNull.Value) existingId = Convert.ToInt32(res);
                }

                string sql = existingId > 0
                    ? "UPDATE dbo.HowItWorksPage SET BadgeText=@b, Title=@t, Description=@d, CtaTitle=@ct, CtaDescription=@cd WHERE Id=@id"
                    : "INSERT INTO dbo.HowItWorksPage(BadgeText, Title, Description, CtaTitle, CtaDescription) VALUES(@b,@t,@d,@ct,@cd)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (existingId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                    cmd.Parameters.AddWithValue("@b", (badge ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@t", (title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@d", (desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@ct", (ctaTitle ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@cd", (ctaDesc ?? string.Empty).Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet GetHowItWorksSteps()
        {
            return Query("SELECT * FROM dbo.HowItWorksSteps ORDER BY StepNumber ASC, Id ASC");
        }

        public DataSet GetHowItWorksStepById(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.HowItWorksSteps WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void AddHowItWorksStep(int stepNo, string tag, string title, string desc, string color)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.HowItWorksSteps(StepNumber, TagText, StepTitle, StepDescription, BadgeColor) " +
                "VALUES(@sn, @tg, @st, @sd, @cl)", con))
            {
                cmd.Parameters.Add("@sn", SqlDbType.Int).Value = stepNo;
                cmd.Parameters.AddWithValue("@tg", (tag ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", (title ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@sd", (desc ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cl", string.IsNullOrWhiteSpace(color) ? "blue" : color.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateHowItWorksStep(int id, int stepNo, string tag, string title, string desc, string color)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.HowItWorksSteps SET StepNumber=@sn, TagText=@tg, StepTitle=@st, StepDescription=@sd, BadgeColor=@cl WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@sn", SqlDbType.Int).Value = stepNo;
                cmd.Parameters.AddWithValue("@tg", (tag ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", (title ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@sd", (desc ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cl", string.IsNullOrWhiteSpace(color) ? "blue" : color.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteHowItWorksStep(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.HowItWorksSteps WHERE Id=@id", con))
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
