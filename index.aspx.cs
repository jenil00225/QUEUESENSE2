using System;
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
            biz.getcon();
            System.Data.DataSet dsBiz = biz.selectActiveExplore();
            if (dsBiz.Tables.Count > 0 && dsBiz.Tables[0].Rows.Count > 0)
            {
                HeroActiveBusinesses = dsBiz.Tables[0].Rows.Count;
                HeroBizName = dsBiz.Tables[0].Rows[0]["BusinessName"].ToString();
                HeroBizCategory = dsBiz.Tables[0].Rows[0]["Category"].ToString();
            }

            q = new queue_bl();
            q.getcon();
            System.Data.DataSet dsQ = q.select();
            if (dsQ.Tables.Count > 0 && dsQ.Tables[0].Rows.Count > 0)
            {
                HeroLatestToken = dsQ.Tables[0].Rows[0]["TokenNumber"].ToString();
                HeroLatestStatus = dsQ.Tables[0].Rows[0]["Status"].ToString();
                for (int i = 0; i < dsQ.Tables[0].Rows.Count; i++)
                {
                    if (dsQ.Tables[0].Rows[i]["Status"].ToString().Equals("Waiting", StringComparison.OrdinalIgnoreCase))
                    {
                        HeroWaitingCount++;
                    }
                }
            }
        }

        void filldatalist()
        {
            cat = new category_bl();
            cat.getcon();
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
            biz.getcon();
            rptHomeBusinesses.DataSource = biz.selectActiveExplore();
            rptHomeBusinesses.DataBind();
        }
    }
}
