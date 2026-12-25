using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class History : Page
    {
        protected global::System.Web.UI.WebControls.GridView GridView1;
        queue_bl q;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillGrid();
            }
        }

        void fillGrid()
        {
            string uName = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
            q = new queue_bl();
            q.getcon();
            if (uName != "")
            {
                GridView1.DataSource = q.selectbyUser(uName);
            }
            else
            {
                GridView1.DataSource = null;
            }
            GridView1.DataBind();
        }
    }
}
