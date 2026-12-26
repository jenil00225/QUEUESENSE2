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

        user_bl usr;
        DataSet ds;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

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
            usr = new user_bl();
        }

        void fillNotifications()
        {
            startcon();
            string uName = app_security.GetSessionString("name");
            ds = usr.GetUserNotifications(uName);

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

            lblUnread.Text = usr.GetUserUnreadNotificationCount(uName) + " Unread";
        }

        protected void btnMarkAll_Click(object sender, EventArgs e)
        {
            startcon();
            usr.MarkAllUserNotificationsRead(app_security.GetSessionString("name"));
            fillNotifications();
        }

        protected void rptNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            startcon();
            int id = Convert.ToInt32(e.CommandArgument);
            string uName = app_security.GetSessionString("name");
            if (e.CommandName == "cmd_read")
            {
                usr.MarkNotificationReadOwned(id, uName);
            }
            else if (e.CommandName == "cmd_del")
            {
                usr.DeleteNotificationOwned(id, uName);
            }
            fillNotifications();
        }
    }
}
