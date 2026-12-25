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
            cmd = new SqlCommand(
                "INSERT INTO Crowd(BusinessName, CurrentOccupancy, MaxCapacity, CrowdLevel, UpdatedTime) VALUES('"
                + bnm + "', '" + occ + "', '" + cap + "', '" + lvl + "', '" + tm + "')", con);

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
            da = new SqlDataAdapter("select * from Crowd where BusinessName='" + bnm + "' order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            da = new SqlDataAdapter("select * from Crowd where Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(int id, string bnm, string occ, string cap, string lvl, string tm)
        {
            cmd = new SqlCommand("update Crowd set BusinessName='" + bnm + "', CurrentOccupancy='" + occ + "', MaxCapacity='" + cap + "', CrowdLevel='" + lvl + "', UpdatedTime='" + tm + "' where Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Crowd where Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }
    }
}
