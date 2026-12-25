using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Dashboard : Page
    {
        protected global::System.Web.UI.WebControls.Label lblTopToken;
        protected global::System.Web.UI.WebControls.Label lblUnreadBadge;
        protected global::System.Web.UI.WebControls.Panel pnlDemoNotice;
        protected global::System.Web.UI.WebControls.Label lblActiveToken;
        protected global::System.Web.UI.WebControls.Label lblActiveStatus;
        protected global::System.Web.UI.WebControls.Label lblActiveBiz;
        protected global::System.Web.UI.WebControls.Label lblQueuePos;
        protected global::System.Web.UI.WebControls.Label lblEstWait;
        protected global::System.Web.UI.WebControls.Label lblCompletedCount;
        protected global::System.Web.UI.WebControls.Label lblCancelledCount;
        protected global::System.Web.UI.WebControls.Label lblComplaintCount;
        protected global::System.Web.UI.WebControls.Label lblFavCount;
        protected global::System.Web.UI.WebControls.Label lblUnreadCount;
        protected global::System.Web.UI.WebControls.Label lblProfName;
        protected global::System.Web.UI.WebControls.Label lblProfEmail;
        protected global::System.Web.UI.WebControls.Label lblProfPhone;
        protected global::System.Web.UI.WebControls.Label lblHeroTitle;
        protected global::System.Web.UI.WebControls.Label lblHeroSub;
        protected global::System.Web.UI.WebControls.GridView GridView1;

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadDashboard();
            }
        }

        int getUserId(string email)
        {
            if (Session["uid"] != null)
            {
                int uid;
                if (int.TryParse(Session["uid"].ToString(), out uid) && uid > 0) return uid;
            }
            if (!string.IsNullOrEmpty(email))
            {
                var reg = new register_bl();
                DataSet ds = reg.selectbyEmail(email);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int uid = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"]);
                    Session["uid"] = uid;
                    return uid;
                }
            }
            return 0;
        }

        void loadDashboard()
        {
            string uEmail = Session["unm"] as string ?? "";
            int userId = getUserId(uEmail);
            bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);

            if (userId <= 0 || string.IsNullOrEmpty(uEmail))
            {
                Response.Redirect("~/login.aspx", true);
                return;
            }

            pnlDemoNotice.Visible = isDemo;

            // Load profile summary (never display password)
            var reg = new register_bl();
            DataSet dsProf = reg.selectbyId(userId);
            if (dsProf.Tables.Count > 0 && dsProf.Tables[0].Rows.Count > 0)
            {
                DataRow p = dsProf.Tables[0].Rows[0];
                lblProfName.Text = HttpUtility.HtmlEncode(p["Name"].ToString());
                lblProfEmail.Text = HttpUtility.HtmlEncode(p["Email"].ToString());
                lblProfPhone.Text = HttpUtility.HtmlEncode(p["Phone"].ToString());
            }

            var q = new queue_bl();
            DataTable dt = q.selectByUserAccount(userId, uEmail, isDemo, "all");

            int completed = 0;
            int cancelled = 0;
            DataRow activeRow = null;

            foreach (DataRow row in dt.Rows)
            {
                string st = row["Status"].ToString().Trim();
                if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase) || st.Equals("Serving", StringComparison.OrdinalIgnoreCase))
                {
                    if (activeRow == null) activeRow = row;
                }
                else if (st.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                {
                    completed++;
                }
                else if (st.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    cancelled++;
                }
            }

            // Show up to 10 most recent tokens on the dashboard
            DataTable recent = dt.Clone();
            for (int i = 0; i < Math.Min(10, dt.Rows.Count); i++)
            {
                recent.ImportRow(dt.Rows[i]);
            }
            GridView1.DataSource = recent;
            GridView1.DataBind();

            lblCompletedCount.Text = completed.ToString();
            lblCancelledCount.Text = cancelled.ToString();

            if (activeRow != null)
            {
                string tok = activeRow["TokenNumber"].ToString();
                string bizName = activeRow["BusinessName"].ToString();
                string srv = activeRow["ServiceName"].ToString();
                string st = activeRow["Status"].ToString();
                int pos = Convert.ToInt32(activeRow["QueuePosition"]);
                string eta = activeRow["EstimatedWaitDisplay"].ToString();
                string nowServing = activeRow["NowServingToken"].ToString();
                bool isPaused = activeRow["IsQueuePaused"] != DBNull.Value && Convert.ToBoolean(activeRow["IsQueuePaused"]);

                lblTopToken.Text = "Active: " + tok;
                lblActiveToken.Text = HttpUtility.HtmlEncode(tok);
                lblActiveStatus.Text = HttpUtility.HtmlEncode(isPaused ? "Paused" : st);
                lblActiveBiz.Text = HttpUtility.HtmlEncode(bizName);
                lblQueuePos.Text = st.Equals("Serving", StringComparison.OrdinalIgnoreCase) ? "Now" : (pos > 0 ? ("#" + pos) : "-");
                lblEstWait.Text = HttpUtility.HtmlEncode(eta);
                lblHeroTitle.Text = HttpUtility.HtmlEncode(tok + " — " + bizName);
                lblHeroSub.Text = HttpUtility.HtmlEncode("Service: " + srv + " | Now Serving: " + nowServing + " | Est. Wait: " + eta + (isPaused ? " (Queue paused by staff)" : ""));
            }
            else
            {
                lblTopToken.Text = "No Active Token";
                lblActiveToken.Text = "None";
                lblActiveStatus.Text = "-";
                lblActiveBiz.Text = "No active queue";
                lblQueuePos.Text = "-";
                lblEstWait.Text = "-";
                lblHeroTitle.Text = isDemo ? "Demo accounts cannot join real queues" : "You have no active queues right now";
                lblHeroSub.Text = isDemo
                    ? "This isolated demo account is restricted to sample inspection only."
                    : "Choose an active business from Explore or Book & Track Queue to get a live token.";
            }

            var fav = new favorite_bl();
            lblFavCount.Text = fav.countByUser(uEmail).ToString();

            var notif = new notification_bl();
            int unread = notif.getUnreadCountForUser(uEmail);
            lblUnreadCount.Text = unread.ToString();
            lblUnreadBadge.Text = unread.ToString();

            var cmp = new complaint_bl();
            lblComplaintCount.Text = cmp.countByUserAccount(userId, uEmail).ToString();
        }
    }
}
