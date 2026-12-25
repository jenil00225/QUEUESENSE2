using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class counter_bl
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

        public void insert(string bnm, string cnm, string srv, string stf, string tm, string st)
        {
            cmd = new SqlCommand("INSERT INTO Counter(BusinessName, CounterName, ServiceName, StaffName, AvgTime, Status) VALUES(@bnm, @cnm, @srv, @stf, @tm, @st)", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cnm", cnm ?? "");
            cmd.Parameters.AddWithValue("@srv", srv ?? "");
            cmd.Parameters.AddWithValue("@stf", stf ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Counter order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyBusiness(string bnm)
        {
            cmd = new SqlCommand("select * from Counter where LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) order by Id desc", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            cmd = new SqlCommand("select * from Counter where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(int id, string bnm, string cnm, string srv, string stf, string tm, string st)
        {
            cmd = new SqlCommand("update Counter set BusinessName=@bnm, CounterName=@cnm, ServiceName=@srv, StaffName=@stf, AvgTime=@tm, Status=@st where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cnm", cnm ?? "");
            cmd.Parameters.AddWithValue("@srv", srv ?? "");
            cmd.Parameters.AddWithValue("@stf", stf ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Counter where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
