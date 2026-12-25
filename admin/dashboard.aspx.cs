using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Admin
{
    public partial class Dashboard : Page
    {
        protected global::System.Web.UI.WebControls.Label lblTotalUsers;
        protected global::System.Web.UI.WebControls.Label lblTotalBiz;
        protected global::System.Web.UI.WebControls.Label lblPendingBiz;
        protected global::System.Web.UI.WebControls.Label lblTotalCats;
        protected global::System.Web.UI.WebControls.Label lblTotalTokens;
        protected global::System.Web.UI.WebControls.GridView GridViewQueues;
        protected global::System.Web.UI.WebControls.GridView GridViewBusinesses;
        protected global::System.Web.UI.WebControls.Label lblUnreadNotifs;
        protected global::System.Web.UI.WebControls.GridView GridViewNotifs;

        register_bl regi;
        business_bl biz;
        category_bl cat;
        queue_bl q;
        notification_bl notif;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadDashboard();
            }
        }

        void loadDashboard()
        {
            regi = new register_bl();
            regi.getcon();
            DataSet dsUsers = regi.select();
            lblTotalUsers.Text = dsUsers.Tables[0].Rows.Count.ToString();

            biz = new business_bl();
            biz.getcon();
            DataSet dsBiz = biz.select();
            lblTotalBiz.Text = dsBiz.Tables[0].Rows.Count.ToString();

            int pending = 0;
            for (int i = 0; i < dsBiz.Tables[0].Rows.Count; i++)
            {
                if (dsBiz.Tables[0].Rows[i]["Status"].ToString().Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    pending++;
                }
            }
            lblPendingBiz.Text = pending + " Pending";
            GridViewBusinesses.DataSource = dsBiz;
            GridViewBusinesses.DataBind();

            cat = new category_bl();
            cat.getcon();
            DataSet dsCat = cat.selectActive();
            lblTotalCats.Text = dsCat.Tables[0].Rows.Count.ToString();

            q = new queue_bl();
            q.getcon();
            DataSet dsQ = q.select();
            lblTotalTokens.Text = dsQ.Tables[0].Rows.Count.ToString();
            GridViewQueues.DataSource = dsQ;
            GridViewQueues.DataBind();

            loadNotifications();
        }

        void loadNotifications()
        {
            notif = new notification_bl();
            notif.getcon();
            GridViewNotifs.DataSource = notif.selectbyRecipient("admin", "Superadmin");
            GridViewNotifs.DataBind();
            lblUnreadNotifs.Text = notif.getUnreadCount("admin", "Superadmin") + " Unread";
        }

        protected void btnMarkAllNotifs_Click(object sender, EventArgs e)
        {
            notif = new notification_bl();
            notif.getcon();
            notif.markAllRead("admin", "Superadmin");
            loadNotifications();
        }
    }
}
