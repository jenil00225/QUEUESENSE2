using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class queue_bl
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

        public void insert(string tkn, string cnm, string bnm, string srv, string st, string tm)
        {
            cmd = new SqlCommand("INSERT INTO Queue(TokenNumber, CustomerName, BusinessName, ServiceName, Status, JoinedTime) VALUES(@tkn, @cnm, @bnm, @srv, @st, @tm)", con);
            cmd.Parameters.AddWithValue("@tkn", tkn ?? "");
            cmd.Parameters.AddWithValue("@cnm", cnm ?? "");
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@srv", srv ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Queue order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyBusiness(string bnm)
        {
            cmd = new SqlCommand("select * from Queue where LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) order by Id desc", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyUser(string cnm)
        {
            cmd = new SqlCommand("select * from Queue where LTRIM(RTRIM(LOWER(CustomerName)))=LTRIM(RTRIM(LOWER(@cnm))) order by Id desc", con);
            cmd.Parameters.AddWithValue("@cnm", cnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            cmd = new SqlCommand("select * from Queue where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(int id, string tkn, string cnm, string bnm, string srv, string st, string tm)
        {
            cmd = new SqlCommand("update Queue set TokenNumber=@tkn, CustomerName=@cnm, BusinessName=@bnm, ServiceName=@srv, Status=@st, JoinedTime=@tm where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@tkn", tkn ?? "");
            cmd.Parameters.AddWithValue("@cnm", cnm ?? "");
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@srv", srv ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Queue where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
