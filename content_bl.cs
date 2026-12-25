using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace QueueSense
{
    public class content_bl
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

        public DataSet selectAbout()
        {
            da = new SqlDataAdapter("select TOP 1 * from AboutPage order by Id asc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void updateAbout(
            string badge, string title, string desc,
            string p1Title, string p1Desc,
            string p2Title, string p2Desc,
            string p3Title, string p3Desc,
            string projTitle, string projGuide, string dept, string tech)
        {
            DataSet existing = selectAbout();
            if (existing.Tables.Count > 0 && existing.Tables[0].Rows.Count > 0)
            {
                int id = Convert.ToInt32(existing.Tables[0].Rows[0]["Id"]);
                cmd = new SqlCommand(
                    "UPDATE AboutPage SET BadgeText=@b, Title=@t, Description=@d, " +
                    "Pillar1Title=@p1t, Pillar1Desc=@p1d, Pillar2Title=@p2t, Pillar2Desc=@p2d, " +
                    "Pillar3Title=@p3t, Pillar3Desc=@p3d, ProjectTitle=@pt, ProjectGuide=@pg, " +
                    "Department=@dp, TechStack=@tc WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
            }
            else
            {
                cmd = new SqlCommand(
                    "INSERT INTO AboutPage(BadgeText, Title, Description, Pillar1Title, Pillar1Desc, Pillar2Title, Pillar2Desc, Pillar3Title, Pillar3Desc, ProjectTitle, ProjectGuide, Department, TechStack) " +
                    "VALUES(@b, @t, @d, @p1t, @p1d, @p2t, @p2d, @p3t, @p3d, @pt, @pg, @dp, @tc)", con);
            }
            cmd.Parameters.AddWithValue("@b", badge ?? "");
            cmd.Parameters.AddWithValue("@t", title ?? "");
            cmd.Parameters.AddWithValue("@d", desc ?? "");
            cmd.Parameters.AddWithValue("@p1t", p1Title ?? "");
            cmd.Parameters.AddWithValue("@p1d", p1Desc ?? "");
            cmd.Parameters.AddWithValue("@p2t", p2Title ?? "");
            cmd.Parameters.AddWithValue("@p2d", p2Desc ?? "");
            cmd.Parameters.AddWithValue("@p3t", p3Title ?? "");
            cmd.Parameters.AddWithValue("@p3d", p3Desc ?? "");
            cmd.Parameters.AddWithValue("@pt", projTitle ?? "");
            cmd.Parameters.AddWithValue("@pg", projGuide ?? "");
            cmd.Parameters.AddWithValue("@dp", dept ?? "");
            cmd.Parameters.AddWithValue("@tc", tech ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet selectHowHeader()
        {
            da = new SqlDataAdapter("select TOP 1 * from HowItWorksPage order by Id asc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void updateHowHeader(string badge, string title, string desc, string ctaTitle, string ctaDesc)
        {
            DataSet existing = selectHowHeader();
            if (existing.Tables.Count > 0 && existing.Tables[0].Rows.Count > 0)
            {
                int id = Convert.ToInt32(existing.Tables[0].Rows[0]["Id"]);
                cmd = new SqlCommand(
                    "UPDATE HowItWorksPage SET BadgeText=@b, Title=@t, Description=@d, " +
                    "CtaTitle=@ct, CtaDescription=@cd WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
            }
            else
            {
                cmd = new SqlCommand(
                    "INSERT INTO HowItWorksPage(BadgeText, Title, Description, CtaTitle, CtaDescription) " +
                    "VALUES(@b, @t, @d, @ct, @cd)", con);
            }
            cmd.Parameters.AddWithValue("@b", badge ?? "");
            cmd.Parameters.AddWithValue("@t", title ?? "");
            cmd.Parameters.AddWithValue("@d", desc ?? "");
            cmd.Parameters.AddWithValue("@ct", ctaTitle ?? "");
            cmd.Parameters.AddWithValue("@cd", ctaDesc ?? "");
            cmd.ExecuteNonQuery();
        }

        public DataSet selectHowSteps()
        {
            da = new SqlDataAdapter("select * from HowItWorksSteps order by StepNumber asc, Id asc", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public DataSet selectHowStepById(int id)
        {
            cmd = new SqlCommand("select * from HowItWorksSteps where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void insertHowStep(int stepNo, string tagText, string title, string desc, string color)
        {
            cmd = new SqlCommand("INSERT INTO HowItWorksSteps(StepNumber, TagText, StepTitle, StepDescription, BadgeColor) VALUES(@stepNo, @tg, @t, @d, @c)", con);
            cmd.Parameters.AddWithValue("@stepNo", stepNo);
            cmd.Parameters.AddWithValue("@tg", tagText ?? "");
            cmd.Parameters.AddWithValue("@t", title ?? "");
            cmd.Parameters.AddWithValue("@d", desc ?? "");
            cmd.Parameters.AddWithValue("@c", color ?? "blue");
            cmd.ExecuteNonQuery();
        }

        public void updateHowStep(int id, int stepNo, string tagText, string title, string desc, string color)
        {
            cmd = new SqlCommand("UPDATE HowItWorksSteps SET StepNumber=@stepNo, TagText=@tg, StepTitle=@t, StepDescription=@d, BadgeColor=@c WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@stepNo", stepNo);
            cmd.Parameters.AddWithValue("@tg", tagText ?? "");
            cmd.Parameters.AddWithValue("@t", title ?? "");
            cmd.Parameters.AddWithValue("@d", desc ?? "");
            cmd.Parameters.AddWithValue("@c", color ?? "blue");
            cmd.ExecuteNonQuery();
        }

        public void deleteHowStep(int id)
        {
            cmd = new SqlCommand("DELETE FROM HowItWorksSteps WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
