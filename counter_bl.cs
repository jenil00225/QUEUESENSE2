using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class counter_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string bnm, string cnm, string srv, string stf, string tm, string st)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Counter(BusinessName, CounterName, ServiceName, StaffName, AvgTime, Status, IsActive) " +
                "VALUES(@bnm, @cnm, @srv, @stf, @tm, @st, @act)", con))
            {
                bool active = string.Equals(st, "Active", StringComparison.OrdinalIgnoreCase);
                cmd.Parameters.AddWithValue("@bnm", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cnm", (cnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@srv", (srv ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@stf", (stf ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@tm", (tm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Active" : st.Trim());
                cmd.Parameters.Add("@act", SqlDbType.Bit).Value = active;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet select()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Counter ORDER BY Id DESC", con))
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
                "SELECT * FROM dbo.Counter WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn) ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@bn", (bnm ?? string.Empty).Trim());
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyId(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Counter WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void update(int id, string bnm, string cnm, string srv, string stf, string tm, string st)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Counter SET BusinessName=@bnm, CounterName=@cnm, ServiceName=@srv, StaffName=@stf, AvgTime=@tm, Status=@st WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@bnm", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cnm", (cnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@srv", (srv ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@stf", (stf ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@tm", (tm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", (st ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Counter WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
