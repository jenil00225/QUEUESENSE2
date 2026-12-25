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
            string b = (badge ?? "").Replace("'", "''");
            string t = (title ?? "").Replace("'", "''");
            string d = (desc ?? "").Replace("'", "''");
            string p1t = (p1Title ?? "").Replace("'", "''");
            string p1d = (p1Desc ?? "").Replace("'", "''");
            string p2t = (p2Title ?? "").Replace("'", "''");
            string p2d = (p2Desc ?? "").Replace("'", "''");
            string p3t = (p3Title ?? "").Replace("'", "''");
            string p3d = (p3Desc ?? "").Replace("'", "''");
            string pt = (projTitle ?? "").Replace("'", "''");
            string pg = (projGuide ?? "").Replace("'", "''");
            string dp = (dept ?? "").Replace("'", "''");
            string tc = (tech ?? "").Replace("'", "''");

            DataSet existing = selectAbout();
            if (existing.Tables.Count > 0 && existing.Tables[0].Rows.Count > 0)
            {
                int id = Convert.ToInt32(existing.Tables[0].Rows[0]["Id"]);
                cmd = new SqlCommand(
                    "UPDATE AboutPage SET BadgeText=N'" + b + "', Title=N'" + t + "', Description=N'" + d +
                    "', Pillar1Title=N'" + p1t + "', Pillar1Desc=N'" + p1d +
                    "', Pillar2Title=N'" + p2t + "', Pillar2Desc=N'" + p2d +
                    "', Pillar3Title=N'" + p3t + "', Pillar3Desc=N'" + p3d +
                    "', ProjectTitle=N'" + pt + "', ProjectGuide=N'" + pg +
                    "', Department=N'" + dp + "', TechStack=N'" + tc + "' WHERE Id='" + id + "'", con);
            }
            else
            {
                cmd = new SqlCommand(
                    "INSERT INTO AboutPage(BadgeText, Title, Description, Pillar1Title, Pillar1Desc, Pillar2Title, Pillar2Desc, Pillar3Title, Pillar3Desc, ProjectTitle, ProjectGuide, Department, TechStack) " +
                    "VALUES(N'" + b + "', N'" + t + "', N'" + d + "', N'" + p1t + "', N'" + p1d + "', N'" + p2t + "', N'" + p2d + "', N'" + p3t + "', N'" + p3d + "', N'" + pt + "', N'" + pg + "', N'" + dp + "', N'" + tc + "')", con);
            }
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
            string b = (badge ?? "").Replace("'", "''");
            string t = (title ?? "").Replace("'", "''");
            string d = (desc ?? "").Replace("'", "''");
            string ct = (ctaTitle ?? "").Replace("'", "''");
            string cd = (ctaDesc ?? "").Replace("'", "''");

            DataSet existing = selectHowHeader();
            if (existing.Tables.Count > 0 && existing.Tables[0].Rows.Count > 0)
            {
                int id = Convert.ToInt32(existing.Tables[0].Rows[0]["Id"]);
                cmd = new SqlCommand(
                    "UPDATE HowItWorksPage SET BadgeText=N'" + b + "', Title=N'" + t + "', Description=N'" + d +
                    "', CtaTitle=N'" + ct + "', CtaDescription=N'" + cd + "' WHERE Id='" + id + "'", con);
            }
            else
            {
                cmd = new SqlCommand(
                    "INSERT INTO HowItWorksPage(BadgeText, Title, Description, CtaTitle, CtaDescription) " +
                    "VALUES(N'" + b + "', N'" + t + "', N'" + d + "', N'" + ct + "', N'" + cd + "')", con);
            }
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
            da = new SqlDataAdapter("select * from HowItWorksSteps where Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public void insertHowStep(int stepNo, string tagText, string title, string desc, string color)
        {
            string tg = (tagText ?? "").Replace("'", "''");
            string t = (title ?? "").Replace("'", "''");
            string d = (desc ?? "").Replace("'", "''");
            string c = (color ?? "blue").Replace("'", "''");
            cmd = new SqlCommand(
                "INSERT INTO HowItWorksSteps(StepNumber, TagText, StepTitle, StepDescription, BadgeColor) VALUES('" +
                stepNo + "', N'" + tg + "', N'" + t + "', N'" + d + "', '" + c + "')", con);
            cmd.ExecuteNonQuery();
        }

        public void updateHowStep(int id, int stepNo, string tagText, string title, string desc, string color)
        {
            string tg = (tagText ?? "").Replace("'", "''");
            string t = (title ?? "").Replace("'", "''");
            string d = (desc ?? "").Replace("'", "''");
            string c = (color ?? "blue").Replace("'", "''");
            cmd = new SqlCommand(
                "UPDATE HowItWorksSteps SET StepNumber='" + stepNo + "', TagText=N'" + tg + "', StepTitle=N'" + t +
                "', StepDescription=N'" + d + "', BadgeColor='" + c + "' WHERE Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }

        public void deleteHowStep(int id)
        {
            cmd = new SqlCommand("DELETE FROM HowItWorksSteps WHERE Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
        }
    }
}
