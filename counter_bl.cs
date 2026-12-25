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
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string bnm, string cnm, string srv, string stf, string tm, string st)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Counter(BusinessName, CounterName, ServiceName, StaffName, AvgTime, Status) " +
                    "VALUES(@BizName, @CounterName, @ServiceName, @StaffName, @AvgTime, @Status)", con))
                {
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@CounterName", SqlDbType.NVarChar, 100).Value = (cnm ?? "").Trim();
                    cmd.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 100).Value = (srv ?? "").Trim();
                    cmd.Parameters.Add("@StaffName", SqlDbType.NVarChar, 100).Value = (stf ?? "").Trim();
                    cmd.Parameters.Add("@AvgTime", SqlDbType.NVarChar, 50).Value = (tm ?? "").Trim();
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "Active").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Counter ORDER BY Id DESC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyBusiness(string bnm)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Counter WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName))) ORDER BY Id DESC", con))
            {
                cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public DataSet selectbyId(int id)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Counter WHERE Id = @Id", con))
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

        public void update(int id, string bnm, string cnm, string srv, string stf, string tm, string st)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Counter SET BusinessName = @BizName, CounterName = @CounterName, ServiceName = @ServiceName, " +
                    "StaffName = @StaffName, AvgTime = @AvgTime, Status = @Status WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@CounterName", SqlDbType.NVarChar, 100).Value = (cnm ?? "").Trim();
                    cmd.Parameters.Add("@ServiceName", SqlDbType.NVarChar, 100).Value = (srv ?? "").Trim();
                    cmd.Parameters.Add("@StaffName", SqlDbType.NVarChar, 100).Value = (stf ?? "").Trim();
                    cmd.Parameters.Add("@AvgTime", SqlDbType.NVarChar, 50).Value = (tm ?? "").Trim();
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "Active").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void delete(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.Counter WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
