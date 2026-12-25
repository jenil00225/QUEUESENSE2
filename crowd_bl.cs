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
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string bnm, string occ, string cap, string lvl, string tm)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Crowd(BusinessName, CurrentOccupancy, MaxCapacity, CrowdLevel, UpdatedTime) " +
                    "VALUES(@BizName, @Occ, @Cap, @Lvl, @Tm)", con))
                {
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@Occ", SqlDbType.NVarChar, 50).Value = (occ ?? "0").Trim();
                    cmd.Parameters.Add("@Cap", SqlDbType.NVarChar, 50).Value = (cap ?? "0").Trim();
                    cmd.Parameters.Add("@Lvl", SqlDbType.NVarChar, 50).Value = (lvl ?? "Low").Trim();
                    cmd.Parameters.Add("@Tm", SqlDbType.NVarChar, 50).Value = (tm ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Crowd ORDER BY Id DESC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectActiveBusinessesOnly()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand(
                "SELECT c.* FROM dbo.Crowd c " +
                "INNER JOIN dbo.Business b ON LTRIM(RTRIM(LOWER(c.BusinessName))) = LTRIM(RTRIM(LOWER(b.BusinessName))) " +
                "WHERE b.Status = 'Active' " +
                "AND c.Id IN (SELECT MAX(Id) FROM dbo.Crowd GROUP BY LTRIM(RTRIM(LOWER(BusinessName)))) " +
                "ORDER BY c.BusinessName ASC", con))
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
                "SELECT * FROM dbo.Crowd WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BizName))) ORDER BY Id DESC", con))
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
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Crowd WHERE Id = @Id", con))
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

        public void update(int id, string bnm, string occ, string cap, string lvl, string tm)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Crowd SET BusinessName = @BizName, CurrentOccupancy = @Occ, MaxCapacity = @Cap, CrowdLevel = @Lvl, UpdatedTime = @Tm " +
                    "WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@BizName", SqlDbType.NVarChar, 150).Value = (bnm ?? "").Trim();
                    cmd.Parameters.Add("@Occ", SqlDbType.NVarChar, 50).Value = (occ ?? "0").Trim();
                    cmd.Parameters.Add("@Cap", SqlDbType.NVarChar, 50).Value = (cap ?? "0").Trim();
                    cmd.Parameters.Add("@Lvl", SqlDbType.NVarChar, 50).Value = (lvl ?? "Low").Trim();
                    cmd.Parameters.Add("@Tm", SqlDbType.NVarChar, 50).Value = (tm ?? "").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void delete(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.Crowd WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
