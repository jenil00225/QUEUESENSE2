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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadDashboard();
            }
        }

        void loadDashboard()
        {
            string uName = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");

            q = new queue_bl();
            q.getcon();
            ds = (uName != "") ? q.selectbyUser(uName) : new DataSet();

            int waiting = 0;
            int completed = 0;
            string firstActiveToken = "";
            string firstActiveBiz = "";
            string firstActiveStatus = "";
            string firstActiveSrv = "";

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string st = ds.Tables[0].Rows[i]["Status"].ToString();
                    if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase) || st.Equals("Serving", StringComparison.OrdinalIgnoreCase))
                    {
                        waiting++;
                        if (firstActiveToken == "")
                        {
                            firstActiveToken = ds.Tables[0].Rows[i]["TokenNumber"].ToString();
                            firstActiveBiz = ds.Tables[0].Rows[i]["BusinessName"].ToString();
                            firstActiveStatus = st;
                            firstActiveSrv = ds.Tables[0].Rows[i]["ServiceName"].ToString();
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
                lblTopToken.Text = "Token Active: " + firstActiveToken;
                lblActiveToken.Text = firstActiveToken;
                lblActiveStatus.Text = firstActiveStatus;
                lblActiveBiz.Text = firstActiveBiz;
                lblHeroTitle.Text = firstActiveToken + " — " + firstActiveBiz;
                lblHeroSub.Text = "Service: " + firstActiveSrv + " | Status: " + firstActiveStatus;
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
            cmp.getcon();
            DataSet dsCmp = (uName != "") ? cmp.selectbyUser(uName) : new DataSet();
            lblComplaintCount.Text = (dsCmp.Tables.Count > 0) ? dsCmp.Tables[0].Rows.Count.ToString() : "0";
        }
    }
}
