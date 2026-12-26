using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class notification_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string role, string rec, string ttl, string msg, string tp)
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

        public DataSet select()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Notifications ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyRecipient(string role, string rec)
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

        public int getUnreadCount(string role, string rec)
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

        public void markRead(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Notifications SET IsRead=1 WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool markReadOwned(int id, string role, string rec)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Notifications SET IsRead=1 WHERE Id=@id AND LOWER(LTRIM(RTRIM(Role)))=LOWER(@r) AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@r", (role ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rc", (rec ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public void markAllRead(string role, string rec)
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

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Notifications WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool deleteOwned(int id, string role, string rec)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM dbo.Notifications WHERE Id=@id AND LOWER(LTRIM(RTRIM(Role)))=LOWER(@r) AND LOWER(LTRIM(RTRIM(Recipient)))=LOWER(@rc)", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@r", (role ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@rc", (rec ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
