using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class BusinessDetails : Page
    {
        protected global::System.Web.UI.WebControls.DataList DataList1;

        business_bl emp;
        favorite_bl fav;
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;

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
            emp.getcon();
        }

        void filldatalist()
        {
            con = emp.getcon();
            int id = 0;
            int.TryParse(Request.QueryString["id"], out id);
            da = new SqlDataAdapter("SELECT b.*, ISNULL(c.Icon, '') AS CatIcon FROM Business b LEFT JOIN Category c ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName)))) WHERE b.Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);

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

        protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "cmd_fav")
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
