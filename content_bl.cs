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
            SqlConnection con = new SqlConnection(s);
            con.Open();
            return con;
        }

        public DataSet selectAbout()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM dbo.AboutPage ORDER BY Id ASC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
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
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int existingId = 0;
                using (SqlCommand chk = new SqlCommand("SELECT TOP 1 Id FROM dbo.AboutPage ORDER BY Id ASC", con))
                {
                    object res = chk.ExecuteScalar();
                    if (res != null && res != DBNull.Value) existingId = Convert.ToInt32(res);
                }

                string sql = existingId > 0
                    ? "UPDATE dbo.AboutPage SET BadgeText=@b, Title=@t, Description=@d, Pillar1Title=@p1t, Pillar1Desc=@p1d, Pillar2Title=@p2t, Pillar2Desc=@p2d, Pillar3Title=@p3t, Pillar3Desc=@p3d, ProjectTitle=@pt, ProjectGuide=@pg, Department=@dp, TechStack=@tc WHERE Id=@id"
                    : "INSERT INTO dbo.AboutPage(BadgeText, Title, Description, Pillar1Title, Pillar1Desc, Pillar2Title, Pillar2Desc, Pillar3Title, Pillar3Desc, ProjectTitle, ProjectGuide, Department, TechStack) VALUES(@b,@t,@d,@p1t,@p1d,@p2t,@p2d,@p3t,@p3d,@pt,@pg,@dp,@tc)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (existingId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                    cmd.Parameters.AddWithValue("@b", (badge ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@t", (title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@d", (desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p1t", (p1Title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p1d", (p1Desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p2t", (p2Title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p2d", (p2Desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p3t", (p3Title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@p3d", (p3Desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@pt", (projTitle ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@pg", (projGuide ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@dp", (dept ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@tc", (tech ?? string.Empty).Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet selectHowHeader()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM dbo.HowItWorksPage ORDER BY Id ASC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void updateHowHeader(string badge, string title, string desc, string ctaTitle, string ctaDesc)
        {
            using (SqlConnection con = new SqlConnection(s))
            {
                con.Open();
                int existingId = 0;
                using (SqlCommand chk = new SqlCommand("SELECT TOP 1 Id FROM dbo.HowItWorksPage ORDER BY Id ASC", con))
                {
                    object res = chk.ExecuteScalar();
                    if (res != null && res != DBNull.Value) existingId = Convert.ToInt32(res);
                }

                string sql = existingId > 0
                    ? "UPDATE dbo.HowItWorksPage SET BadgeText=@b, Title=@t, Description=@d, CtaTitle=@ct, CtaDescription=@cd WHERE Id=@id"
                    : "INSERT INTO dbo.HowItWorksPage(BadgeText, Title, Description, CtaTitle, CtaDescription) VALUES(@b,@t,@d,@ct,@cd)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (existingId > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                    cmd.Parameters.AddWithValue("@b", (badge ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@t", (title ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@d", (desc ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@ct", (ctaTitle ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@cd", (ctaDesc ?? string.Empty).Trim());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataSet selectHowSteps()
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.HowItWorksSteps ORDER BY StepNumber ASC, Id ASC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public DataSet selectHowStepById(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.HowItWorksSteps WHERE Id=@id", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public void insertHowStep(int stepNo, string tag, string title, string desc, string color)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO dbo.HowItWorksSteps(StepNumber, TagText, StepTitle, StepDescription, BadgeColor) " +
                "VALUES(@sn, @tg, @st, @sd, @cl)", con))
            {
                cmd.Parameters.Add("@sn", SqlDbType.Int).Value = stepNo;
                cmd.Parameters.AddWithValue("@tg", (tag ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", (title ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@sd", (desc ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cl", string.IsNullOrWhiteSpace(color) ? "blue" : color.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void updateHowStep(int id, int stepNo, string tag, string title, string desc, string color)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.HowItWorksSteps SET StepNumber=@sn, TagText=@tg, StepTitle=@st, StepDescription=@sd, BadgeColor=@cl WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@sn", SqlDbType.Int).Value = stepNo;
                cmd.Parameters.AddWithValue("@tg", (tag ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@st", (title ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@sd", (desc ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@cl", string.IsNullOrWhiteSpace(color) ? "blue" : color.Trim());
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void deleteHowStep(int id)
        {
            using (SqlConnection con = new SqlConnection(s))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.HowItWorksSteps WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
