using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.IO;

namespace QueueSense
{
    public class register_bl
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
        public void insert(string nm, string em, string pn, string pass, string img)
        {
            cmd = new SqlCommand(
                "INSERT INTO Register(Name, Email, Phone, Password, Image) VALUES(@nm, @em, @pn, @pass, @img)", con);
            cmd.Parameters.AddWithValue("@nm", nm ?? "");
            cmd.Parameters.AddWithValue("@em", em ?? "");
            cmd.Parameters.AddWithValue("@pn", pn ?? "");
            cmd.Parameters.AddWithValue("@pass", pass ?? "");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            cmd.ExecuteNonQuery();
        }
        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Register", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet selectbyId(int id)
        {
            cmd = new SqlCommand("select * from Register where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet selectbyEmail(string eml)
        {
            cmd = new SqlCommand("select * from Register where LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml)))", con);
            cmd.Parameters.AddWithValue("@eml", eml ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public void update(int id, string nm, string em, string pn, string pass, string img)
        {
            cmd = new SqlCommand("update Register set Name=@nm, Email=@em, Phone=@pn, Password=@pass, Image=@img where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nm", nm ?? "");
            cmd.Parameters.AddWithValue("@em", em ?? "");
            cmd.Parameters.AddWithValue("@pn", pn ?? "");
            cmd.Parameters.AddWithValue("@pass", pass ?? "");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            cmd.ExecuteNonQuery();
        }
        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Register where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
