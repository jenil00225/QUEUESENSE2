using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace QueueSense
{
    public class notification_bl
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

        public void insert(string role, string rec, string ttl, string msg, string tp)
        {
            string r = (role ?? "").Replace("'", "''");
            string rc = (rec ?? "").Replace("'", "''");
            string t = (ttl ?? "").Replace("'", "''");
            string m = (msg ?? "").Replace("'", "''");
            string p = (tp ?? "info").Replace("'", "''");

            cmd = new SqlCommand(
                "INSERT INTO Notifications(Role, Recipient, Title, Message, Type, IsRead) VALUES('"
                + r + "', '" + rc + "', '" + t + "', '" + m + "', '" + p + "', 0)", con);
            cmd.ExecuteNonQuery();
        }

        public DataSet select()
        {
            da = new SqlDataAdapter("select * from Notifications order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectbyRecipient(string role, string rec)
        {
            string r = (role ?? "").Replace("'", "''");
            string rc = (rec ?? "").Replace("'", "''");
            da = new SqlDataAdapter(
                "select * from Notifications where LTRIM(RTRIM(LOWER(Role)))=LTRIM(RTRIM(LOWER('" + r + "'))) " +
                "and LTRIM(RTRIM(LOWER(Recipient)))=LTRIM(RTRIM(LOWER('" + rc + "'))) order by Id desc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public int getUnreadCount(string role, string rec)
        {
            string r = (role ?? "").Replace("'", "''");
            string rc = (rec ?? "").Replace("'", "''");
            da = new SqlDataAdapter(
                "select COUNT(*) from Notifications where IsRead=0 and LTRIM(RTRIM(LOWER(Role)))=LTRIM(RTRIM(LOWER('" + r + "'))) " +
                "and LTRIM(RTRIM(LOWER(Recipient)))=LTRIM(RTRIM(LOWER('" + rc + "')))", con);
            ds = new DataSet();
            da.Fill(ds);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]);
        }

        public void markRead(int id)
        {
            cmd = new SqlCommand("update Notifications set IsRead=1 where Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }

        public void markAllRead(string role, string rec)
        {
            string r = (role ?? "").Replace("'", "''");
            string rc = (rec ?? "").Replace("'", "''");
            cmd = new SqlCommand(
                "update Notifications set IsRead=1 where LTRIM(RTRIM(LOWER(Role)))=LTRIM(RTRIM(LOWER('" + r + "'))) " +
                "and LTRIM(RTRIM(LOWER(Recipient)))=LTRIM(RTRIM(LOWER('" + rc + "')))", con);
            cmd.ExecuteNonQuery();
        }
        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Notifications where Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }
    }
}
