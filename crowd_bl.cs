using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class crowd_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string bnm, string occ, string cap, string lvl, string tm)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Crowd(BusinessName, CurrentOccupancy, MaxCapacity, CrowdLevel, UpdatedTime) " +
                "VALUES(@bnm, @occ, @cap, @lvl, @tm)", con))
            {
                cmd.Parameters.AddWithValue("@bnm", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@occ", (occ ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cap", (cap ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@lvl", (lvl ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@tm", (tm ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet select()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Crowd ORDER BY Id DESC", con))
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
                "SELECT * FROM dbo.Crowd WHERE LOWER(LTRIM(RTRIM(BusinessName)))=LOWER(@bn) ORDER BY Id DESC", con))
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Crowd WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void update(int id, string bnm, string occ, string cap, string lvl, string tm)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Crowd SET BusinessName=@bnm, CurrentOccupancy=@occ, MaxCapacity=@cap, CrowdLevel=@lvl, UpdatedTime=@tm WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@bnm", (bnm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@occ", (occ ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cap", (cap ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@lvl", (lvl ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@tm", (tm ?? string.Empty).Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Crowd WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
