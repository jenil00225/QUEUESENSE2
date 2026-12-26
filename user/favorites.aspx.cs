using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Favorites : Page
    {
        protected global::System.Web.UI.WebControls.Label lblMsg;
        protected global::System.Web.UI.WebControls.Repeater rptFavorites;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillFavorites();
            }
        }

        string getUserEmail()
        {
            return Session["unm"] as string ?? "";
        }

        void fillFavorites()
        {
            string email = getUserEmail();
            if (string.IsNullOrEmpty(email))
            {
                Response.Redirect("~/login.aspx", true);
                return;
            }

            var fav = new favorite_bl();
            DataSet ds = fav.selectByUser(email);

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
            if (!security_email_helper.ValidateCsrf(this))
            {
                lblMsg.Text = "Security verification failed. Please refresh.";
                return;
            }

            if (e.CommandName == "cmd_remove")
            {
                int favId;
                if (!int.TryParse(e.CommandArgument.ToString(), out favId) || favId <= 0)
                    return;

                var fav = new favorite_bl();
                bool ok = fav.deleteByIdForUser(favId, getUserEmail());
                lblMsg.Text = ok ? "" : "You are not authorized to remove that saved venue.";
                fillFavorites();
            }
        }

        protected string RenderThumb(object imageObj, object nameObj, object iconObj)
        {
            string img = imageObj != null && imageObj != DBNull.Value ? imageObj.ToString().Trim() : "";
            string name = HttpUtility.HtmlAttributeEncode(nameObj != null ? nameObj.ToString() : "Business");
            string icon = HttpUtility.HtmlEncode(iconObj != null ? iconObj.ToString() : "");
            if (security_email_helper.IsSafeRelativeImagePath(img))
            {
                return "<img src='../" + HttpUtility.HtmlAttributeEncode(img) + "' alt='" + name + "' class='w-full h-full object-cover' />";
            }
            return "<span class='text-4xl'>" + icon + "</span>";
        }
    }
}
