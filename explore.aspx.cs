using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class Explore : Page
    {
        category_bl cat;
        business_bl biz;
        favorite_bl fav;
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
                fillcategories();
                filldatalist();
            }
        }

        void fillcategories()
        {
            cat = new category_bl();
            cat.getcon();
            if (SelectedCatId > 0 && SelectedCategory == "")
            {
                ds = cat.selectbyId(SelectedCatId);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    SelectedCategory = ds.Tables[0].Rows[0]["CategoryName"].ToString();
                }
            }
            DataListCat.DataSource = cat.selectActive();
            DataListCat.DataBind();
        }

        void filldatalist()
        {
            biz = new business_bl();
            biz.getcon();
            if (SelectedCatId > 0)
            {
                ds = biz.selectbyCategoryId(SelectedCatId);
            }
            else if (!string.IsNullOrEmpty(SelectedCategory))
            {
                ds = biz.selectbyCategory(SelectedCategory);
            }
            else
            {
                ds = biz.selectActiveExplore();
            }

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                dt.Columns.Add("IsFav", typeof(bool));
                string uEmail = Session["unm"] != null ? Session["unm"].ToString() : "";
                bool isUserLoggedIn = uEmail != "" && Session["role"] != null && Session["role"].ToString().Equals("user", StringComparison.OrdinalIgnoreCase);

                if (isUserLoggedIn)
                {
                    fav = new favorite_bl();
                    fav.getcon();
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
                fav = new favorite_bl();
                fav.getcon();
                fav.toggle(Session["unm"].ToString(), bizId);
                filldatalist();
            }
        }
    }
}
