using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Admin
{
    public partial class Dashboard : Page
    {
        protected global::System.Web.UI.WebControls.Label lblTotalUsers;
        protected global::System.Web.UI.WebControls.Label lblDemoNote;
        protected global::System.Web.UI.WebControls.Label lblTotalBiz;
        protected global::System.Web.UI.WebControls.Label lblPendingBiz;
        protected global::System.Web.UI.WebControls.Label lblTotalCats;
        protected global::System.Web.UI.WebControls.Label lblTotalTokens;
        protected global::System.Web.UI.WebControls.GridView GridViewCategoryPerf;
        protected global::System.Web.UI.WebControls.GridView GridViewQueues;
        protected global::System.Web.UI.WebControls.GridView GridViewBusinesses;
        protected global::System.Web.UI.WebControls.Label lblUnreadNotifs;
        protected global::System.Web.UI.WebControls.GridView GridViewNotifs;

        register_bl regi;
        business_bl biz;
        queue_bl q;
        notification_bl notif;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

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
            DataSet dsStats = regi.GetAdminDashboardStats();
            if (dsStats.Tables.Contains("Summary") && dsStats.Tables["Summary"].Rows.Count > 0)
            {
                DataRow s = dsStats.Tables["Summary"].Rows[0];
                lblTotalUsers.Text = s["GenuineUsers"].ToString();
                lblDemoNote.Text = "Active accounts (" + s["DemoUsers"].ToString() + " inactive excluded)";
                lblTotalBiz.Text = s["TotalBusinesses"].ToString();
                lblPendingBiz.Text = s["PendingBusinesses"].ToString() + " Pending";
                lblTotalCats.Text = s["ActiveCategories"].ToString();
                lblTotalTokens.Text = s["TotalTokens"].ToString();
            }

            if (dsStats.Tables.Contains("CategoryAnalytics"))
            {
                GridViewCategoryPerf.DataSource = dsStats.Tables["CategoryAnalytics"];
                GridViewCategoryPerf.DataBind();
            }

            biz = new business_bl();
            GridViewBusinesses.DataSource = biz.select();
            GridViewBusinesses.DataBind();

            q = new queue_bl();
            GridViewQueues.DataSource = q.select();
            GridViewQueues.DataBind();

            loadNotifications();
        }

        void loadNotifications()
        {
            notif = new notification_bl();
            GridViewNotifs.DataSource = notif.selectbyRecipient("admin", "Superadmin");
            GridViewNotifs.DataBind();
            lblUnreadNotifs.Text = notif.getUnreadCount("admin", "Superadmin") + " Unread";
        }

        protected void btnMarkAllNotifs_Click(object sender, EventArgs e)
        {
            notif = new notification_bl();
            notif.markAllRead("admin", "Superadmin");
            loadNotifications();
        }
    }
}
