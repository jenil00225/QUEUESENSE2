using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class History : Page
    {
        protected global::System.Web.UI.WebControls.GridView GridView1;
        protected string CurrentFilter = "all";

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string f = (Request.QueryString["status"] ?? "all").Trim().ToLowerInvariant();
            if (f == "active" || f == "completed" || f == "cancelled") CurrentFilter = f;
            else CurrentFilter = "all";

            if (!IsPostBack)
            {
                fillGrid();
            }
        }

        void fillGrid()
        {
            string uEmail = Session["unm"] as string ?? "";
            int uid = Session["uid"] != null ? Convert.ToInt32(Session["uid"]) : 0;
            bool isDemo = Session["is_demo"] != null && Convert.ToBoolean(Session["is_demo"]);

            if (uid <= 0 && !string.IsNullOrEmpty(uEmail))
            {
                var reg = new register_bl();
                DataSet ds = reg.selectbyEmail(uEmail);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    uid = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"]);
                    Session["uid"] = uid;
                }
            }

            var q = new queue_bl();
            GridView1.DataSource = q.selectByUserAccount(uid, uEmail, isDemo, CurrentFilter);
            GridView1.DataBind();
        }
    }
}
