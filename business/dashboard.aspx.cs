using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class Dashboard : Page
    {
        protected global::System.Web.UI.WebControls.Label lblWaiting;
        protected global::System.Web.UI.WebControls.Label lblCrowdLevel;
        protected global::System.Web.UI.WebControls.Label lblServing;
        protected global::System.Web.UI.WebControls.Label lblCompleted;
        protected global::System.Web.UI.WebControls.Label lblCounters;
        protected global::System.Web.UI.WebControls.Label lblNowServing;
        protected global::System.Web.UI.WebControls.Label lblNowServingSub;
        protected global::System.Web.UI.WebControls.GridView GridView1;
        protected global::System.Web.UI.WebControls.Label lblUnreadNotifs;
        protected global::System.Web.UI.WebControls.GridView GridViewNotifs;

        business_bl emp;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["role"] == null || Session["role"].ToString() != "business")
            {
                Response.Redirect("~/login.aspx");
                return;
            }
            if (Session["unm"] != null)
            {
                emp = new business_bl();
                emp.getcon();
                ds = emp.selectbyEmail(Session["unm"].ToString());
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Session["name"] = ds.Tables[0].Rows[0]["BusinessName"].ToString();
                    Session["cat"] = ds.Tables[0].Rows[0]["Category"].ToString();
                }
            }

            if (!IsPostBack)
            {
                loadDashboard();
            }
        }

        void loadDashboard()
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            emp = new business_bl();
            emp.getcon();

            ds = emp.selectQueueByBusiness(bnm);
            int waiting = 0, serving = 0, completed = 0;
            string servingToken = "", servingCustomer = "", servingService = "";

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();

                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    string st = r["Status"].ToString();
                    if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase)) waiting++;
                    else if (st.Equals("Serving", StringComparison.OrdinalIgnoreCase))
                    {
                        serving++;
                        if (servingToken == "")
                        {
                            servingToken = r["TokenNumber"].ToString();
                            servingCustomer = r["CustomerName"].ToString();
                            servingService = r["ServiceName"].ToString();
                        }
                    }
                    else if (st.Equals("Completed", StringComparison.OrdinalIgnoreCase)) completed++;
                }
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }

            lblWaiting.Text = waiting.ToString();
            lblServing.Text = serving.ToString();
            lblCompleted.Text = completed.ToString();

            if (servingToken != "")
            {
                lblNowServing.Text = "Now Serving Token " + servingToken;
                lblNowServingSub.Text = "Customer: " + servingCustomer + " | Service: " + servingService;
            }
            else if (waiting > 0)
            {
                lblNowServing.Text = waiting + " Token(s) Waiting";
                lblNowServingSub.Text = "Open Queue Desk to call the next customer.";
            }
            else
            {
                lblNowServing.Text = "No Active Tokens Yet";
                lblNowServingSub.Text = "Online and walk-in tokens appear automatically in Queue Desk.";
            }

            DataSet dsCnt = emp.selectCountersByBusiness(bnm);
            lblCounters.Text = (dsCnt.Tables.Count > 0) ? dsCnt.Tables[0].Rows.Count.ToString() : "0";

            DataSet dsCrd = emp.selectCrowdByBusiness(bnm);
            lblCrowdLevel.Text = (dsCrd.Tables.Count > 0 && dsCrd.Tables[0].Rows.Count > 0)
                ? dsCrd.Tables[0].Rows[0]["CrowdLevel"].ToString()
                : "-";

            loadNotifications(bnm);
        }

        void loadNotifications(string bnm)
        {
            try
            {
                int unread = emp.getUnreadNotificationCount(bnm);
                if (lblUnreadNotifs != null)
                {
                    lblUnreadNotifs.Text = unread > 0 ? unread + " Unread" : "All Caught Up";
                }
                if (GridViewNotifs != null)
                {
                    GridViewNotifs.DataSource = emp.selectNotificationsByBusiness(bnm);
                    GridViewNotifs.DataBind();
                }
            }
            catch { }
        }
    }
}
