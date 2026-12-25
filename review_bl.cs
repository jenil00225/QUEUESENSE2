using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class review_bl
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;

        string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public void insert(string bnm, string unm, string rt, string cmt, string rpl)
        {
            cmd = new SqlCommand("INSERT INTO Review(BusinessName, UserName, Rating, Comment, Reply) VALUES(@bnm, @unm, @rt, @cmt, @rpl)", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@unm", unm ?? "");
            cmd.Parameters.AddWithValue("@rt", rt ?? "");
            cmd.Parameters.AddWithValue("@cmt", cmt ?? "");
            cmd.Parameters.AddWithValue("@rpl", rpl ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Review order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyBusiness(string bnm)
        {
            cmd = new SqlCommand("select * from Review where LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) order by Id desc", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyUser(string unm)
        {
            cmd = new SqlCommand("select * from Review where LTRIM(RTRIM(LOWER(UserName)))=LTRIM(RTRIM(LOWER(@unm))) order by Id desc", con);
            cmd.Parameters.AddWithValue("@unm", unm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            cmd = new SqlCommand("select * from Review where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(int id, string bnm, string unm, string rt, string cmt, string rpl)
        {
            cmd = new SqlCommand("update Review set BusinessName=@bnm, UserName=@unm, Rating=@rt, Comment=@cmt, Reply=@rpl where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@unm", unm ?? "");
            cmd.Parameters.AddWithValue("@rt", rt ?? "");
            cmd.Parameters.AddWithValue("@cmt", cmt ?? "");
            cmd.Parameters.AddWithValue("@rpl", rpl ?? "");
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Review where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
