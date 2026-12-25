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
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string role, string rec, string ttl, string msg, string tp)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Notifications(Role, Recipient, Title, Message, Type, IsRead) " +
                    "VALUES(@Role, @Recipient, @Title, @Message, @Type, 0)", con))
                {
                    cmd.Parameters.Add("@Role", SqlDbType.VarChar, 20).Value = (role ?? "").Trim();
                    cmd.Parameters.Add("@Recipient", SqlDbType.NVarChar, 150).Value = (rec ?? "").Trim();
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = Truncate((ttl ?? "").Trim(), 150);
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 500).Value = Truncate((msg ?? "").Trim(), 500);
                    cmd.Parameters.Add("@Type", SqlDbType.VarChar, 30).Value = (string.IsNullOrWhiteSpace(tp) ? "info" : tp.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void insertForUser(string userEmail, string displayName, string title, string message, string type)
        {
            string cleanEmail = (userEmail ?? "").Trim().ToLowerInvariant();
            string rec = !string.IsNullOrEmpty(displayName) ? displayName.Trim() : cleanEmail;

            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Notifications(Role, Recipient, UserEmail, Title, Message, Type, IsRead) " +
                    "VALUES('user', @Recipient, @UserEmail, @Title, @Message, @Type, 0)", con))
                {
                    cmd.Parameters.Add("@Recipient", SqlDbType.NVarChar, 150).Value = Truncate(rec, 150);
                    cmd.Parameters.Add("@UserEmail", SqlDbType.NVarChar, 150).Value = string.IsNullOrEmpty(cleanEmail) ? (object)DBNull.Value : cleanEmail;
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = Truncate((title ?? "").Trim(), 150);
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 500).Value = Truncate((message ?? "").Trim(), 500);
                    cmd.Parameters.Add("@Type", SqlDbType.VarChar, 30).Value = string.IsNullOrWhiteSpace(type) ? "info" : type.Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Notifications ORDER BY Id DESC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyRecipient(string role, string rec)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Notifications " +
                "WHERE LTRIM(RTRIM(LOWER(Role))) = LTRIM(RTRIM(LOWER(@Role))) " +
                "AND LTRIM(RTRIM(LOWER(Recipient))) = LTRIM(RTRIM(LOWER(@Recipient))) " +
                "ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@Role", SqlDbType.VarChar, 20).Value = (role ?? "").Trim();
                cmd.Parameters.Add("@Recipient", SqlDbType.NVarChar, 150).Value = (rec ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public DataSet selectByUserEmail(string userEmail)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Notifications " +
                "WHERE LOWER(Role) = 'user' " +
                "AND LTRIM(RTRIM(LOWER(ISNULL(UserEmail, Recipient)))) = LTRIM(RTRIM(LOWER(@Email))) " +
                "ORDER BY Id DESC", con))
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

        public int getUnreadCount(string role, string rec)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Notifications " +
                    "WHERE IsRead = 0 AND LTRIM(RTRIM(LOWER(Role))) = LTRIM(RTRIM(LOWER(@Role))) " +
                    "AND LTRIM(RTRIM(LOWER(Recipient))) = LTRIM(RTRIM(LOWER(@Recipient)))", con))
                {
                    cmd.Parameters.Add("@Role", SqlDbType.VarChar, 20).Value = (role ?? "").Trim();
                    cmd.Parameters.Add("@Recipient", SqlDbType.NVarChar, 150).Value = (rec ?? "").Trim();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int getUnreadCountForUser(string userEmail)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Notifications " +
                    "WHERE IsRead = 0 AND LOWER(Role) = 'user' " +
                    "AND LTRIM(RTRIM(LOWER(ISNULL(UserEmail, Recipient)))) = LTRIM(RTRIM(LOWER(@Email)))", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void markRead(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("UPDATE dbo.Notifications SET IsRead = 1 WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool markReadForUser(int id, string userEmail)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Notifications SET IsRead = 1 " +
                    "WHERE Id = @Id AND LOWER(Role) = 'user' " +
                    "AND LTRIM(RTRIM(LOWER(ISNULL(UserEmail, Recipient)))) = LTRIM(RTRIM(LOWER(@Email)))", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public void markAllRead(string role, string rec)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Notifications SET IsRead = 1 " +
                    "WHERE LTRIM(RTRIM(LOWER(Role))) = LTRIM(RTRIM(LOWER(@Role))) " +
                    "AND LTRIM(RTRIM(LOWER(Recipient))) = LTRIM(RTRIM(LOWER(@Recipient)))", con))
                {
                    cmd.Parameters.Add("@Role", SqlDbType.VarChar, 20).Value = (role ?? "").Trim();
                    cmd.Parameters.Add("@Recipient", SqlDbType.NVarChar, 150).Value = (rec ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void markAllReadForUser(string userEmail)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Notifications SET IsRead = 1 " +
                    "WHERE LOWER(Role) = 'user' " +
                    "AND LTRIM(RTRIM(LOWER(ISNULL(UserEmail, Recipient)))) = LTRIM(RTRIM(LOWER(@Email)))", con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void delete(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.Notifications WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool deleteForUser(int id, string userEmail)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "DELETE FROM dbo.Notifications " +
                    "WHERE Id = @Id AND LOWER(Role) = 'user' " +
                    "AND LTRIM(RTRIM(LOWER(ISNULL(UserEmail, Recipient)))) = LTRIM(RTRIM(LOWER(@Email)))", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim();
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
