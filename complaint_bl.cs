using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class complaint_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string vn, string cmp, string iss, string pri, string st)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Complaint(Venue, Complainant, Issue, Priority, Status) " +
                    "VALUES(@Venue, @Complainant, @Issue, @Priority, @Status)", con))
                {
                    cmd.Parameters.Add("@Venue", SqlDbType.NVarChar, 150).Value = (vn ?? "").Trim();
                    cmd.Parameters.Add("@Complainant", SqlDbType.NVarChar, 100).Value = (cmp ?? "").Trim();
                    cmd.Parameters.Add("@Issue", SqlDbType.NVarChar, 250).Value = Truncate((iss ?? "").Trim(), 250);
                    cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value = (pri ?? "Medium").Trim();
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "Pending").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void insertForUser(int userId, string userEmail, string venue, string complainant, string issue, string priority)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Complaint(Venue, Complainant, Issue, Priority, Status, UserId, UserEmail, CreatedAt) " +
                    "VALUES(@Venue, @Complainant, @Issue, @Priority, 'Pending', @UserId, @UserEmail, GETDATE())", con))
                {
                    cmd.Parameters.Add("@Venue", SqlDbType.NVarChar, 150).Value = (venue ?? "").Trim();
                    cmd.Parameters.Add("@Complainant", SqlDbType.NVarChar, 100).Value = Truncate((complainant ?? "").Trim(), 100);
                    cmd.Parameters.Add("@Issue", SqlDbType.NVarChar, 250).Value = Truncate((issue ?? "").Trim(), 250);
                    cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value = (priority ?? "Medium").Trim();
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@UserEmail", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Complaint ORDER BY Id DESC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyUser(string cmp)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Complaint WHERE LTRIM(RTRIM(LOWER(Complainant))) = LTRIM(RTRIM(LOWER(@Complainant))) ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@Complainant", SqlDbType.NVarChar, 100).Value = (cmp ?? "").Trim();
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
                "SELECT * FROM dbo.Complaint " +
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

        public int countByUserAccount(int userId, string userEmail)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Complaint " +
                    "WHERE (UserId = @UserId OR (@Email <> '' AND LTRIM(RTRIM(LOWER(UserEmail))) = @Email))", con))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public DataSet selectbyId(int id)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Complaint WHERE Id = @Id", con))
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
                "SELECT TOP 1 * FROM dbo.Complaint " +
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

        public void update(int id, string vn, string cmp, string iss, string pri, string st)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Complaint SET Venue = @Venue, Complainant = @Complainant, Issue = @Issue, Priority = @Priority, Status = @Status " +
                    "WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Venue", SqlDbType.NVarChar, 150).Value = (vn ?? "").Trim();
                    cmd.Parameters.Add("@Complainant", SqlDbType.NVarChar, 100).Value = (cmp ?? "").Trim();
                    cmd.Parameters.Add("@Issue", SqlDbType.NVarChar, 250).Value = Truncate((iss ?? "").Trim(), 250);
                    cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value = (pri ?? "Medium").Trim();
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "Pending").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool updateForUser(int id, int userId, string userEmail, string venue, string issue, string priority)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Complaint SET Venue = @Venue, Issue = @Issue, Priority = @Priority " +
                    "WHERE Id = @Id AND (UserId = @UserId OR (@Email <> '' AND LTRIM(RTRIM(LOWER(UserEmail))) = @Email)) " +
                    "AND LTRIM(RTRIM(LOWER(Status))) = 'pending'", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (userEmail ?? "").Trim().ToLowerInvariant();
                    cmd.Parameters.Add("@Venue", SqlDbType.NVarChar, 150).Value = (venue ?? "").Trim();
                    cmd.Parameters.Add("@Issue", SqlDbType.NVarChar, 250).Value = Truncate((issue ?? "").Trim(), 250);
                    cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value = (priority ?? "Medium").Trim();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public void delete(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.Complaint WHERE Id = @Id", con))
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
                    "DELETE FROM dbo.Complaint " +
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
