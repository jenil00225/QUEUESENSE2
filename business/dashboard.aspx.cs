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
        queue_bl q;
        counter_bl cnt;
        crowd_bl crd;
        notification_bl notif;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["unm"] != null)
            {
                emp = new business_bl();
                emp.getcon();
                ds = emp.selectbyEmail(Session["unm"].ToString());
                if (ds.Tables[0].Rows.Count > 0)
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

            q = new queue_bl();
            q.getcon();
            ds = (bnm != "") ? q.selectbyBusiness(bnm) : q.select();

            int waiting = 0;
            int serving = 0;
            int completed = 0;
            string servingToken = "";
            string servingCustomer = "";
            string servingService = "";

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string st = ds.Tables[0].Rows[i]["Status"].ToString();
                    if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase)) waiting++;
                    else if (st.Equals("Serving", StringComparison.OrdinalIgnoreCase))
                    {
                        serving++;
                        if (servingToken == "")
                        {
                            servingToken = ds.Tables[0].Rows[i]["TokenNumber"].ToString();
                            servingCustomer = ds.Tables[0].Rows[i]["CustomerName"].ToString();
                            servingService = ds.Tables[0].Rows[i]["ServiceName"].ToString();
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
                lblNowServingSub.Text = "Open Queue Management to start serving the next token.";
            }
            else
            {
                lblNowServing.Text = "No Active Tokens Yet";
                lblNowServingSub.Text = "Tokens booked for your facility appear automatically in Queue Management.";
            }

            cnt = new counter_bl();
            cnt.getcon();
            DataSet dsCnt = (bnm != "") ? cnt.selectbyBusiness(bnm) : cnt.select();
            lblCounters.Text = (dsCnt.Tables.Count > 0) ? dsCnt.Tables[0].Rows.Count.ToString() : "0";

            crd = new crowd_bl();
            crd.getcon();
            DataSet dsCrd = (bnm != "") ? crd.selectbyBusiness(bnm) : crd.select();
            if (dsCrd.Tables.Count > 0 && dsCrd.Tables[0].Rows.Count > 0)
            {
                lblCrowdLevel.Text = dsCrd.Tables[0].Rows[0]["CrowdLevel"].ToString();
            }
            else
            {
                lblCrowdLevel.Text = "-";
            }

            loadNotifications(bnm);
        }

        void loadNotifications(string bnm)
        {
            notif = new notification_bl();
            notif.getcon();
            DataSet dsN = notif.selectbyRecipient("business", bnm);
            GridViewNotifs.DataSource = dsN;
            GridViewNotifs.DataBind();
            lblUnreadNotifs.Text = notif.getUnreadCount("business", bnm) + " Unread";
        }

        protected void btnMarkAllNotifs_Click(object sender, EventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            notif = new notification_bl();
            notif.getcon();
            notif.markAllRead("business", bnm);
            loadNotifications(bnm);
        }
    }
}
