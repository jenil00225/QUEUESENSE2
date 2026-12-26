using System;
using System.Data;
using System.Web.UI;

namespace QueueSense
{
    public partial class Index : Page
    {
        category_bl cat;
        business_bl biz;
        queue_bl q;
        protected string HeroBizName = "QueueSense";
        protected string HeroBizCategory = "Live Digital Queues";
        protected int HeroWaitingCount = 0;
        protected int HeroActiveBusinesses = 0;
        protected string HeroLatestToken = "No Tokens";
        protected string HeroLatestStatus = "Ready";

        protected void Page_Load(object sender, EventArgs e)
        {
            var master = this.Master as SiteMaster;
            if (master != null) master.ActivePage = "home";

            if (!IsPostBack)
            {
                filldatalist();
                fillBusiness();
                fillHero();
            }
        }

        void fillHero()
        {
            biz = new business_bl();
            DataSet dsBiz = biz.selectActiveExplore();
            DataTable dtBiz = (dsBiz.Tables.Count > 0) ? dsBiz.Tables[0] : null;
            if (dtBiz != null && dtBiz.Rows.Count > 0)
            {
                HeroActiveBusinesses = dtBiz.Rows.Count;
                HeroBizName = dtBiz.Rows[0]["BusinessName"].ToString();
                HeroBizCategory = dtBiz.Rows[0]["Category"].ToString();
            }

            q = new queue_bl();
            DataSet dsQ = q.selectProductionOnly();
            DataTable dtQ = (dsQ.Tables.Count > 0) ? dsQ.Tables[0] : null;
            if (dtQ == null || dtQ.Rows.Count == 0)
                return;

            DataRow featuredRow = null;
            string role = Session["role"] as string ?? "";
            string uEmail = Session["unm"] as string ?? "";
            bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);

            // Prefer the signed-in non-demo user's own active token so Index matches User Dashboard.
            if (role.Equals("user", StringComparison.OrdinalIgnoreCase) && !isDemo && !string.IsNullOrEmpty(uEmail))
            {
                int uid = Session["uid"] != null ? Convert.ToInt32(Session["uid"]) : 0;
                DataTable dtUserQ = q.selectByUserAccount(uid, uEmail, false, "active");
                if (dtUserQ.Rows.Count > 0)
                {
                    featuredRow = dtUserQ.Rows[0];
                }
            }

            // Otherwise pick the latest active production token, falling back to latest overall.
            if (featuredRow == null)
            {
                foreach (DataRow row in dtQ.Rows)
                {
                    string st = row["Status"].ToString().Trim();
                    if (st.Equals("Serving", StringComparison.OrdinalIgnoreCase) ||
                        st.Equals("Waiting", StringComparison.OrdinalIgnoreCase))
                    {
                        featuredRow = row;
                        break;
                    }
                }
            }
            if (featuredRow == null)
            {
                featuredRow = dtQ.Rows[0];
            }

            HeroLatestToken = featuredRow["TokenNumber"].ToString();
            HeroLatestStatus = featuredRow["Status"].ToString();

            string featuredBiz = featuredRow["BusinessName"].ToString().Trim();
            if (!string.IsNullOrEmpty(featuredBiz))
            {
                HeroBizName = featuredBiz;
                HeroBizCategory = featuredRow["ServiceName"].ToString();
                if (dtBiz != null)
                {
                    foreach (DataRow bRow in dtBiz.Rows)
                    {
                        if (bRow["BusinessName"].ToString().Trim().Equals(featuredBiz, StringComparison.OrdinalIgnoreCase))
                        {
                            HeroBizName = bRow["BusinessName"].ToString();
                            HeroBizCategory = bRow["Category"].ToString();
                            break;
                        }
                    }
                }
            }

            // Count waiting production tokens for the displayed business so metrics match the card header.
            int bizWaiting = 0;
            foreach (DataRow row in dtQ.Rows)
            {
                if (row["Status"].ToString().Trim().Equals("Waiting", StringComparison.OrdinalIgnoreCase) &&
                    row["BusinessName"].ToString().Trim().Equals(HeroBizName.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    bizWaiting++;
                }
            }
            HeroWaitingCount = bizWaiting;
        }

        void filldatalist()
        {
            cat = new category_bl();
            DataList1.DataSource = cat.selectActive();
            DataList1.DataBind();
        }

        protected void DataList1_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "cmd_cid")
            {
                int cid = Convert.ToInt32(e.CommandArgument);
                ViewState["cid"] = cid;
                Response.Redirect("explore.aspx?id=" + ViewState["cid"]);
            }
        }

        void fillBusiness()
        {
            biz = new business_bl();
            rptHomeBusinesses.DataSource = biz.selectActiveExplore();
            rptHomeBusinesses.DataBind();
        }
    }
}
