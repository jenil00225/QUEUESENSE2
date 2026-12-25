using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class About : Page
    {
        protected global::System.Web.UI.WebControls.Label lblBadge;
        protected global::System.Web.UI.WebControls.Label lblTitle;
        protected global::System.Web.UI.WebControls.Label lblDesc;
        protected global::System.Web.UI.WebControls.Label lblP1Title;
        protected global::System.Web.UI.WebControls.Label lblP1Desc;
        protected global::System.Web.UI.WebControls.Label lblP2Title;
        protected global::System.Web.UI.WebControls.Label lblP2Desc;
        protected global::System.Web.UI.WebControls.Label lblP3Title;
        protected global::System.Web.UI.WebControls.Label lblP3Desc;
        protected global::System.Web.UI.WebControls.Label lblProjTitle;
        protected global::System.Web.UI.WebControls.Label lblProjGuide;
        protected global::System.Web.UI.WebControls.Label lblDepartment;
        protected global::System.Web.UI.WebControls.Label lblTechStack;

        content_bl cms;

        protected void Page_Load(object sender, EventArgs e)
        {
            var master = this.Master as SiteMaster;
            if (master != null) master.ActivePage = "about";

            if (!IsPostBack)
            {
                loadAbout();
            }
        }

        void loadAbout()
        {
            cms = new content_bl();
            cms.getcon();
            DataSet ds = cms.selectAbout();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                lblBadge.Text = HttpUtility.HtmlEncode(r["BadgeText"].ToString());
                lblTitle.Text = HttpUtility.HtmlEncode(r["Title"].ToString());
                lblDesc.Text = HttpUtility.HtmlEncode(r["Description"].ToString());
                lblP1Title.Text = HttpUtility.HtmlEncode(r["Pillar1Title"].ToString());
                lblP1Desc.Text = HttpUtility.HtmlEncode(r["Pillar1Desc"].ToString());
                lblP2Title.Text = HttpUtility.HtmlEncode(r["Pillar2Title"].ToString());
                lblP2Desc.Text = HttpUtility.HtmlEncode(r["Pillar2Desc"].ToString());
                lblP3Title.Text = HttpUtility.HtmlEncode(r["Pillar3Title"].ToString());
                lblP3Desc.Text = HttpUtility.HtmlEncode(r["Pillar3Desc"].ToString());
                lblProjTitle.Text = HttpUtility.HtmlEncode(r["ProjectTitle"].ToString());
                lblProjGuide.Text = HttpUtility.HtmlEncode(r["ProjectGuide"].ToString());
                lblDepartment.Text = HttpUtility.HtmlEncode(r["Department"].ToString());
                lblTechStack.Text = HttpUtility.HtmlEncode(r["TechStack"].ToString());
            }
        }
    }
}
