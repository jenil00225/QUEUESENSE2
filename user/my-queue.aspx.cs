using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class MyQueue : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlDemoBlock;
        protected global::System.Web.UI.WebControls.Panel pnlBizStatus;
        protected global::System.Web.UI.WebControls.Label lblBizQueueState;
        protected global::System.Web.UI.WebControls.Label lblBizNowServing;
        protected global::System.Web.UI.WebControls.Label lblBizWaiting;
        protected global::System.Web.UI.WebControls.Label lblBizEta;
        protected global::System.Web.UI.WebControls.Panel pnlPausedWarning;
        protected global::System.Web.UI.WebControls.Label lblPausedReason;
        protected global::System.Web.UI.WebControls.LinkButton btnRefresh;

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string uEmail = Session["unm"] as string ?? "";
                int uid = resolveUserId(uEmail);
                if (uid <= 0 || uEmail == "")
                {
                    Response.Redirect("~/login.aspx", true);
                    return;
                }

                bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);
                pnlDemoBlock.Visible = isDemo;
                Button1.Enabled = !isDemo;
                txtcnm.Text = Session["name"] != null ? Session["name"].ToString() : uEmail;

                fillBusiness();
                selectBusinessFromQueryString();
                fillServicesAndStatus();
                selectServiceFromQueryString();
                fillGrid();
            }
        }

        int resolveUserId(string email)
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

        void fillBusiness()
        {
            var biz = new business_bl();
            DataSet ds = biz.selectActiveExplore();
            drpbiz.Items.Clear();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                drpbiz.DataSource = ds;
                drpbiz.DataTextField = "BusinessName";
                drpbiz.DataValueField = "Id";
                drpbiz.DataBind();
            }
            else
            {
                drpbiz.Items.Add(new ListItem("No active businesses available", "0"));
                Button1.Enabled = false;
            }
        }

        void selectBusinessFromQueryString()
        {
            int qsBizId;
            if (Request.QueryString["bizId"] != null && int.TryParse(Request.QueryString["bizId"], out qsBizId))
            {
                ListItem item = drpbiz.Items.FindByValue(qsBizId.ToString());
                if (item != null) drpbiz.SelectedValue = item.Value;
                return;
            }

            string qsBizName = (Request.QueryString["biz"] ?? "").Trim();
            if (!string.IsNullOrEmpty(qsBizName))
            {
                foreach (ListItem item in drpbiz.Items)
                {
                    if (item.Text.Equals(qsBizName, StringComparison.OrdinalIgnoreCase))
                    {
                        drpbiz.SelectedValue = item.Value;
                        break;
                    }
                }
            }
        }

        void selectServiceFromQueryString()
        {
            string qsSrv = (Request.QueryString["srv"] ?? "").Trim();
            if (!string.IsNullOrEmpty(qsSrv))
            {
                foreach (ListItem item in drpsrv.Items)
                {
                    if (item.Value.Equals(qsSrv, StringComparison.OrdinalIgnoreCase))
                    {
                        drpsrv.SelectedValue = item.Value;
                        break;
                    }
                }
            }
        }

        void fillServicesAndStatus()
        {
            drpsrv.Items.Clear();
            pnlBizStatus.Visible = false;
            pnlPausedWarning.Visible = false;

            bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);
            int bizId;
            if (!int.TryParse(drpbiz.SelectedValue, out bizId) || bizId <= 0)
            {
                drpsrv.Items.Add(new ListItem("No service available", ""));
                Button1.Enabled = false;
                return;
            }

            var biz = new business_bl();
            string bizName = drpbiz.SelectedItem != null ? drpbiz.SelectedItem.Text : "";

            // Only real active services offered by this business (no hardcoded fallback)
            DataTable services = biz.getBusinessActiveServices(bizId, bizName);
            foreach (DataRow row in services.Rows)
            {
                string svc = row["ServiceName"].ToString().Trim();
                if (svc != "" && drpsrv.Items.FindByValue(svc) == null)
                {
                    drpsrv.Items.Add(new ListItem(svc, svc));
                }
            }

            bool hasServices = drpsrv.Items.Count > 0;
            if (!hasServices)
            {
                drpsrv.Items.Add(new ListItem("No active services offered", ""));
            }

            DataRow state = biz.getQueueOperationalState(bizId);
            bool isPaused = false;
            if (state != null)
            {
                isPaused = Convert.ToBoolean(state["IsQueuePaused"]);
                string reason = state["QueuePausedReason"].ToString();

                lblBizQueueState.Text = isPaused ? "Paused" : "Open";
                lblBizQueueState.CssClass = isPaused ? "font-bold text-amber-700" : "font-bold text-emerald-700";
                lblBizNowServing.Text = HttpUtility.HtmlEncode(state["NowServingToken"].ToString());
                lblBizWaiting.Text = state["WaitingCount"].ToString();
                lblBizEta.Text = HttpUtility.HtmlEncode(state["EstimatedWaitDisplay"].ToString());
                pnlBizStatus.Visible = true;

                if (isPaused)
                {
                    lblPausedReason.Text = HttpUtility.HtmlEncode("Queue paused by staff: " + (reason != "" ? reason : "New tokens cannot be issued until the queue resumes."));
                    pnlPausedWarning.Visible = true;
                }
            }

            Button1.Enabled = !isDemo && hasServices && !isPaused;
        }

        protected void drpbiz_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            fillServicesAndStatus();
        }

        void fillGrid()
        {
            string uEmail = Session["unm"] as string ?? "";
            int uid = resolveUserId(uEmail);
            bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);

            var q = new queue_bl();
            GridView1.DataSource = q.selectByUserAccount(uid, uEmail, isDemo, "all");
            GridView1.DataBind();

            var crd = new crowd_bl();
            GridViewCrowd.DataSource = crd.selectActiveBusinessesOnly();
            GridViewCrowd.DataBind();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            fillServicesAndStatus();
            fillGrid();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowMsg("Security verification failed. Please refresh the page.", false);
                return;
            }

            if (e.CommandName == "cmd_cancel")
            {
                int tokenId;
                if (!int.TryParse(e.CommandArgument.ToString(), out tokenId) || tokenId <= 0)
                    return;

                string uEmail = Session["unm"] as string ?? "";
                int uid = resolveUserId(uEmail);
                bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);

                var q = new queue_bl();
                string err;
                if (!q.cancelTokenByUser(tokenId, uid, uEmail, isDemo, "Cancelled by customer", out err))
                {
                    ShowMsg(err, false);
                }
                else
                {
                    ShowMsg("Token cancelled successfully. It remains in your visit history.", true);
                }
                fillServicesAndStatus();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowMsg("Security verification failed. Please refresh the page.", false);
                return;
            }

            string uEmail = Session["unm"] as string ?? "";
            int uid = resolveUserId(uEmail);
            string customerName = Session["name"] != null ? Session["name"].ToString() : uEmail;
            bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);

            int bizId;
            if (!int.TryParse(drpbiz.SelectedValue, out bizId) || bizId <= 0)
            {
                ShowMsg("Please select a valid active business.", false);
                return;
            }

            string serviceName = (drpsrv.SelectedValue ?? "").Trim();
            if (string.IsNullOrEmpty(serviceName))
            {
                ShowMsg("Please select an available service.", false);
                return;
            }

            var q = new queue_bl();
            int tokenId;
            string tokenNo;
            string emailNote;
            string err;
            if (!q.createOnlineToken(uid, uEmail, customerName, isDemo, bizId, serviceName, out tokenId, out tokenNo, out emailNote, out err))
            {
                ShowMsg(err, false);
                fillServicesAndStatus();
                fillGrid();
                return;
            }

            Response.Redirect("token-confirmation.aspx?id=" + tokenId + "&created=1", true);
        }

        private void ShowMsg(string message, bool isSuccess)
        {
            lblMsg.Text = HttpUtility.HtmlEncode(message);
            lblMsg.ForeColor = isSuccess ? Color.FromArgb(4, 120, 87) : Color.FromArgb(185, 28, 28);
        }
    }
}
