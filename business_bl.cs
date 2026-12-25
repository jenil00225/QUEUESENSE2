using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class business_bl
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

        public void insert(int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string pass, string st, string img)
        {
            cmd = new SqlCommand(
                "INSERT INTO Business(CatId, FullName, Phone, Email, BusinessName, Category, Address, Capacity, OpenTime, CloseTime, Password, Status, Image) " +
                "VALUES(@cid, @fnm, @phn, @eml, @bnm, @cat, @addr, @cap, @optm, @cltm, @pass, @st, @img)", con);
            cmd.Parameters.AddWithValue("@cid", cid);
            cmd.Parameters.AddWithValue("@fnm", fnm ?? "");
            cmd.Parameters.AddWithValue("@phn", phn ?? "");
            cmd.Parameters.AddWithValue("@eml", eml ?? "");
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cat", cat ?? "");
            cmd.Parameters.AddWithValue("@addr", addr ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@optm", optm ?? "");
            cmd.Parameters.AddWithValue("@cltm", cltm ?? "");
            cmd.Parameters.AddWithValue("@pass", pass ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Business", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectActiveExplore()
        {
            da = new SqlDataAdapter("SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM Business b INNER JOIN Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) WHERE b.Status='Active' AND c.Status='Active'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyCategoryId(int cid)
        {
            cmd = new SqlCommand("SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM Business b INNER JOIN Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) WHERE b.Status='Active' AND c.Status='Active' AND c.Id=@cid", con);
            cmd.Parameters.AddWithValue("@cid", cid);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyCategory(string cat)
        {
            cmd = new SqlCommand("SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM Business b INNER JOIN Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) WHERE b.Status='Active' AND c.Status='Active' AND LTRIM(RTRIM(LOWER(c.CategoryName))) = LTRIM(RTRIM(LOWER(@cat)))", con);
            cmd.Parameters.AddWithValue("@cat", cat ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            cmd = new SqlCommand("select * from Business where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyEmail(string eml)
        {
            cmd = new SqlCommand("select * from Business where LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml)))", con);
            cmd.Parameters.AddWithValue("@eml", eml ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(int id, int cid, string fnm, string phn, string eml, string bnm, string cat, string addr, string cap, string optm, string cltm, string pass, string st, string img)
        {
            cmd = new SqlCommand("update Business set CatId=@cid, FullName=@fnm, Phone=@phn, Email=@eml, BusinessName=@bnm, Category=@cat, Address=@addr, Capacity=@cap, OpenTime=@optm, CloseTime=@cltm, Password=@pass, Status=@st, Image=@img where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@cid", cid);
            cmd.Parameters.AddWithValue("@fnm", fnm ?? "");
            cmd.Parameters.AddWithValue("@phn", phn ?? "");
            cmd.Parameters.AddWithValue("@eml", eml ?? "");
            cmd.Parameters.AddWithValue("@bnm", bnm ?? "");
            cmd.Parameters.AddWithValue("@cat", cat ?? "");
            cmd.Parameters.AddWithValue("@addr", addr ?? "");
            cmd.Parameters.AddWithValue("@cap", cap ?? "");
            cmd.Parameters.AddWithValue("@optm", optm ?? "");
            cmd.Parameters.AddWithValue("@cltm", cltm ?? "");
            cmd.Parameters.AddWithValue("@pass", pass ?? "");
            cmd.Parameters.AddWithValue("@st", st ?? "");
            cmd.Parameters.AddWithValue("@img", img ?? "");
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Business where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
