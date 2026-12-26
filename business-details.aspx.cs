using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class BusinessDetails : Page
    {
        protected global::System.Web.UI.WebControls.DataList DataList1;

        business_bl emp;
        favorite_bl fav;
        DataSet ds;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var master = this.Master as SiteMaster;
            if (master != null) master.ActivePage = "explore";

            startcon();
            if (!IsPostBack)
            {
                filldatalist();
            }
        }

        void startcon()
        {
            emp = new business_bl();
        }

        void filldatalist()
        {
            int id = 0;
            int.TryParse(Request.QueryString["id"], out id);
            ds = emp.selectDetailsWithIcon(id);

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                dt.Columns.Add("IsFav", typeof(bool));
                string uEmail = app_security.GetSessionString("unm");
                bool isUserLoggedIn = uEmail != "" && app_security.GetSessionString("role").Equals("user", StringComparison.OrdinalIgnoreCase);

                if (isUserLoggedIn)
                {
                    fav = new favorite_bl();
                }

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int bizId = Convert.ToInt32(dt.Rows[i]["Id"]);
                    dt.Rows[i]["IsFav"] = isUserLoggedIn && fav.isFavorite(uEmail, bizId);
                }

                DataList1.DataSource = dt;
                DataList1.DataBind();
            }
        }

        protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "cmd_fav")
            {
                if (Session["unm"] == null || !app_security.GetSessionString("role").Equals("user", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("login.aspx");
                    return;
                }

                int bizId = Convert.ToInt32(e.CommandArgument);
                fav = new favorite_bl();
                int uid = app_security.GetSessionId("uid");
                fav.toggle(app_security.GetSessionString("unm"), bizId, uid > 0 ? (int?)uid : null);
                filldatalist();
            }
        }
    }
}
