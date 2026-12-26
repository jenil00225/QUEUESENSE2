using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Notifications : Page
    {
        protected global::System.Web.UI.WebControls.Label lblUnread;
        protected global::System.Web.UI.WebControls.Label lblMsg;
        protected global::System.Web.UI.WebControls.Repeater rptNotifications;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillNotifications();
            }
        }

        string getUserEmail()
        {
            return Session["unm"] as string ?? "";
        }

        void fillNotifications()
        {
            string uEmail = getUserEmail();
            if (string.IsNullOrEmpty(uEmail))
            {
                Response.Redirect("~/login.aspx", true);
                return;
            }

            var notif = new notification_bl();
            DataSet ds = notif.selectByUserEmail(uEmail);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                rptNotifications.DataSource = ds;
                rptNotifications.DataBind();
                pnlEmpty.Visible = false;
            }
            else
            {
                rptNotifications.DataSource = null;
                rptNotifications.DataBind();
                pnlEmpty.Visible = true;
            }

            int unread = notif.getUnreadCountForUser(uEmail);
            lblUnread.Text = unread + " Unread";
        }

        protected void btnMarkAll_Click(object sender, EventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                lblMsg.Text = "Security verification failed. Please refresh.";
                return;
            }

            var notif = new notification_bl();
            notif.markAllReadForUser(getUserEmail());
            lblMsg.Text = "";
            fillNotifications();
        }

        protected void rptNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                lblMsg.Text = "Security verification failed. Please refresh.";
                return;
            }

            int id;
            if (!int.TryParse(e.CommandArgument.ToString(), out id) || id <= 0)
                return;

            string uEmail = getUserEmail();
            var notif = new notification_bl();
            bool ok = true;
            if (e.CommandName == "cmd_read")
            {
                ok = notif.markReadForUser(id, uEmail);
            }
            else if (e.CommandName == "cmd_del")
            {
                ok = notif.deleteForUser(id, uEmail);
            }

            lblMsg.Text = ok ? "" : "You are not authorized to modify that notification.";
            fillNotifications();
        }
    }
}
