using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class favorite_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string userEmail, int bizId)
        {
            if (string.IsNullOrWhiteSpace(userEmail) || bizId <= 0) return;
            if (isFavorite(userEmail, bizId)) return;

            using (var con = new SqlConnection(s))
            {
                con.Open();
                // Ensure target business is active before saving as favorite
                using (var chk = new SqlCommand("SELECT COUNT(*) FROM dbo.Business WHERE Id = @BizId AND Status = 'Active'", con))
                {
                    chk.Parameters.Add("@BizId", SqlDbType.Int).Value = bizId;
                    if (Convert.ToInt32(chk.ExecuteScalar()) == 0) return;
                }

                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Favorites(UserEmail, BusinessId) VALUES(@Email, @BizId)", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = userEmail.Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@BizId", SqlDbType.Int).Value = bizId;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool isFavorite(string userEmail, int bizId)
        {
            if (string.IsNullOrWhiteSpace(userEmail) || bizId <= 0) return false;
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Favorites " +
                    "WHERE LTRIM(RTRIM(LOWER(UserEmail))) = LTRIM(RTRIM(LOWER(@Email))) AND BusinessId = @BizId", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = userEmail.Trim();
                    cmd.Parameters.Add("@BizId", SqlDbType.Int).Value = bizId;
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public void toggle(string userEmail, int bizId)
        {
            if (isFavorite(userEmail, bizId))
                delete(userEmail, bizId);
            else
                insert(userEmail, bizId);
        }

        public DataSet selectByUser(string userEmail)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT f.Id AS FavId, b.*, ISNULL(c.Icon, '') AS CatIcon " +
                "FROM dbo.Favorites f " +
                "INNER JOIN dbo.Business b ON f.BusinessId = b.Id " +
                "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE LTRIM(RTRIM(LOWER(f.UserEmail))) = LTRIM(RTRIM(LOWER(@Email))) " +
                "AND b.Status = 'Active' AND c.Status = 'Active' " +
                "ORDER BY f.Id DESC", con))
            {
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public int countByUser(string userEmail)
        {
            if (string.IsNullOrWhiteSpace(userEmail)) return 0;
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Favorites f " +
                    "INNER JOIN dbo.Business b ON f.BusinessId = b.Id " +
                    "INNER JOIN dbo.Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                    "WHERE LTRIM(RTRIM(LOWER(f.UserEmail))) = LTRIM(RTRIM(LOWER(@Email))) " +
                    "AND b.Status = 'Active' AND c.Status = 'Active'", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = userEmail.Trim();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void delete(string userEmail, int bizId)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "DELETE FROM dbo.Favorites " +
                    "WHERE LTRIM(RTRIM(LOWER(UserEmail))) = LTRIM(RTRIM(LOWER(@Email))) AND BusinessId = @BizId", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim();
                    cmd.Parameters.Add("@BizId", SqlDbType.Int).Value = bizId;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void deleteById(int favId)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.Favorites WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = favId;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool deleteByIdForUser(int favId, string userEmail)
        {
            if (favId <= 0 || string.IsNullOrWhiteSpace(userEmail)) return false;
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "DELETE FROM dbo.Favorites " +
                    "WHERE Id = @Id AND LTRIM(RTRIM(LOWER(UserEmail))) = LTRIM(RTRIM(LOWER(@Email)))", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = favId;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = userEmail.Trim();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
