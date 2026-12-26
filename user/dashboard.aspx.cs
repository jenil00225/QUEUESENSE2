using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Dashboard : Page
    {
        protected global::System.Web.UI.WebControls.Label lblTopToken;
        protected global::System.Web.UI.WebControls.Label lblActiveToken;
        protected global::System.Web.UI.WebControls.Label lblActiveStatus;
        protected global::System.Web.UI.WebControls.Label lblActiveBiz;
        protected global::System.Web.UI.WebControls.Label lblWaitingCount;
        protected global::System.Web.UI.WebControls.Label lblCompletedCount;
        protected global::System.Web.UI.WebControls.Label lblComplaintCount;
        protected global::System.Web.UI.WebControls.Label lblHeroTitle;
        protected global::System.Web.UI.WebControls.Label lblHeroSub;
        protected global::System.Web.UI.WebControls.GridView GridView1;

        queue_bl q;
        complaint_bl cmp;
        DataSet ds;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadDashboard();
            }
        }

        void loadDashboard()
        {
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");

            q = new queue_bl();
            ds = q.selectbyUserOwned(uid, uName);

            int waiting = 0;
            int completed = 0;
            string firstActiveToken = "";
            string firstActiveBiz = "";
            string firstActiveStatus = "";
            string firstActiveSrv = "";
            int firstPos = 0;
            int firstWait = 0;

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DataRow r = ds.Tables[0].Rows[i];
                    string st = r["Status"].ToString();
                    if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase) || st.Equals("Serving", StringComparison.OrdinalIgnoreCase))
                    {
                        waiting++;
                        if (firstActiveToken == "")
                        {
                            firstActiveToken = r["TokenNumber"].ToString();
                            firstActiveBiz = r["BusinessName"].ToString();
                            firstActiveStatus = st;
                            firstActiveSrv = r["ServiceName"].ToString();
                            firstPos = r["QueuePosition"] != DBNull.Value ? Convert.ToInt32(r["QueuePosition"]) : 0;
                            firstWait = r["EstWaitMinutes"] != DBNull.Value ? Convert.ToInt32(r["EstWaitMinutes"]) : 0;
                        }
                    }
                    else if (st.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        completed++;
                    }
                }
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }

            lblWaitingCount.Text = waiting.ToString();
            lblCompletedCount.Text = completed.ToString();

            if (firstActiveToken != "")
            {
                lblTopToken.Text = "Token Active: " + Server.HtmlEncode(firstActiveToken);
                lblActiveToken.Text = Server.HtmlEncode(firstActiveToken);
                lblActiveStatus.Text = Server.HtmlEncode(firstActiveStatus);
                lblActiveBiz.Text = Server.HtmlEncode(firstActiveBiz);
                lblHeroTitle.Text = Server.HtmlEncode(firstActiveToken + " — " + firstActiveBiz);
                string posNote = firstPos > 0 ? (" | Position #" + firstPos + " (~" + firstWait + " min wait)") : "";
                lblHeroSub.Text = Server.HtmlEncode("Service: " + firstActiveSrv + " | Status: " + firstActiveStatus + posNote);
            }
            else
            {
                lblTopToken.Text = "No Active Token";
                lblActiveToken.Text = "None";
                lblActiveStatus.Text = "-";
                lblActiveBiz.Text = "No active queue";
                lblHeroTitle.Text = "You have no active queues right now";
                lblHeroSub.Text = "Book a token from Explore or My Live Queue to track your turn in real time.";
            }

            cmp = new complaint_bl();
            DataSet dsCmp = cmp.selectbyUserOwned(uid, uName);
            lblComplaintCount.Text = (dsCmp.Tables.Count > 0) ? dsCmp.Tables[0].Rows.Count.ToString() : "0";
        }
    }
}
