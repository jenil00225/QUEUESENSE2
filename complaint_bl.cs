using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class complaint_bl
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

        public void insert(string vn, string cmp, string iss, string pri, string st)
        {
            cmd = new SqlCommand(
                "INSERT INTO Complaint(Venue, Complainant, Issue, Priority, Status) VALUES('"
                + vn + "', '" + cmp + "', '" + iss + "', '" + pri + "', '" + st + "')", con);

            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Complaint order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyUser(string cmp)
        {
            string safe = (cmp ?? "").Replace("'", "''");
            da = new SqlDataAdapter("select * from Complaint where LTRIM(RTRIM(LOWER(Complainant)))=LTRIM(RTRIM(LOWER('" + safe + "'))) order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyId(int id)
        {
            da = new SqlDataAdapter("select * from Complaint where Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(int id, string vn, string cmp, string iss, string pri, string st)
        {
            cmd = new SqlCommand("update Complaint set Venue='" + vn + "', Complainant='" + cmp + "', Issue='" + iss + "', Priority='" + pri + "', Status='" + st + "' where Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Complaint where Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }
    }
}
