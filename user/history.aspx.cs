using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class History : Page
    {
        protected global::System.Web.UI.WebControls.GridView GridView1;
        queue_bl q;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillGrid();
            }
        }

        void fillGrid()
        {
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            q = new queue_bl();
            GridView1.DataSource = q.selectbyUserOwned(uid, uName);
            GridView1.DataBind();
        }
    }
}
