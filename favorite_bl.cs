using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class favorite_bl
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

        public void insert(string userEmail, int bizId)
        {
            if (!isFavorite(userEmail, bizId))
            {
                cmd = new SqlCommand("INSERT INTO Favorites(UserEmail, BusinessId) VALUES(@eml, @bizId)", con);
                cmd.Parameters.AddWithValue("@eml", userEmail ?? "");
                cmd.Parameters.AddWithValue("@bizId", bizId);
                cmd.ExecuteNonQuery();
            }
        }

        public bool isFavorite(string userEmail, int bizId)
        {
            cmd = new SqlCommand("select COUNT(*) from Favorites where LTRIM(RTRIM(LOWER(UserEmail)))=LTRIM(RTRIM(LOWER(@eml))) and BusinessId=@bizId", con);
            cmd.Parameters.AddWithValue("@eml", userEmail ?? "");
            cmd.Parameters.AddWithValue("@bizId", bizId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0;
        }

        public void toggle(string userEmail, int bizId)
        {
            if (isFavorite(userEmail, bizId))
            {
                delete(userEmail, bizId);
            }
            else
            {
                insert(userEmail, bizId);
            }
        }

        public DataSet selectByUser(string userEmail)
        {
            cmd = new SqlCommand(
                "SELECT f.Id AS FavId, b.*, ISNULL(c.Icon, '') AS CatIcon " +
                "FROM Favorites f " +
                "INNER JOIN Business b ON f.BusinessId = b.Id " +
                "LEFT JOIN Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "WHERE LTRIM(RTRIM(LOWER(f.UserEmail)))=LTRIM(RTRIM(LOWER(@eml))) AND b.Status='Active' " +
                "ORDER BY f.Id DESC", con);
            cmd.Parameters.AddWithValue("@eml", userEmail ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void delete(string userEmail, int bizId)
        {
            cmd = new SqlCommand("delete from Favorites where LTRIM(RTRIM(LOWER(UserEmail)))=LTRIM(RTRIM(LOWER(@eml))) and BusinessId=@bizId", con);
            cmd.Parameters.AddWithValue("@eml", userEmail ?? "");
            cmd.Parameters.AddWithValue("@bizId", bizId);
            cmd.ExecuteNonQuery();
        }

        public void deleteById(int favId)
        {
            cmd = new SqlCommand("delete from Favorites where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", favId);
            cmd.ExecuteNonQuery();
        }
    }
}
