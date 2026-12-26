using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace QueueSense.User
{
    public partial class TokenConfirmation : Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadToken();
            }
        }

        void loadToken()
        {
            int tokenId;
            if (!int.TryParse(Request.QueryString["id"], out tokenId) || tokenId <= 0)
            {
                pnlNotFound.Visible = true;
                return;
            }

            string uEmail = Session["unm"] as string ?? "";
            int uid = Session["uid"] != null ? Convert.ToInt32(Session["uid"]) : 0;
            bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);

            var q = new queue_bl();
            DataRow row = q.getTokenDetailsForUser(tokenId, uid, uEmail, isDemo);
            if (row == null)
            {
                pnlNotFound.Visible = true;
                return;
            }

            pnlCreated.Visible = Request.QueryString["created"] == "1";
            pnlDetails.Visible = true;

            lblTokenNumber.Text = HttpUtility.HtmlEncode(row["TokenNumber"].ToString());
            string status = row["Status"].ToString();
            lblStatusBadge.Text = HttpUtility.HtmlEncode(status);
            lblNowServing.Text = HttpUtility.HtmlEncode(row["NowServingToken"].ToString());

            int pos = Convert.ToInt32(row["QueuePosition"]);
            lblPosition.Text = status.Equals("Serving", StringComparison.OrdinalIgnoreCase)
                ? "Now Serving"
                : (pos > 0 ? ("#" + pos) : "-");
            lblEta.Text = HttpUtility.HtmlEncode(row["EstimatedWaitDisplay"].ToString());
            lblSource.Text = HttpUtility.HtmlEncode(row["SourceLabel"].ToString());
            lblBusiness.Text = HttpUtility.HtmlEncode(row["BusinessName"].ToString());
            lblService.Text = HttpUtility.HtmlEncode(row["ServiceName"].ToString());
            lblCustomer.Text = HttpUtility.HtmlEncode(row["CustomerName"].ToString());
            lblJoinedTime.Text = HttpUtility.HtmlEncode(row["JoinedTime"].ToString());

            bool isPaused = row["IsQueuePaused"] != DBNull.Value && Convert.ToBoolean(row["IsQueuePaused"]);
            if (isPaused && status.Equals("Waiting", StringComparison.OrdinalIgnoreCase))
            {
                string reason = row["QueuePausedReason"].ToString();
                lblPaused.Text = HttpUtility.HtmlEncode("Queue is currently paused: " + (reason != "" ? reason : "Please wait for staff to resume service."));
                pnlPaused.Visible = true;
            }
        }
    }
}
