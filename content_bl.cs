using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public class content_bl
    {
        private readonly string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            var con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public DataSet selectAbout()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT TOP 1 * FROM dbo.AboutPage ORDER BY Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void updateAbout(
            string badge, string title, string desc,
            string p1Title, string p1Desc,
            string p2Title, string p2Desc,
            string p3Title, string p3Desc,
            string projTitle, string projGuide, string dept, string tech)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                object existingId;
                using (var sel = new SqlCommand("SELECT TOP 1 Id FROM dbo.AboutPage ORDER BY Id ASC", con))
                {
                    existingId = sel.ExecuteScalar();
                }

                string sql = (existingId != null && existingId != DBNull.Value)
                    ? "UPDATE dbo.AboutPage SET BadgeText=@Badge, Title=@Title, Description=@Desc, " +
                      "Pillar1Title=@P1T, Pillar1Desc=@P1D, Pillar2Title=@P2T, Pillar2Desc=@P2D, " +
                      "Pillar3Title=@P3T, Pillar3Desc=@P3D, ProjectTitle=@PT, ProjectGuide=@PG, " +
                      "Department=@Dept, TechStack=@Tech WHERE Id=@Id"
                    : "INSERT INTO dbo.AboutPage(BadgeText, Title, Description, Pillar1Title, Pillar1Desc, Pillar2Title, Pillar2Desc, Pillar3Title, Pillar3Desc, ProjectTitle, ProjectGuide, Department, TechStack) " +
                      "VALUES(@Badge, @Title, @Desc, @P1T, @P1D, @P2T, @P2D, @P3T, @P3D, @PT, @PG, @Dept, @Tech)";

                using (var cmd = new SqlCommand(sql, con))
                {
                    if (existingId != null && existingId != DBNull.Value)
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(existingId);
                    cmd.Parameters.Add("@Badge", SqlDbType.NVarChar, 200).Value = badge ?? "";
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title ?? "";
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 1000).Value = desc ?? "";
                    cmd.Parameters.Add("@P1T", SqlDbType.NVarChar, 150).Value = p1Title ?? "";
                    cmd.Parameters.Add("@P1D", SqlDbType.NVarChar, 500).Value = p1Desc ?? "";
                    cmd.Parameters.Add("@P2T", SqlDbType.NVarChar, 150).Value = p2Title ?? "";
                    cmd.Parameters.Add("@P2D", SqlDbType.NVarChar, 500).Value = p2Desc ?? "";
                    cmd.Parameters.Add("@P3T", SqlDbType.NVarChar, 150).Value = p3Title ?? "";
                    cmd.Parameters.Add("@P3D", SqlDbType.NVarChar, 500).Value = p3Desc ?? "";
                    cmd.Parameters.Add("@PT", SqlDbType.NVarChar, 150).Value = projTitle ?? "";
                    cmd.Parameters.Add("@PG", SqlDbType.NVarChar, 150).Value = projGuide ?? "";
                    cmd.Parameters.Add("@Dept", SqlDbType.NVarChar, 150).Value = dept ?? "";
                    cmd.Parameters.Add("@Tech", SqlDbType.NVarChar, 150).Value = tech ?? "";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet selectHowHeader()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT TOP 1 * FROM dbo.HowItWorksPage ORDER BY Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void updateHowHeader(string badge, string title, string desc, string ctaTitle, string ctaDesc)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                object existingId;
                using (var sel = new SqlCommand("SELECT TOP 1 Id FROM dbo.HowItWorksPage ORDER BY Id ASC", con))
                {
                    existingId = sel.ExecuteScalar();
                }

                string sql = (existingId != null && existingId != DBNull.Value)
                    ? "UPDATE dbo.HowItWorksPage SET BadgeText=@Badge, Title=@Title, Description=@Desc, CtaTitle=@CtaT, CtaDescription=@CtaD WHERE Id=@Id"
                    : "INSERT INTO dbo.HowItWorksPage(BadgeText, Title, Description, CtaTitle, CtaDescription) VALUES(@Badge, @Title, @Desc, @CtaT, @CtaD)";

                using (var cmd = new SqlCommand(sql, con))
                {
                    if (existingId != null && existingId != DBNull.Value)
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(existingId);
                    cmd.Parameters.Add("@Badge", SqlDbType.NVarChar, 200).Value = badge ?? "";
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title ?? "";
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 1000).Value = desc ?? "";
                    cmd.Parameters.Add("@CtaT", SqlDbType.NVarChar, 200).Value = ctaTitle ?? "";
                    cmd.Parameters.Add("@CtaD", SqlDbType.NVarChar, 500).Value = ctaDesc ?? "";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet selectHowSteps()
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.HowItWorksSteps ORDER BY StepNumber ASC, Id ASC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectHowStepById(int id)
        {
            using (var con = new SqlConnection(s))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.HowItWorksSteps WHERE Id = @Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public void insertHowStep(int stepNo, string tagText, string title, string desc, string color)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.HowItWorksSteps(StepNumber, TagText, StepTitle, StepDescription, BadgeColor) " +
                    "VALUES(@No, @Tag, @Title, @Desc, @Color)", con))
                {
                    cmd.Parameters.Add("@No", SqlDbType.Int).Value = stepNo;
                    cmd.Parameters.Add("@Tag", SqlDbType.NVarChar, 150).Value = tagText ?? "";
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title ?? "";
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 600).Value = desc ?? "";
                    cmd.Parameters.Add("@Color", SqlDbType.VarChar, 30).Value = string.IsNullOrWhiteSpace(color) ? "blue" : color.Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void updateHowStep(int id, int stepNo, string tagText, string title, string desc, string color)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE dbo.HowItWorksSteps SET StepNumber=@No, TagText=@Tag, StepTitle=@Title, StepDescription=@Desc, BadgeColor=@Color WHERE Id=@Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@No", SqlDbType.Int).Value = stepNo;
                    cmd.Parameters.Add("@Tag", SqlDbType.NVarChar, 150).Value = tagText ?? "";
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title ?? "";
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 600).Value = desc ?? "";
                    cmd.Parameters.Add("@Color", SqlDbType.VarChar, 30).Value = string.IsNullOrWhiteSpace(color) ? "blue" : color.Trim();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void deleteHowStep(int id)
        {
            using (var con = new SqlConnection(s))
            {
                con.Open();
                using (var cmd = new SqlCommand("DELETE FROM dbo.HowItWorksSteps WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
