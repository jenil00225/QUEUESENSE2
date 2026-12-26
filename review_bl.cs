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
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string bnm, string unm, string rt, string cmt, string rpl, int? userId = null)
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
        }

        public DataSet select()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Review ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyBusiness(string bnm)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Review WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn) ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@bn", (bnm ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyUser(string unm)
        {
            return selectbyUserOwned(0, unm);
        }

        public DataSet selectbyUserOwned(int userId, string fallbackUserName)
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

        public DataSet selectbyId(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Review WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataRow selectByIdOwned(int id, int userId, string fallbackUserName)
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

        public bool updateOwned(int id, int userId, string fallbackUserName, string bnm, string rt, string cmt)
        {
            if (selectByIdOwned(id, userId, fallbackUserName) == null) return false;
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

        public bool deleteOwned(int id, int userId, string fallbackUserName)
        {
            if (selectByIdOwned(id, userId, fallbackUserName) == null) return false;
            delete(id);
            return true;
        }

        public void update(int id, string bnm, string unm, string rt, string cmt, string rpl)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Review SET BusinessName=@bn, UserName=@un, Rating=@rt, Comment=@cmt, Reply=@rpl WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@bn", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@un", (unm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rt", (rt ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cmt", (cmt ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rpl", (rpl ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Review WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
