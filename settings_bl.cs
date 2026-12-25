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
            string pnm = (platformName ?? "QueueSense").Replace("'", "''");
            string eml = (supportEmail ?? "admin@queuesense.io").Replace("'", "''");
            string pfx = (tokenPrefix ?? "T-").Replace("'", "''");
            int an = autoNotif ? 1 : 0;
            int ar = allowReg ? 1 : 0;

            DataSet existing = select();
            if (existing.Tables.Count > 0 && existing.Tables[0].Rows.Count > 0)
            {
                int id = Convert.ToInt32(existing.Tables[0].Rows[0]["Id"]);
                cmd = new SqlCommand(
                    "UPDATE Settings SET PlatformName='" + pnm + "', SupportEmail='" + eml + "', LowCrowdMaxPct='" + lowPct +
                    "', ModerateCrowdMaxPct='" + modPct + "', TokenPrefix='" + pfx + "', AutoNotifications=" + an +
                    ", AllowRegistrations=" + ar + ", UpdatedAt=GETDATE() WHERE Id='" + id + "'", con);
            }
            else
            {
                cmd = new SqlCommand(
                    "INSERT INTO Settings(PlatformName, SupportEmail, LowCrowdMaxPct, ModerateCrowdMaxPct, TokenPrefix, AutoNotifications, AllowRegistrations) VALUES('" +
                    pnm + "', '" + eml + "', '" + lowPct + "', '" + modPct + "', '" + pfx + "', " + an + ", " + ar + ")", con);
            }
            cmd.ExecuteNonQuery();
        }

        public void resetDefaults()
        {
            update("QueueSense", "admin@queuesense.io", 50, 80, "T-", true, true);
        }
    }
}
