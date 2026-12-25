using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace QueueSense
{
    public class business_bl
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;

        string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            con = new SqlConnection(s);
            con.Open();
            return con;
        }

        // ============================================================
        // 1. PASSWORD HASHING HELPERS (PBKDF2)
        // ============================================================
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return "";
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
            {
                byte[] hash = pbkdf2.GetBytes(32);
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(string password, string storedHash, string legacyPlaintext)
        {
            if (string.IsNullOrEmpty(password)) return false;
            if (!string.IsNullOrEmpty(storedHash) && storedHash.Contains(":"))
            {
                string[] parts = storedHash.Split(':');
                if (parts.Length == 2)
                {
                    try
                    {
                        byte[] salt = Convert.FromBase64String(parts[0]);
                        byte[] expected = Convert.FromBase64String(parts[1]);
                        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
                        {
                            byte[] actual = pbkdf2.GetBytes(32);
                            if (actual.Length != expected.Length) return false;
                            int diff = 0;
                            for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
                            return diff == 0;
                        }
                    }
                    catch { return false; }
                }
            }
            return !string.IsNullOrEmpty(legacyPlaintext) && legacyPlaintext.Trim() == password.Trim();
        }

        // ============================================================
        // 2. BUSINESS ACCOUNT & PROFILE CRUD
        // ============================================================
        public void insert(int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string pass, string st, string img)
        {
            string hash = HashPassword(pass ?? "");
            cmd = new SqlCommand(
                "INSERT INTO Business(CatId, FullName, Phone, Email, BusinessName, Category, Address, Capacity, OpenTime, CloseTime, Password, PasswordHash, Status, Image) " +
                "VALUES(@cid, @fnm, @phn, @eml, @bnm, @cat, @addr, @cap, @optm, @cltm, @pass, @phash, @st, @img)", con);
            cmd.Parameters.AddWithValue("@cid", cid);
            cmd.Parameters.AddWithValue("@fnm", fnm ?? "");
            cmd.Parameters.AddWithValue("@phn", phn ?? "");
            cmd.Parameters.AddWithValue("@eml", eml ?? "");
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cat", cat ?? "");
            cmd.Parameters.AddWithValue("@addr", addr ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@optm", optm ?? "");
            cmd.Parameters.AddWithValue("@cltm", cltm ?? "");
            cmd.Parameters.AddWithValue("@pass", "");
            cmd.Parameters.AddWithValue("@phash", hash);
            cmd.Parameters.AddWithValue("@st", st ?? "Pending");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Business", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectActiveExplore()
        {
            da = new SqlDataAdapter("SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM Business b INNER JOIN Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) WHERE b.Status='Active' AND c.Status='Active'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyCategoryId(int cid)
        {
            cmd = new SqlCommand("SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM Business b INNER JOIN Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) WHERE b.Status='Active' AND c.Status='Active' AND c.Id=@cid", con);
            cmd.Parameters.AddWithValue("@cid", cid);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyCategory(string cat)
        {
            cmd = new SqlCommand("SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM Business b INNER JOIN Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) WHERE b.Status='Active' AND c.Status='Active' AND LTRIM(RTRIM(LOWER(c.CategoryName))) = LTRIM(RTRIM(LOWER(@cat)))", con);
            cmd.Parameters.AddWithValue("@cat", cat ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            cmd = new SqlCommand("select * from Business where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyEmail(string eml)
        {
            cmd = new SqlCommand("select * from Business where LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml)))", con);
            cmd.Parameters.AddWithValue("@eml", eml ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataRow loginBusiness(string email, string password)
        {
            DataSet dsBiz = selectbyEmail(email);
            if (dsBiz.Tables.Count == 0 || dsBiz.Tables[0].Rows.Count == 0) return null;
            DataRow row = dsBiz.Tables[0].Rows[0];
            string storedHash = row.Table.Columns.Contains("PasswordHash") ? row["PasswordHash"].ToString() : "";
            string legacyPass = row["Password"].ToString();
            if (!VerifyPassword(password, storedHash, legacyPass)) return null;

            if (string.IsNullOrEmpty(storedHash))
            {
                string newHash = HashPassword(password);
                cmd = new SqlCommand("UPDATE Business SET PasswordHash=@ph, Password='' WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@ph", newHash);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(row["Id"]));
                cmd.ExecuteNonQuery();
            }
            return row;
        }

        public void update(int id, int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string pass, string st, string img)
        {
            string hashSql = "";
            if (!string.IsNullOrWhiteSpace(pass))
            {
                hashSql = ", PasswordHash=@phash, Password=''";
            }
            cmd = new SqlCommand(
                "update Business set CatId=@cid, FullName=@fnm, Phone=@phn, Email=@eml, BusinessName=@bnm, Category=@cat, Address=@addr, Capacity=@cap, OpenTime=@optm, CloseTime=@cltm, Status=@st, Image=@img" + hashSql + " where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@cid", cid);
            cmd.Parameters.AddWithValue("@fnm", fnm ?? "");
            cmd.Parameters.AddWithValue("@phn", phn ?? "");
            cmd.Parameters.AddWithValue("@eml", eml ?? "");
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cat", cat ?? "");
            cmd.Parameters.AddWithValue("@addr", addr ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@optm", optm ?? "");
            cmd.Parameters.AddWithValue("@cltm", cltm ?? "");
            if (!string.IsNullOrWhiteSpace(pass))
            {
                cmd.Parameters.AddWithValue("@phash", HashPassword(pass));
            }
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            cmd.ExecuteNonQuery();
        }

        public void updateProfileWithDescription(int id, int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string desc, string newPass, string img)
        {
            string hashSql = string.IsNullOrWhiteSpace(newPass) ? "" : ", PasswordHash=@phash, Password=''";
            cmd = new SqlCommand(
                "UPDATE Business SET CatId=@cid, FullName=@fnm, Phone=@phn, Email=@eml, BusinessName=@bnm, Category=@cat, Address=@addr, Capacity=@cap, OpenTime=@optm, CloseTime=@cltm, Description=@desc, Image=@img" + hashSql + " WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@cid", cid);
            cmd.Parameters.AddWithValue("@fnm", fnm ?? "");
            cmd.Parameters.AddWithValue("@phn", phn ?? "");
            cmd.Parameters.AddWithValue("@eml", eml ?? "");
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cat", cat ?? "");
            cmd.Parameters.AddWithValue("@addr", addr ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@optm", optm ?? "");
            cmd.Parameters.AddWithValue("@cltm", cltm ?? "");
            cmd.Parameters.AddWithValue("@desc", desc ?? "");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            if (!string.IsNullOrWhiteSpace(newPass))
            {
                cmd.Parameters.AddWithValue("@phash", HashPassword(newPass));
            }
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Business where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ============================================================
        // 3. CATEGORIES & SERVICES / COUNTERS (SINGLE SHARED BL)
        // ============================================================
        public DataSet selectActiveCategories()
        {
            da = new SqlDataAdapter("SELECT Id, CategoryName, Icon FROM Category WHERE Status='Active' ORDER BY CategoryName ASC", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectCountersByBusiness(string bnm, int categoryIdFilter = 0, string search = "")
        {
            string sql = "SELECT ct.*, ISNULL(c.CategoryName, 'General') AS CategoryName FROM Counter ct LEFT JOIN Category c ON ct.CategoryId = c.Id WHERE LTRIM(RTRIM(LOWER(ct.BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))";
            if (categoryIdFilter > 0) sql += " AND ct.CategoryId=@catId";
            if (!string.IsNullOrWhiteSpace(search)) sql += " AND (ct.CounterName LIKE @q OR ct.ServiceName LIKE @q OR ct.StaffName LIKE @q)";
            sql += " ORDER BY ct.Id DESC";

            cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            if (categoryIdFilter > 0) cmd.Parameters.AddWithValue("@catId", categoryIdFilter);
            if (!string.IsNullOrWhiteSpace(search)) cmd.Parameters.AddWithValue("@q", "%" + search.Trim() + "%");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectCounterById(int id, string bnm)
        {
            cmd = new SqlCommand("SELECT * FROM Counter WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void insertCounter(string bnm, string cnm, string srv, string stf, string tm, string st, int catId, bool isAvail, string desc)
        {
            cmd = new SqlCommand(
                "INSERT INTO Counter(BusinessName, CounterName, ServiceName, StaffName, AvgTime, Status, CategoryId, IsAvailable, Description) " +
                "VALUES(@bnm, @cnm, @srv, @stf, @tm, @st, @catId, @avail, @desc)", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cnm", cnm ?? "");
            cmd.Parameters.AddWithValue("@srv", srv ?? "");
            cmd.Parameters.AddWithValue("@stf", stf ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "Active");
            cmd.Parameters.AddWithValue("@catId", catId > 0 ? (object)catId : DBNull.Value);
            cmd.Parameters.AddWithValue("@avail", isAvail);
            cmd.Parameters.AddWithValue("@desc", desc ?? "");
            cmd.ExecuteNonQuery();
        }

        public void updateCounter(int id, string bnm, string cnm, string srv, string stf, string tm, string st, int catId, bool isAvail, string desc)
        {
            cmd = new SqlCommand(
                "UPDATE Counter SET CounterName=@cnm, ServiceName=@srv, StaffName=@stf, AvgTime=@tm, Status=@st, CategoryId=@catId, IsAvailable=@avail, Description=@desc " +
                "WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cnm", cnm ?? "");
            cmd.Parameters.AddWithValue("@srv", srv ?? "");
            cmd.Parameters.AddWithValue("@stf", stf ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "Active");
            cmd.Parameters.AddWithValue("@catId", catId > 0 ? (object)catId : DBNull.Value);
            cmd.Parameters.AddWithValue("@avail", isAvail);
            cmd.Parameters.AddWithValue("@desc", desc ?? "");
            cmd.ExecuteNonQuery();
        }

        public void toggleCounterStatus(int id, string bnm)
        {
            cmd = new SqlCommand(
                "UPDATE Counter SET Status = CASE WHEN Status='Active' THEN 'Inactive' ELSE 'Active' END, " +
                "IsAvailable = CASE WHEN Status='Active' THEN 0 ELSE 1 END " +
                "WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.ExecuteNonQuery();
        }

        public bool deleteCounterSafe(int id, string bnm)
        {
            cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Queue q INNER JOIN Counter c ON LTRIM(RTRIM(LOWER(q.ServiceName)))=LTRIM(RTRIM(LOWER(c.ServiceName))) AND LTRIM(RTRIM(LOWER(q.BusinessName)))=LTRIM(RTRIM(LOWER(c.BusinessName))) " +
                "WHERE c.Id=@id AND LTRIM(RTRIM(LOWER(c.BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) AND q.Status IN ('Waiting','Serving')", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            int activeTokens = Convert.ToInt32(cmd.ExecuteScalar());
            if (activeTokens > 0) return false;

            cmd = new SqlCommand("DELETE FROM Counter WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.ExecuteNonQuery();
            return true;
        }

        public DataSet getCategoryWiseServiceComparison(string bnm)
        {
            cmd = new SqlCommand(
                "SELECT ISNULL(c.CategoryName, 'General') AS CategoryName, " +
                "COUNT(DISTINCT ct.Id) AS ServiceCount, " +
                "COUNT(q.Id) AS TotalTokens, " +
                "SUM(CASE WHEN q.Status='Completed' THEN 1 ELSE 0 END) AS CompletedTokens, " +
                "ISNULL(AVG(CAST(q.WaitMinutes AS FLOAT)), 0) AS AvgWaitMinutes " +
                "FROM Counter ct " +
                "LEFT JOIN Category c ON ct.CategoryId = c.Id " +
                "LEFT JOIN Queue q ON LTRIM(RTRIM(LOWER(ct.ServiceName)))=LTRIM(RTRIM(LOWER(q.ServiceName))) AND LTRIM(RTRIM(LOWER(ct.BusinessName)))=LTRIM(RTRIM(LOWER(q.BusinessName))) " +
                "WHERE LTRIM(RTRIM(LOWER(ct.BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) " +
                "GROUP BY ISNULL(c.CategoryName, 'General') ORDER BY TotalTokens DESC", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        // ============================================================
        // 4. SMART QUEUE MANAGEMENT (ONLINE + WALK-IN + TRANSACTIONS)
        // ============================================================
        public bool isQueuePaused(string bnm)
        {
            cmd = new SqlCommand("SELECT ISNULL(IsQueuePaused, 0) FROM Business WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            object res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value && Convert.ToBoolean(res);
        }

        public void setQueuePauseState(string bnm, bool paused, string actorEmail)
        {
            cmd = new SqlCommand("UPDATE Business SET IsQueuePaused=@p WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@p", paused);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.ExecuteNonQuery();
            writeAuditLog(getBusinessIdByName(bnm), null, paused ? "QUEUE_PAUSED" : "QUEUE_RESUMED", actorEmail, "Queue state changed for " + bnm);
        }

        int getBusinessIdByName(string bnm)
        {
            cmd = new SqlCommand("SELECT TOP 1 Id FROM Business WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            object res = cmd.ExecuteScalar();
            return (res != null && res != DBNull.Value) ? Convert.ToInt32(res) : 0;
        }

        public string insertTokenAtomic(string cnm, string bnm, string srv, string tokenSource, string actorEmail)
        {
            using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    string prefix = "T-";
                    SqlCommand cmdPfx = new SqlCommand("SELECT TOP 1 TokenPrefix FROM Settings ORDER BY Id ASC", con, tx);
                    object pfxObj = cmdPfx.ExecuteScalar();
                    if (pfxObj != null && pfxObj != DBNull.Value && !string.IsNullOrWhiteSpace(pfxObj.ToString()))
                    {
                        prefix = pfxObj.ToString().Trim();
                    }

                    SqlCommand cmdMax = new SqlCommand("SELECT ISNULL(MAX(Id), 0) FROM Queue WITH (TABLOCKX, HOLDLOCK)", con, tx);
                    int nextNo = 101 + Convert.ToInt32(cmdMax.ExecuteScalar());
                    string tokenNo = prefix + nextNo.ToString();

                    int bizId = 0;
                    SqlCommand cmdBiz = new SqlCommand("SELECT TOP 1 Id FROM Business WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con, tx);
                    cmdBiz.Parameters.AddWithValue("@bnm", bnm ?? "");
                    object bObj = cmdBiz.ExecuteScalar();
                    if (bObj != null && bObj != DBNull.Value) bizId = Convert.ToInt32(bObj);

                    string joinedTime = DateTime.Now.ToString("hh:mm tt");
                    SqlCommand cmdIns = new SqlCommand(
                        "INSERT INTO Queue(TokenNumber, CustomerName, BusinessName, ServiceName, Status, JoinedTime, BusinessId, TokenSource, CreatedAt) " +
                        "OUTPUT INSERTED.Id VALUES(@tkn, @cnm, @bnm, @srv, 'Waiting', @tm, @bid, @src, GETDATE())", con, tx);
                    cmdIns.Parameters.AddWithValue("@tkn", tokenNo);
                    cmdIns.Parameters.AddWithValue("@cnm", cnm ?? "");
                    cmdIns.Parameters.AddWithValue("@bnm", bnm ?? "");
                    cmdIns.Parameters.AddWithValue("@srv", srv ?? "");
                    cmdIns.Parameters.AddWithValue("@tm", joinedTime);
                    cmdIns.Parameters.AddWithValue("@bid", bizId > 0 ? (object)bizId : DBNull.Value);
                    cmdIns.Parameters.AddWithValue("@src", string.IsNullOrEmpty(tokenSource) ? "Online" : tokenSource);
                    int newId = Convert.ToInt32(cmdIns.ExecuteScalar());

                    SqlCommand cmdAudit = new SqlCommand(
                        "INSERT INTO QueueAuditLog(BusinessId, TokenId, Action, ActorEmail, Details) VALUES(@bid, @tid, @act, @actor, @det)", con, tx);
                    cmdAudit.Parameters.AddWithValue("@bid", bizId > 0 ? (object)bizId : DBNull.Value);
                    cmdAudit.Parameters.AddWithValue("@tid", newId);
                    cmdAudit.Parameters.AddWithValue("@act", "TOKEN_CREATED_" + (tokenSource ?? "Online").ToUpper());
                    cmdAudit.Parameters.AddWithValue("@actor", actorEmail ?? "");
                    cmdAudit.Parameters.AddWithValue("@det", "Token " + tokenNo + " issued for " + cnm + " (" + srv + ")");
                    cmdAudit.ExecuteNonQuery();

                    tx.Commit();

                    tryNotifyCustomer("user", cnm, "Token Confirmed: " + tokenNo, "Your " + tokenSource + " token " + tokenNo + " at " + bnm + " for " + srv + " is confirmed.", "success");
                    return tokenNo;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public string callNextToken(string bnm, string actorEmail)
        {
            if (isQueuePaused(bnm)) return "";
            using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    SqlCommand cmdNext = new SqlCommand(
                        "SELECT TOP 1 Id, TokenNumber, CustomerName, ServiceName, CreatedAt FROM Queue WITH (UPDLOCK, READPAST) " +
                        "WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) AND Status='Waiting' ORDER BY Id ASC", con, tx);
                    cmdNext.Parameters.AddWithValue("@bnm", bnm ?? "");
                    SqlDataAdapter daNext = new SqlDataAdapter(cmdNext);
                    DataTable dtNext = new DataTable();
                    daNext.Fill(dtNext);
                    if (dtNext.Rows.Count == 0)
                    {
                        tx.Commit();
                        return null;
                    }

                    int tokenId = Convert.ToInt32(dtNext.Rows[0]["Id"]);
                    string tokenNo = dtNext.Rows[0]["TokenNumber"].ToString();
                    string custName = dtNext.Rows[0]["CustomerName"].ToString();
                    string srvName = dtNext.Rows[0]["ServiceName"].ToString();
                    DateTime createdAt = dtNext.Rows[0]["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(dtNext.Rows[0]["CreatedAt"]) : DateTime.Now;
                    int waitMins = Math.Max(0, (int)Math.Round((DateTime.Now - createdAt).TotalMinutes));

                    SqlCommand cmdUpd = new SqlCommand(
                        "UPDATE Queue SET Status='Serving', CalledAt=GETDATE(), WaitMinutes=@wm WHERE Id=@id", con, tx);
                    cmdUpd.Parameters.AddWithValue("@wm", waitMins);
                    cmdUpd.Parameters.AddWithValue("@id", tokenId);
                    cmdUpd.ExecuteNonQuery();

                    int bizId = 0;
                    SqlCommand cmdBiz = new SqlCommand("SELECT TOP 1 Id FROM Business WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con, tx);
                    cmdBiz.Parameters.AddWithValue("@bnm", bnm ?? "");
                    object bObj = cmdBiz.ExecuteScalar();
                    if (bObj != null && bObj != DBNull.Value) bizId = Convert.ToInt32(bObj);

                    SqlCommand cmdAudit = new SqlCommand(
                        "INSERT INTO QueueAuditLog(BusinessId, TokenId, Action, ActorEmail, Details) VALUES(@bid, @tid, 'TOKEN_CALLED', @actor, @det)", con, tx);
                    cmdAudit.Parameters.AddWithValue("@bid", bizId > 0 ? (object)bizId : DBNull.Value);
                    cmdAudit.Parameters.AddWithValue("@tid", tokenId);
                    cmdAudit.Parameters.AddWithValue("@actor", actorEmail ?? "");
                    cmdAudit.Parameters.AddWithValue("@det", "Called token " + tokenNo + " (" + custName + ") after " + waitMins + "m wait");
                    cmdAudit.ExecuteNonQuery();

                    tx.Commit();

                    tryNotifyCustomer("user", custName, "Your Turn Now: " + tokenNo, "Please proceed to the counter at " + bnm + " for " + srvName + ".", "warning");
                    return tokenNo;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public bool updateTokenStatus(int id, string bnm, string newStatus, string actorEmail)
        {
            DataSet dsTok = selectQueueById(id, bnm);
            if (dsTok.Tables.Count == 0 || dsTok.Tables[0].Rows.Count == 0) return false;
            DataRow r = dsTok.Tables[0].Rows[0];
            string tokenNo = r["TokenNumber"].ToString();
            string custName = r["CustomerName"].ToString();

            string extraSet = "";
            if (newStatus.Equals("Serving", StringComparison.OrdinalIgnoreCase) || newStatus.Equals("Recalled", StringComparison.OrdinalIgnoreCase))
            {
                if (newStatus.Equals("Recalled", StringComparison.OrdinalIgnoreCase)) newStatus = "Serving";
                extraSet = ", CalledAt=ISNULL(CalledAt, GETDATE()), WaitMinutes=ISNULL(WaitMinutes, DATEDIFF(MINUTE, CreatedAt, GETDATE()))";
            }
            else if (newStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase))
            {
                extraSet = ", CompletedAt=GETDATE(), ServiceMinutes=CASE WHEN CalledAt IS NOT NULL THEN DATEDIFF(MINUTE, CalledAt, GETDATE()) ELSE 5 END";
            }

            cmd = new SqlCommand("UPDATE Queue SET Status=@st" + extraSet + " WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@st", newStatus);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.ExecuteNonQuery();

            writeAuditLog(getBusinessIdByName(bnm), id, "STATUS_" + newStatus.ToUpper(), actorEmail, "Token " + tokenNo + " marked " + newStatus);
            tryNotifyCustomer("user", custName, "Token " + tokenNo + " — " + newStatus, "Your queue token " + tokenNo + " at " + bnm + " is now " + newStatus + ".", "info");
            return true;
        }

        public DataSet selectQueueByBusiness(string bnm, string statusFilter = "ALL")
        {
            string sql = "SELECT * FROM Queue WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))";
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "ALL")
            {
                sql += " AND Status=@st";
            }
            sql += " ORDER BY Id DESC";
            cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "ALL") cmd.Parameters.AddWithValue("@st", statusFilter);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectQueueById(int id, string bnm)
        {
            cmd = new SqlCommand("SELECT * FROM Queue WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void updateQueueToken(int id, string bnm, string tkn, string cnm, string srv, string st, string tm)
        {
            cmd = new SqlCommand("UPDATE Queue SET TokenNumber=@tkn, CustomerName=@cnm, ServiceName=@srv, Status=@st, JoinedTime=@tm WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@tkn", tkn ?? "");
            cmd.Parameters.AddWithValue("@cnm", cnm ?? "");
            cmd.Parameters.AddWithValue("@srv", srv ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.ExecuteNonQuery();
        }

        public void deleteQueueToken(int id, string bnm)
        {
            cmd = new SqlCommand("DELETE FROM Queue WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.ExecuteNonQuery();
        }

        void writeAuditLog(int bizId, int? tokenId, string action, string actorEmail, string details)
        {
            try
            {
                cmd = new SqlCommand("INSERT INTO QueueAuditLog(BusinessId, TokenId, Action, ActorEmail, Details) VALUES(@bid, @tid, @act, @actor, @det)", con);
                cmd.Parameters.AddWithValue("@bid", bizId > 0 ? (object)bizId : DBNull.Value);
                cmd.Parameters.AddWithValue("@tid", tokenId.HasValue ? (object)tokenId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@act", action ?? "");
                cmd.Parameters.AddWithValue("@actor", actorEmail ?? "");
                cmd.Parameters.AddWithValue("@det", details ?? "");
                cmd.ExecuteNonQuery();
            }
            catch { }
        }

        void tryNotifyCustomer(string role, string recipient, string title, string message, string type)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(recipient)) return;
                cmd = new SqlCommand("INSERT INTO Notifications(Role, Recipient, Title, Message, Type, IsRead) VALUES(@r, @rc, @t, @m, @tp, 0)", con);
                cmd.Parameters.AddWithValue("@r", role);
                cmd.Parameters.AddWithValue("@rc", recipient);
                cmd.Parameters.AddWithValue("@t", title);
                cmd.Parameters.AddWithValue("@m", message);
                cmd.Parameters.AddWithValue("@tp", type);
                cmd.ExecuteNonQuery();
            }
            catch { }
        }

        // ============================================================
        // 5. CROWD MANAGEMENT
        // ============================================================
        public DataSet selectCrowdByBusiness(string bnm)
        {
            cmd = new SqlCommand("SELECT * FROM Crowd WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) ORDER BY Id DESC", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectCrowdById(int id, string bnm)
        {
            cmd = new SqlCommand("SELECT * FROM Crowd WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public string calculateCrowdLevelFromSettings(int occ, int cap)
        {
            int lowPct = 50, modPct = 80;
            try
            {
                da = new SqlDataAdapter("SELECT TOP 1 LowCrowdMaxPct, ModerateCrowdMaxPct FROM Settings ORDER BY Id ASC", con);
                DataSet dsS = new DataSet();
                da.Fill(dsS);
                if (dsS.Tables.Count > 0 && dsS.Tables[0].Rows.Count > 0)
                {
                    int.TryParse(dsS.Tables[0].Rows[0]["LowCrowdMaxPct"].ToString(), out lowPct);
                    int.TryParse(dsS.Tables[0].Rows[0]["ModerateCrowdMaxPct"].ToString(), out modPct);
                }
            }
            catch { }
            int pct = cap > 0 ? (int)Math.Round((occ * 100.0) / cap) : 0;
            if (pct <= lowPct) return "Low";
            if (pct <= modPct) return "Moderate";
            return "High";
        }

        public void insertCrowd(string bnm, string occ, string cap, string lvl)
        {
            cmd = new SqlCommand("INSERT INTO Crowd(BusinessName, CurrentOccupancy, MaxCapacity, CrowdLevel, UpdatedTime) VALUES(@bnm, @occ, @cap, @lvl, @tm)", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@occ", occ ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@lvl", lvl ?? "Low");
            cmd.Parameters.AddWithValue("@tm", DateTime.Now.ToString("hh:mm tt"));
            cmd.ExecuteNonQuery();
        }

        public void updateCrowd(int id, string bnm, string occ, string cap, string lvl)
        {
            cmd = new SqlCommand("UPDATE Crowd SET CurrentOccupancy=@occ, MaxCapacity=@cap, CrowdLevel=@lvl, UpdatedTime=@tm WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@occ", occ ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@lvl", lvl ?? "Low");
            cmd.Parameters.AddWithValue("@tm", DateTime.Now.ToString("hh:mm tt"));
            cmd.ExecuteNonQuery();
        }

        public void deleteCrowd(int id, string bnm)
        {
            cmd = new SqlCommand("DELETE FROM Crowd WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.ExecuteNonQuery();
        }

        // ============================================================
        // 6. DASHBOARD, ANALYTICS, REVIEWS & NOTIFICATIONS
        // ============================================================
        public DataSet getDashboardSummary(string bnm)
        {
            cmd = new SqlCommand(
                "SELECT " +
                "COUNT(*) AS TotalTokens, " +
                "SUM(CASE WHEN CAST(CreatedAt AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS TodayTokens, " +
                "SUM(CASE WHEN Status='Waiting' THEN 1 ELSE 0 END) AS WaitingCount, " +
                "SUM(CASE WHEN Status='Serving' THEN 1 ELSE 0 END) AS ServingCount, " +
                "SUM(CASE WHEN Status='Completed' THEN 1 ELSE 0 END) AS CompletedCount, " +
                "SUM(CASE WHEN Status IN ('Cancelled','Skipped') THEN 1 ELSE 0 END) AS CancelledSkippedCount, " +
                "SUM(CASE WHEN ISNULL(TokenSource,'Online')='Online' THEN 1 ELSE 0 END) AS OnlineCount, " +
                "SUM(CASE WHEN TokenSource='Walk-In' THEN 1 ELSE 0 END) AS WalkInCount, " +
                "ISNULL(AVG(CAST(WaitMinutes AS FLOAT)), 0) AS AvgWaitMinutes, " +
                "ISNULL(AVG(CAST(ServiceMinutes AS FLOAT)), 0) AS AvgServiceMinutes " +
                "FROM Queue WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet getDailyMonthlyReport(string bnm, string periodType, DateTime? fromDate, DateTime? toDate)
        {
            string groupExpr = periodType == "monthly"
                ? "CONVERT(VARCHAR(7), CreatedAt, 120)"
                : "CONVERT(VARCHAR(10), CreatedAt, 120)";

            string sql =
                "SELECT " + groupExpr + " AS PeriodLabel, " +
                "COUNT(*) AS TotalTokens, " +
                "SUM(CASE WHEN ISNULL(TokenSource,'Online')='Online' THEN 1 ELSE 0 END) AS OnlineTokens, " +
                "SUM(CASE WHEN TokenSource='Walk-In' THEN 1 ELSE 0 END) AS WalkInTokens, " +
                "SUM(CASE WHEN Status='Completed' THEN 1 ELSE 0 END) AS CompletedTokens, " +
                "SUM(CASE WHEN Status IN ('Cancelled','Skipped') THEN 1 ELSE 0 END) AS CancelledSkippedTokens, " +
                "ISNULL(AVG(CAST(WaitMinutes AS FLOAT)), 0) AS AvgWaitMinutes " +
                "FROM Queue WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) ";
            if (fromDate.HasValue) sql += "AND CAST(CreatedAt AS DATE) >= @from ";
            if (toDate.HasValue) sql += "AND CAST(CreatedAt AS DATE) <= @to ";
            sql += "GROUP BY " + groupExpr + " ORDER BY PeriodLabel DESC";

            cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            if (fromDate.HasValue) cmd.Parameters.AddWithValue("@from", fromDate.Value.Date);
            if (toDate.HasValue) cmd.Parameters.AddWithValue("@to", toDate.Value.Date);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectReviewsByBusiness(string bnm)
        {
            cmd = new SqlCommand("SELECT * FROM Review WHERE LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) ORDER BY Id DESC", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectReviewById(int id, string bnm)
        {
            cmd = new SqlCommand("SELECT * FROM Review WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void replyToReview(int id, string bnm, string reply)
        {
            cmd = new SqlCommand("UPDATE Review SET Reply=@rpl WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@rpl", reply ?? "");
            cmd.ExecuteNonQuery();
        }

        public void deleteReview(int id, string bnm)
        {
            cmd = new SqlCommand("DELETE FROM Review WHERE Id=@id AND LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet selectNotificationsByBusiness(string bnm)
        {
            cmd = new SqlCommand("SELECT * FROM Notifications WHERE Role='business' AND LTRIM(RTRIM(LOWER(Recipient)))=LTRIM(RTRIM(LOWER(@bnm))) ORDER BY Id DESC", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public int getUnreadNotificationCount(string bnm)
        {
            cmd = new SqlCommand("SELECT COUNT(*) FROM Notifications WHERE IsRead=0 AND Role='business' AND LTRIM(RTRIM(LOWER(Recipient)))=LTRIM(RTRIM(LOWER(@bnm)))", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
