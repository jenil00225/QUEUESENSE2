using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class Explore : Page
    {
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlService;
        protected global::System.Web.UI.WebControls.DropDownList ddlSort;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.Label lblCount;
        protected global::System.Web.UI.WebControls.Panel pnlError;
        protected global::System.Web.UI.WebControls.Label lblError;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;

        protected int SelectedCatId = 0;
        protected string SelectedCategory = "";

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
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
                if (Request.QueryString["q"] != null)
                {
                    txtSearch.Text = Request.QueryString["q"].Trim();
                }
                fillCategories();
                fillServicesFilter();
                if (Request.QueryString["service"] != null && ddlService.Items.FindByValue(Request.QueryString["service"].Trim()) != null)
                {
                    ddlService.SelectedValue = Request.QueryString["service"].Trim();
                }
                fillBusinesses();
            }
            else
            {
                resolveCategoryName();
            }
        }

        void resolveCategoryName()
        {
            if (SelectedCatId > 0 && string.IsNullOrEmpty(SelectedCategory))
            {
                var cat = new category_bl();
                DataSet ds = cat.selectbyId(SelectedCatId);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    SelectedCategory = ds.Tables[0].Rows[0]["CategoryName"].ToString();
                }
            }
        }

        void fillCategories()
        {
            var cat = new category_bl();
            resolveCategoryName();
            DataListCat.DataSource = cat.selectActive();
            DataListCat.DataBind();
        }

        void fillServicesFilter()
        {
            var biz = new business_bl();
            DataTable services = biz.selectActiveServicesByCategory(SelectedCatId, SelectedCategory);

            ddlService.Items.Clear();
            ddlService.Items.Add(new ListItem("All Services", ""));
            foreach (DataRow row in services.Rows)
            {
                string svc = row["ServiceName"].ToString().Trim();
                if (svc != "") ddlService.Items.Add(new ListItem(svc, svc));
            }
        }

        void fillBusinesses()
        {
            pnlError.Visible = false;
            var biz = new business_bl();
            string query = (txtSearch.Text ?? "").Trim();
            string svcFilter = ddlService.SelectedValue ?? "";
            string sortBy = ddlSort.SelectedValue ?? "name";

            DataTable dt = biz.selectActiveExploreFiltered(SelectedCatId, SelectedCategory, query, svcFilter, sortBy);
            dt.Columns.Add("IsFav", typeof(bool));

            string uEmail = Session["unm"] as string ?? "";
            bool isUserLoggedIn = uEmail != "" && string.Equals(Session["role"] as string, "user", StringComparison.OrdinalIgnoreCase);
            var fav = isUserLoggedIn ? new favorite_bl() : null;

            foreach (DataRow row in dt.Rows)
            {
                int bizId = Convert.ToInt32(row["Id"]);
                row["IsFav"] = isUserLoggedIn && fav.isFavorite(uEmail, bizId);
            }

            DataList1.DataSource = dt;
            DataList1.DataBind();
            lblCount.Text = dt.Rows.Count.ToString();
            pnlEmpty.Visible = dt.Rows.Count == 0;
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            fillBusinesses();
        }

        protected void DataListCat_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "cmd_cid")
            {
                int cid;
                if (int.TryParse(e.CommandArgument.ToString(), out cid) && cid > 0)
                {
                    Response.Redirect("explore.aspx?id=" + cid);
                }
            }
        }

        protected void DataList1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                lblError.Text = "Security verification failed. Please refresh the page and try again.";
                pnlError.Visible = true;
                return;
            }

            int bizId;
            if (!int.TryParse(e.CommandArgument.ToString(), out bizId) || bizId <= 0)
                return;

            if (e.CommandName == "cmd_vdl")
            {
                Response.Redirect("business-details.aspx?id=" + bizId);
            }
            else if (e.CommandName == "cmd_fav")
            {
                if (Session["unm"] == null || !string.Equals(Session["role"] as string, "user", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("login.aspx");
                    return;
                }

                var fav = new favorite_bl();
                fav.toggle(Session["unm"].ToString(), bizId);
                fillBusinesses();
            }
        }

        protected string RenderBusinessThumb(object imageObj, object nameObj, object iconObj)
        {
            string img = imageObj != null && imageObj != DBNull.Value ? imageObj.ToString().Trim() : "";
            string name = HttpUtility.HtmlAttributeEncode(nameObj != null ? nameObj.ToString() : "Business");
            string icon = HttpUtility.HtmlEncode(iconObj != null ? iconObj.ToString() : "");

            if (security_email_helper.IsSafeRelativeImagePath(img))
            {
                return "<img src='" + HttpUtility.HtmlAttributeEncode(img) + "' alt='" + name + "' class='w-full h-full object-cover' />";
            }
            return "<span class='text-4xl'>" + icon + "</span>";
        }
    }
}
