using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class crowd_bl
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

        public void insert(string bnm, string occ, string cap, string lvl, string tm)
        {
            cmd = new SqlCommand("INSERT INTO Crowd(BusinessName, CurrentOccupancy, MaxCapacity, CrowdLevel, UpdatedTime) VALUES(@bnm, @occ, @cap, @lvl, @tm)", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@occ", occ ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@lvl", lvl ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Crowd order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyBusiness(string bnm)
        {
            cmd = new SqlCommand("select * from Crowd where LTRIM(RTRIM(LOWER(BusinessName)))=LTRIM(RTRIM(LOWER(@bnm))) order by Id desc", con);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            cmd = new SqlCommand("select * from Crowd where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(int id, string bnm, string occ, string cap, string lvl, string tm)
        {
            cmd = new SqlCommand("update Crowd set BusinessName=@bnm, CurrentOccupancy=@occ, MaxCapacity=@cap, CrowdLevel=@lvl, UpdatedTime=@tm where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@occ", occ ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@lvl", lvl ?? "");
            cmd.Parameters.AddWithValue("@tm", tm ?? "");
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Crowd where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
