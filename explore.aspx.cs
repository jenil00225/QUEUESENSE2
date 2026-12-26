using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class Explore : Page
    {
        user_bl usr;
        DataSet ds;
        protected int SelectedCatId = 0;
        protected string SelectedCategory = "";

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var master = this.Master as SiteMaster;
            if (master != null) master.ActivePage = "explore";

            if (Request.QueryString["id"] != null)
            {
                int.TryParse(Request.QueryString["id"], out SelectedCatId);
            }
            SelectedCategory = (Request.QueryString["category"] ?? "").Trim();

            if (!IsPostBack)
            {
                usr = new user_bl();
                fillcategories();
                filldatalist();
            }
        }

        void fillcategories()
        {
            if (usr == null) usr = new user_bl();
            if (SelectedCatId > 0 && SelectedCategory == "")
            {
                ds = usr.GetCategoryById(SelectedCatId);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    SelectedCategory = ds.Tables[0].Rows[0]["CategoryName"].ToString();
                }
            }
            DataListCat.DataSource = usr.GetActiveCategories();
            DataListCat.DataBind();
        }

        void filldatalist()
        {
            if (usr == null) usr = new user_bl();
            if (SelectedCatId > 0)
            {
                ds = usr.GetBusinessesByCategoryId(SelectedCatId);
            }
            else if (!string.IsNullOrEmpty(SelectedCategory))
            {
                ds = usr.GetBusinessesByCategory(SelectedCategory);
            }
            else
            {
                ds = usr.GetActiveBusinesses();
            }

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                dt.Columns.Add("IsFav", typeof(bool));
                string uEmail = Session["unm"] != null ? Session["unm"].ToString() : "";
                bool isUserLoggedIn = uEmail != "" && Session["role"] != null && Session["role"].ToString().Equals("user", StringComparison.OrdinalIgnoreCase);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int bizId = Convert.ToInt32(dt.Rows[i]["Id"]);
                    dt.Rows[i]["IsFav"] = isUserLoggedIn && usr.IsFavorite(uEmail, bizId);
                }

                DataList1.DataSource = dt;
                DataList1.DataBind();
            }
        }

        protected void DataListCat_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "cmd_cid")
            {
                int cid = Convert.ToInt32(e.CommandArgument);
                ViewState["cid"] = cid;
                Response.Redirect("explore.aspx?id=" + ViewState["cid"]);
            }
        }

        protected void DataList1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "cmd_vdl")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                ViewState["id"] = id;
                Response.Redirect("business-details.aspx?id=" + id);
            }
            else if (e.CommandName == "cmd_fav")
            {
                if (Session["unm"] == null || Session["role"] == null || !Session["role"].ToString().Equals("user", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("login.aspx");
                    return;
                }

                int bizId = Convert.ToInt32(e.CommandArgument);
                usr = new user_bl();
                int uid = app_security.GetSessionId("uid");
                usr.ToggleFavorite(Session["unm"].ToString(), bizId, uid > 0 ? (int?)uid : null);
                filldatalist();
            }
        }
    }
}
