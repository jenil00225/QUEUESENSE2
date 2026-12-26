using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Favorites : Page
    {
        protected global::System.Web.UI.WebControls.Repeater rptFavorites;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;

        user_bl usr;
        DataSet ds;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillFavorites();
            }
        }

        void fillFavorites()
        {
            usr = new user_bl();
            ds = usr.GetUserFavorites(app_security.GetSessionString("unm"));

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                rptFavorites.DataSource = ds;
                rptFavorites.DataBind();
                pnlEmpty.Visible = false;
            }
            else
            {
                rptFavorites.DataSource = null;
                rptFavorites.DataBind();
                pnlEmpty.Visible = true;
            }
        }

        protected void rptFavorites_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "cmd_remove")
            {
                int favId = Convert.ToInt32(e.CommandArgument);
                usr = new user_bl();
                usr.RemoveFavoriteByIdOwned(favId, app_security.GetSessionString("unm"));
                fillFavorites();
            }
        }
    }
}
