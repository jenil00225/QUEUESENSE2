using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class category_bl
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

        public void insert(string nm, string icon, string cap, string img, string st)
        {
            cmd = new SqlCommand("INSERT INTO Category(CategoryName, Icon, Capacity, Image, Status) VALUES(@nm, @icon, @cap, @img, @st)", con);
            cmd.Parameters.AddWithValue("@nm", nm ?? "");
            cmd.Parameters.AddWithValue("@icon", icon ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Category", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectActive()
        {
            da = new SqlDataAdapter("select * from Category where Status='Active'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            cmd = new SqlCommand("select * from Category where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(int id, string nm, string icon, string cap, string img, string st)
        {
            cmd = new SqlCommand("update Category set CategoryName=@nm, Icon=@icon, Capacity=@cap, Image=@img, Status=@st where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nm", nm ?? "");
            cmd.Parameters.AddWithValue("@icon", icon ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Category where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
