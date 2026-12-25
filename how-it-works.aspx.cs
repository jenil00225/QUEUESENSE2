using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class HowItWorks : Page
    {
        protected global::System.Web.UI.WebControls.Label lblBadge;
        protected global::System.Web.UI.WebControls.Label lblTitle;
        protected global::System.Web.UI.WebControls.Label lblDesc;
        protected global::System.Web.UI.WebControls.Label lblCtaTitle;
        protected global::System.Web.UI.WebControls.Label lblCtaDesc;
        protected global::System.Web.UI.WebControls.Repeater rptSteps;

        content_bl cms;

        protected void Page_Load(object sender, EventArgs e)
        {
            var master = this.Master as SiteMaster;
            if (master != null) master.ActivePage = "how-it-works";

            if (!IsPostBack)
            {
                loadHowItWorks();
            }
        }

        void loadHowItWorks()
        {
            cms = new content_bl();
            cms.getcon();

            DataSet dsH = cms.selectHowHeader();
            if (dsH.Tables.Count > 0 && dsH.Tables[0].Rows.Count > 0)
            {
                DataRow r = dsH.Tables[0].Rows[0];
                lblBadge.Text = HttpUtility.HtmlEncode(r["BadgeText"].ToString());
                lblTitle.Text = HttpUtility.HtmlEncode(r["Title"].ToString());
                lblDesc.Text = HttpUtility.HtmlEncode(r["Description"].ToString());
                lblCtaTitle.Text = HttpUtility.HtmlEncode(r["CtaTitle"].ToString());
                lblCtaDesc.Text = HttpUtility.HtmlEncode(r["CtaDescription"].ToString());
            }

            rptSteps.DataSource = cms.selectHowSteps();
            rptSteps.DataBind();
        }

        protected string GetBadgeBgClass(string color)
        {
            string bg = "bg-blue-600";
            if (color == "teal") bg = "bg-teal-600";
            else if (color == "amber") bg = "bg-amber-600";
            else if (color == "emerald") bg = "bg-emerald-600";
            else if (color == "purple") bg = "bg-purple-600";
            return "absolute -left-4 top-0 w-8 h-8 rounded-full " + bg + " text-white flex items-center justify-center font-bold text-sm shadow-sm";
        }

        protected string GetTagTextClass(string color)
        {
            string txt = "text-blue-600";
            if (color == "teal") txt = "text-teal-600";
            else if (color == "amber") txt = "text-amber-600";
            else if (color == "emerald") txt = "text-emerald-600";
            else if (color == "purple") txt = "text-purple-600";
            return "text-xs font-bold uppercase tracking-wider " + txt;
        }
    }
}
