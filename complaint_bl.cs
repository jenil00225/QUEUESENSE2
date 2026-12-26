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
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string vn, string cmp, string iss, string pri, string st, int? userId = null)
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

        public DataSet select()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Complaint ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyUser(string cmp)
        {
            return selectbyUserOwned(0, cmp);
        }

        public DataSet selectbyUserOwned(int userId, string fallbackComplainant)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM dbo.Complaint " +
                "WHERE (UserId=@uid AND @uid > 0) OR (UserId IS NULL AND LOWER(LTRIM(RTRIM(Complainant)))=LOWER(@cmp)) " +
                "ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.AddWithValue("@cmp", (fallbackComplainant ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyId(int id)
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

        public DataRow selectByIdOwned(int id, int userId, string fallbackComplainant)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 * FROM dbo.Complaint WHERE Id=@id " +
                "AND ((UserId=@uid AND @uid > 0) OR (UserId IS NULL AND LOWER(LTRIM(RTRIM(Complainant)))=LOWER(@cmp)))", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.AddWithValue("@cmp", (fallbackComplainant ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
        }

        public bool updateOwned(int id, int userId, string fallbackComplainant, string vn, string iss, string pri)
        {
            if (selectByIdOwned(id, userId, fallbackComplainant) == null) return false;
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Complaint SET Venue=@vn, Issue=@iss, Priority=@pri WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@vn", (vn ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@iss", (iss ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@pri", (pri ?? string.Empty).Trim());
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool deleteOwned(int id, int userId, string fallbackComplainant)
        {
            if (selectByIdOwned(id, userId, fallbackComplainant) == null) return false;
            delete(id);
            return true;
        }

        public void update(int id, string vn, string cmp, string iss, string pri, string st)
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

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Complaint WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
