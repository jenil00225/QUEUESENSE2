using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class review_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string bnm, string unm, string rt, string cmt, string rpl)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Review(BusinessName, UserName, Rating, Comment, Reply) " +
                    "VALUES(@BizName, @UserName, @Rating, @Comment, @Reply)", con))
                {
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = (unm ?? "").Trim();
                    cmd.Parameters.Add("@Rating", SqlDbType.NVarChar, 20).Value = (rt ?? "5").Trim();
                    cmd.Parameters.Add("@Comment", SqlDbType.NVarChar, 300).Value = Truncate((cmt ?? "").Trim(), 300);
                    cmd.Parameters.Add("@Reply", SqlDbType.NVarChar, 300).Value = Truncate((rpl ?? "Pending").Trim(), 300);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void insertForUser(int userId, string userEmail, string bnm, string userName, string rating, string comment)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Review(BusinessName, UserName, Rating, Comment, Reply, UserId, UserEmail, CreatedAt) " +
                    "VALUES(@BizName, @UserName, @Rating, @Comment, 'Pending', @UserId, @UserEmail, GETDATE())", con))
                {
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = Truncate((userName ?? "").Trim(), 100);
                    cmd.Parameters.Add("@Rating", SqlDbType.NVarChar, 20).Value = (rating ?? "5").Trim();
                    cmd.Parameters.Add("@Comment", SqlDbType.NVarChar, 300).Value = Truncate((comment ?? "").Trim(), 300);
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@UserEmail", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Review ORDER BY Id DESC", con))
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
                "SELECT * FROM dbo.Review WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName))) ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public DataSet selectbyUser(string unm)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Review WHERE LTRIM(RTRIM(LOWER(UserName))) = LTRIM(RTRIM(LOWER(@UserName))) ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = (unm ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public DataSet selectByUserAccount(int userId, string userEmail)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Review " +
                "WHERE (UserId = @UserId OR (@Email <> '' AND LTRIM(RTRIM(LOWER(UserEmail))) = @Email)) " +
                "ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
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
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Review WHERE Id = @Id", con))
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

        public DataRow selectByIdForUser(int id, int userId, string userEmail)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Review " +
                "WHERE Id = @Id AND (UserId = @UserId OR (@Email <> '' AND LTRIM(RTRIM(LOWER(UserEmail))) = @Email))", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                }
            }
        }

        public void update(int id, string bnm, string unm, string rt, string cmt, string rpl)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Review SET BusinessName = @BizName, UserName = @UserName, Rating = @Rating, Comment = @Comment, Reply = @Reply " +
                    "WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = (unm ?? "").Trim();
                    cmd.Parameters.Add("@Rating", SqlDbType.NVarChar, 20).Value = (rt ?? "5").Trim();
                    cmd.Parameters.Add("@Comment", SqlDbType.NVarChar, 300).Value = Truncate((cmt ?? "").Trim(), 300);
                    cmd.Parameters.Add("@Reply", SqlDbType.NVarChar, 300).Value = Truncate((rpl ?? "Pending").Trim(), 300);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool updateForUser(int id, int userId, string userEmail, string bnm, string rating, string comment)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Review SET BusinessName = @BizName, Rating = @Rating, Comment = @Comment " +
                    "WHERE Id = @Id AND (UserId = @UserId OR (@Email <> '' AND LTRIM(RTRIM(LOWER(UserEmail))) = @Email))", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@Rating", SqlDbType.NVarChar, 20).Value = (rating ?? "5").Trim();
                    cmd.Parameters.Add("@Comment", SqlDbType.NVarChar, 300).Value = Truncate((comment ?? "").Trim(), 300);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public void delete(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.Review WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool deleteForUser(int id, int userId, string userEmail)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "DELETE FROM dbo.Review " +
                    "WHERE Id = @Id AND (UserId = @UserId OR (@Email <> '' AND LTRIM(RTRIM(LOWER(UserEmail))) = @Email))", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private static string Truncate(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= max ? s : s.Substring(0, max);
        }
    }
}
