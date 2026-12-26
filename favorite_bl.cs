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
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string userEmail, int bizId, int? userId = null)
        {
            if (isFavorite(userEmail, bizId)) return;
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

        public bool isFavorite(string userEmail, int bizId)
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

        public void toggle(string userEmail, int bizId, int? userId = null)
        {
            if (isFavorite(userEmail, bizId))
            {
                delete(userEmail, bizId);
            }
            else
            {
                insert(userEmail, bizId, userId);
            }
        }

        public DataSet selectByUser(string userEmail)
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

        public void delete(string userEmail, int bizId)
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

        public void deleteById(int favId)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Favorites WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = favId;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool deleteByIdOwned(int favId, string userEmail)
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
    }
}
