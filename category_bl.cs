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
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string nm, string icon, string cap, string img, string st)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.Category(CategoryName, Icon, Capacity, Image, Status) VALUES(@nm, @ic, @cap, @img, @st)", con))
            {
                cmd.Parameters.AddWithValue("@nm", (nm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@ic", (icon ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cap", (cap ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Active" : st.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataSet select()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Category ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectActive()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Category WHERE Status='Active' ORDER BY CategoryName", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectCategoryPerformance()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT c.Id, c.CategoryName, c.Icon, c.Capacity, c.Status, " +
                "COUNT(DISTINCT b.Id) AS BusinessCount, " +
                "COUNT(q.Id) AS TotalBookings, " +
                "ISNULL(AVG(TRY_CAST(r.Rating AS FLOAT)), 0) AS AvgRating " +
                "FROM dbo.Category c " +
                "LEFT JOIN dbo.Business b ON (b.CatId=c.Id OR LTRIM(RTRIM(LOWER(b.Category)))=LTRIM(RTRIM(LOWER(c.CategoryName)))) " +
                "LEFT JOIN dbo.Queue q ON (q.BusinessId=b.Id OR LTRIM(RTRIM(LOWER(q.BusinessName)))=LTRIM(RTRIM(LOWER(b.BusinessName)))) " +
                "LEFT JOIN dbo.Review r ON (r.BusinessId=b.Id OR LTRIM(RTRIM(LOWER(r.BusinessName)))=LTRIM(RTRIM(LOWER(b.BusinessName)))) " +
                "GROUP BY c.Id, c.CategoryName, c.Icon, c.Capacity, c.Status ORDER BY TotalBookings DESC, c.Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectbyId(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Category WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void update(int id, string nm, string icon, string cap, string img, string st)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.Category SET CategoryName=@nm, Icon=@ic, Capacity=@cap, Image=@img, Status=@st WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@nm", (nm ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@ic", (icon ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cap", (cap ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@img", (img ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", string.IsNullOrWhiteSpace(st) ? "Active" : st.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void delete(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    using (SqlCommand clrBiz = new SqlCommand("UPDATE dbo.Business SET CatId=NULL WHERE CatId=@id", con, tx))
                    {
                        clrBiz.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        clrBiz.ExecuteNonQuery();
                    }
                    using (SqlCommand clrCnt = new SqlCommand("UPDATE dbo.Counter SET CategoryId=NULL WHERE CategoryId=@id", con, tx))
                    {
                        clrCnt.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        clrCnt.ExecuteNonQuery();
                    }
                    using (SqlCommand del = new SqlCommand("DELETE FROM dbo.Category WHERE Id=@id", con, tx))
                    {
                        del.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        del.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }
    }
}
