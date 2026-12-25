using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace QueueSense
{
    public class settings_bl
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

        public DataSet select()
        {
            da = new SqlDataAdapter("select TOP 1 * from Settings order by Id asc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void update(string platformName, string supportEmail, int lowPct, int modPct, string tokenPrefix, bool autoNotif, bool allowReg)
        {
            string pnm = platformName ?? "QueueSense";
            string eml = supportEmail ?? "admin@queuesense.io";
            string pfx = tokenPrefix ?? "T-";

            DataSet existing = select();
            if (existing.Tables.Count > 0 && existing.Tables[0].Rows.Count > 0)
            {
                int id = Convert.ToInt32(existing.Tables[0].Rows[0]["Id"]);
                cmd = new SqlCommand(
                    "UPDATE Settings SET PlatformName=@pnm, SupportEmail=@eml, LowCrowdMaxPct=@low, " +
                    "ModerateCrowdMaxPct=@mod, TokenPrefix=@pfx, AutoNotifications=@an, " +
                    "AllowRegistrations=@ar, UpdatedAt=GETDATE() WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
            }
            else
            {
                cmd = new SqlCommand(
                    "INSERT INTO Settings(PlatformName, SupportEmail, LowCrowdMaxPct, ModerateCrowdMaxPct, TokenPrefix, AutoNotifications, AllowRegistrations) " +
                    "VALUES(@pnm, @eml, @low, @mod, @pfx, @an, @ar)", con);
            }
            cmd.Parameters.AddWithValue("@pnm", pnm);
            cmd.Parameters.AddWithValue("@eml", eml);
            cmd.Parameters.AddWithValue("@low", lowPct);
            cmd.Parameters.AddWithValue("@mod", modPct);
            cmd.Parameters.AddWithValue("@pfx", pfx);
            cmd.Parameters.AddWithValue("@an", autoNotif);
            cmd.Parameters.AddWithValue("@ar", allowReg);
            cmd.ExecuteNonQuery();
        }

        public void resetDefaults()
        {
            update("QueueSense", "admin@queuesense.io", 50, 80, "T-", true, true);
        }
    }
}
