using System;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    public partial class ResetPassword : Page
    {
        protected global::System.Web.UI.WebControls.Label lblStatus;
        protected global::System.Web.UI.WebControls.Panel pnlResetForm;
        protected global::System.Web.UI.WebControls.Panel pnlBackToLogin;
        protected global::System.Web.UI.WebControls.TextBox txtNewPass;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmPass;
        protected global::System.Web.UI.WebControls.Button btnUpdatePassword;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (!IsPostBack)
            {
                string rawToken = (Request.QueryString["token"] ?? string.Empty).Trim();
                int tokenId, accountId;
                string role, email;

                if (!app_security.ValidateResetToken(rawToken, out tokenId, out role, out accountId, out email))
                {
                    pnlResetForm.Visible = false;
                    pnlBackToLogin.Visible = true;
                    ShowStatus("This password reset link is invalid, expired, or has already been used. Please request a new reset link.", isError: true);
                }
                else
                {
                    ViewState["ResetToken"] = rawToken;
                }
            }
        }

        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string rawToken = ViewState["ResetToken"] != null ? ViewState["ResetToken"].ToString() : (Request.QueryString["token"] ?? string.Empty).Trim();
            string newPass = (txtNewPass.Text ?? string.Empty).Trim();
            string confPass = (txtConfirmPass.Text ?? string.Empty).Trim();

            if (newPass.Length < 6)
            {
                ShowStatus("New password must be at least 6 characters long.", isError: true);
                return;
            }
            if (newPass != confPass)
            {
                ShowStatus("New password and confirmation password do not match.", isError: true);
                return;
            }

            string errMsg;
            if (app_security.ConsumeTokenAndResetPassword(rawToken, newPass, out errMsg))
            {
                pnlResetForm.Visible = false;
                pnlBackToLogin.Visible = true;
                ViewState["ResetToken"] = null;
                ShowStatus("Your password has been updated securely. You can now sign in with your new password.", isError: false);
            }
            else
            {
                pnlResetForm.Visible = false;
                pnlBackToLogin.Visible = true;
                ShowStatus(Server.HtmlEncode(errMsg), isError: true);
            }
        }

        private void ShowStatus(string message, bool isError)
        {
            lblStatus.Text = message;
            lblStatus.Visible = true;
            lblStatus.CssClass = isError
                ? "block p-3 rounded-lg text-xs font-medium border bg-rose-50 border-rose-200 text-rose-800"
                : "block p-3 rounded-lg text-xs font-medium border bg-emerald-50 border-emerald-200 text-emerald-800";
        }
    }
}
