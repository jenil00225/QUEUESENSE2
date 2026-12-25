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
            cmd = new SqlCommand("INSERT INTO Notifications(Role, Recipient, Title, Message, Type, IsRead) VALUES(@role, @rec, @ttl, @msg, @tp, 0)", con);
            cmd.Parameters.AddWithValue("@role", role ?? "");
            cmd.Parameters.AddWithValue("@rec", rec ?? "");
            cmd.Parameters.AddWithValue("@ttl", ttl ?? "");
            cmd.Parameters.AddWithValue("@msg", msg ?? "");
            cmd.Parameters.AddWithValue("@tp", tp ?? "info");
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
            cmd = new SqlCommand(
                "select * from Notifications where LTRIM(RTRIM(LOWER(Role)))=LTRIM(RTRIM(LOWER(@role))) " +
                "and LTRIM(RTRIM(LOWER(Recipient)))=LTRIM(RTRIM(LOWER(@rec))) order by Id desc", con);
            cmd.Parameters.AddWithValue("@role", role ?? "");
            cmd.Parameters.AddWithValue("@rec", rec ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public int getUnreadCount(string role, string rec)
        {
            cmd = new SqlCommand(
                "select COUNT(*) from Notifications where IsRead=0 and LTRIM(RTRIM(LOWER(Role)))=LTRIM(RTRIM(LOWER(@role))) " +
                "and LTRIM(RTRIM(LOWER(Recipient)))=LTRIM(RTRIM(LOWER(@rec)))", con);
            cmd.Parameters.AddWithValue("@role", role ?? "");
            cmd.Parameters.AddWithValue("@rec", rec ?? "");
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]);
        }

        public void markRead(int id)
        {
            cmd = new SqlCommand("update Notifications set IsRead=1 where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void markAllRead(string role, string rec)
        {
            cmd = new SqlCommand(
                "update Notifications set IsRead=1 where LTRIM(RTRIM(LOWER(Role)))=LTRIM(RTRIM(LOWER(@role))) " +
                "and LTRIM(RTRIM(LOWER(Recipient)))=LTRIM(RTRIM(LOWER(@rec)))", con);
            cmd.Parameters.AddWithValue("@role", role ?? "");
            cmd.Parameters.AddWithValue("@rec", rec ?? "");
            cmd.ExecuteNonQuery();
        }

        public void delete(int id)
        {
            cmd = new SqlCommand("delete from Notifications where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
