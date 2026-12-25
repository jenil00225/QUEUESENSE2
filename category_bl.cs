using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class category_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string nm, string icon, string cap, string img, string st)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Category(CategoryName, Icon, Capacity, Image, Status) " +
                    "VALUES(@Name, @Icon, @Cap, @Img, @Status)", con))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = (nm ?? "").Trim();
                    cmd.Parameters.Add("@Icon", SqlDbType.NVarChar, 50).Value = (icon ?? "").Trim();
                    cmd.Parameters.Add("@Cap", SqlDbType.NVarChar, 50).Value = (cap ?? "").Trim();
                    cmd.Parameters.Add("@Img", SqlDbType.NVarChar, -1).Value = (img ?? "").Trim();
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = (st ?? "Active").Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Category ORDER BY Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectActive()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Category WHERE Status = 'Active' ORDER BY CategoryName ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyId(int id)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Category WHERE Id = @Id", con))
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

        public void update(int id, string nm, string icon, string cap, string img, string st)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Category SET CategoryName = @Name, Icon = @Icon, Capacity = @Cap, Image = @Img, Status = @Status " +
                    "WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = (nm ?? "").Trim();
                    cmd.Parameters.Add("@Icon", SqlDbType.NVarChar, 50).Value = (icon ?? "").Trim();
                    cmd.Parameters.Add("@Cap", SqlDbType.NVarChar, 50).Value = (cap ?? "").Trim();
                    cmd.Parameters.Add("@Img", SqlDbType.NVarChar, -1).Value = (img ?? "").Trim();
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
                using (var cmd = new SqlCommand("DELETE FROM dbo.Category WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
