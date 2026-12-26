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
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public DataSet select()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT TOP 1 * FROM dbo.Settings ORDER BY Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void update(string platformName, string supportEmail, int lowPct, int modPct, string tokenPrefix, bool autoNotif, bool allowReg)
        {
            string pnm = string.IsNullOrWhiteSpace(platformName) ? "QueueSense" : platformName.Trim();
            string eml = string.IsNullOrWhiteSpace(supportEmail) ? "admin@queuesense.io" : supportEmail.Trim();
            string pfx = string.IsNullOrWhiteSpace(tokenPrefix) ? "T-" : tokenPrefix.Trim();

            using (var con = new SqlConnection(s))
            {
                con.Open();
                object existingId;
                using (var sel = new SqlCommand("SELECT TOP 1 Id FROM dbo.Settings ORDER BY Id ASC", con))
                {
                    existingId = sel.ExecuteScalar();
                }

                if (existingId != null && existingId != DBNull.Value)
                {
                    using (var cmd = new SqlCommand(
                        "UPDATE dbo.Settings SET PlatformName = @Pnm, SupportEmail = @Eml, LowCrowdMaxPct = @Low, " +
                        "ModerateCrowdMaxPct = @Mod, TokenPrefix = @Pfx, AutoNotifications = @An, AllowRegistrations = @Ar, " +
                        "UpdatedAt = GETDATE() WHERE Id = @Id", con))
                    {
                        cmd.Parameters.Add("@Pnm", SqlDbType.NVarChar, 100).Value = pnm;
                        cmd.Parameters.Add("@Eml", SqlDbType.NVarChar, 150).Value = eml;
                        cmd.Parameters.Add("@Low", SqlDbType.Int).Value = lowPct;
                        cmd.Parameters.Add("@Mod", SqlDbType.Int).Value = modPct;
                        cmd.Parameters.Add("@Pfx", SqlDbType.VarChar, 10).Value = pfx;
                        cmd.Parameters.Add("@An", SqlDbType.Bit).Value = autoNotif;
                        cmd.Parameters.Add("@Ar", SqlDbType.Bit).Value = allowReg;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(existingId);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.Settings(PlatformName, SupportEmail, LowCrowdMaxPct, ModerateCrowdMaxPct, TokenPrefix, AutoNotifications, AllowRegistrations) " +
                        "VALUES(@Pnm, @Eml, @Low, @Mod, @Pfx, @An, @Ar)", con))
                    {
                        cmd.Parameters.Add("@Pnm", SqlDbType.NVarChar, 100).Value = pnm;
                        cmd.Parameters.Add("@Eml", SqlDbType.NVarChar, 150).Value = eml;
                        cmd.Parameters.Add("@Low", SqlDbType.Int).Value = lowPct;
                        cmd.Parameters.Add("@Mod", SqlDbType.Int).Value = modPct;
                        cmd.Parameters.Add("@Pfx", SqlDbType.VarChar, 10).Value = pfx;
                        cmd.Parameters.Add("@An", SqlDbType.Bit).Value = autoNotif;
                        cmd.Parameters.Add("@Ar", SqlDbType.Bit).Value = allowReg;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public void resetDefaults()
        {
            update("QueueSense", "admin@queuesense.io", 50, 80, "T-", true, true);
        }
    }
}
