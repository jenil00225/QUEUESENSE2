using System;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    public partial class ForgotPassword : Page
    {
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.Button btnSendReset;
        protected global::System.Web.UI.WebControls.Label lblMsg;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }

        protected void btnSendReset_Click(object sender, EventArgs e)
        {
            string email = (txtEmail.Text ?? string.Empty).Trim();
            if (!app_security.IsValidEmail(email))
            {
                ShowMessage("Please enter a valid email address.", isError: true);
                return;
            }

            string clientIp = Request.UserHostAddress ?? string.Empty;
            if (app_security.IsResetRateLimited(email, clientIp))
            {
                ShowMessage("Too many password reset requests were made recently. Please wait 15 minutes before trying again.", isError: true);
                return;
            }

            string role;
            int accountId;
            string normalizedEmail;
            if (app_security.TryFindActiveAccountForReset(email, out role, out accountId, out normalizedEmail))
            {
                string rawToken, tokenHash;
                app_security.GenerateResetToken(out rawToken, out tokenHash);
                app_security.StoreResetToken(role, accountId, normalizedEmail, tokenHash, clientIp);

                string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/reset-password.aspx");
                string resetLink = baseUrl + "?token=" + HttpUtility.UrlEncode(rawToken);

                string smtpError;
                bool sent = app_security.SendPasswordResetEmail(normalizedEmail, resetLink, out smtpError);
                if (!sent)
                {
                    app_security.LogAudit(role, normalizedEmail, "PasswordResetEmailFailed", role, accountId.ToString(), smtpError);
                    ShowMessage("Email service could not send the reset link right now (" + Server.HtmlEncode(smtpError) + ").", isError: true);
                    return;
                }

                app_security.LogAudit(role, normalizedEmail, "PasswordResetRequested", role, accountId.ToString(), "Password reset link emailed.");
            }

            // Do not reveal whether an email exists in the database
            txtEmail.Text = string.Empty;
            ShowMessage("If an active account matches that email address, a password reset link has been sent. Please check your inbox.", isError: false);
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMsg.Text = text;
            lblMsg.Visible = true;
            lblMsg.CssClass = isError
                ? "block p-3 rounded-lg text-xs font-medium border bg-rose-50 border-rose-200 text-rose-800"
                : "block p-3 rounded-lg text-xs font-medium border bg-emerald-50 border-emerald-200 text-emerald-800";
        }
    }
}
