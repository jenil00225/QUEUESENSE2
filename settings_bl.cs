using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class settings_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public DataSet select()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM dbo.Settings ORDER BY Id ASC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void update(string platformName, string supportEmail, int lowPct, int modPct, string tokenPrefix, bool autoNotif, bool allowReg)
        {
            string pnm = string.IsNullOrWhiteSpace(platformName) ? "QueueSense" : platformName.Trim();
            string eml = string.IsNullOrWhiteSpace(supportEmail) ? "admin@queuesense.io" : supportEmail.Trim();
            string pfx = string.IsNullOrWhiteSpace(tokenPrefix) ? "T-" : tokenPrefix.Trim();

            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int existingId = 0;
                using (SqlCommand chk = new SqlCommand("SELECT TOP 1 Id FROM dbo.Settings ORDER BY Id ASC", con))
                {
                    object res = chk.ExecuteScalar();
                    if (res != null && res != DBNull.Value) existingId = Convert.ToInt32(res);
                }

                string sql = existingId > 0
                    ? "UPDATE dbo.Settings SET PlatformName=@pnm, SupportEmail=@eml, LowCrowdMaxPct=@low, ModerateCrowdMaxPct=@mod, TokenPrefix=@pfx, AutoNotifications=@an, AllowRegistrations=@ar, UpdatedAt=GETDATE() WHERE Id=@id"
                    : "INSERT INTO dbo.Settings(PlatformName, SupportEmail, LowCrowdMaxPct, ModerateCrowdMaxPct, TokenPrefix, AutoNotifications, AllowRegistrations) VALUES(@pnm, @eml, @low, @mod, @pfx, @an, @ar)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (existingId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                    cmd.Parameters.AddWithValue("@pnm", pnm);
                    cmd.Parameters.AddWithValue("@eml", eml);
                    cmd.Parameters.Add("@low", SqlDbType.Int).Value = lowPct;
                    cmd.Parameters.Add("@mod", SqlDbType.Int).Value = modPct;
                    cmd.Parameters.AddWithValue("@pfx", pfx);
                    cmd.Parameters.Add("@an", SqlDbType.Bit).Value = autoNotif;
                    cmd.Parameters.Add("@ar", SqlDbType.Bit).Value = allowReg;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void resetDefaults()
        {
            update("QueueSense", "admin@queuesense.io", 50, 80, "T-", true, true);
        }
    }
}
