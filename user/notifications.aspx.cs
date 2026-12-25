using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Notifications : Page
    {
        protected global::System.Web.UI.WebControls.Label lblUnread;
        protected global::System.Web.UI.WebControls.Repeater rptNotifications;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;

        notification_bl notif;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillNotifications();
            }
        }

        void startcon()
        {
            notif = new notification_bl();
            notif.getcon();
        }

        string getUserKey()
        {
            return Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
        }

        void fillNotifications()
        {
            startcon();
            string uName = getUserKey();
            ds = notif.selectbyRecipient("user", uName);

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

            int unread = notif.getUnreadCount("user", uName);
            lblUnread.Text = unread + " Unread";
        }

        protected void btnMarkAll_Click(object sender, EventArgs e)
        {
            startcon();
            notif.markAllRead("user", getUserKey());
            fillNotifications();
        }

        protected void rptNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            startcon();
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "cmd_read")
            {
                notif.markRead(id);
            }
            else if (e.CommandName == "cmd_del")
            {
                notif.delete(id);
            }
            fillNotifications();
        }
    }
}
