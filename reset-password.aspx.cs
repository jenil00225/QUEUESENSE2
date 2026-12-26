using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    public partial class ResetPassword : Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            security_email_helper.ApplyNoCacheHeaders(Response);

            if (!IsPostBack)
            {
                string rawToken = (Request.QueryString["token"] ?? "").Trim();
                if (string.IsNullOrEmpty(rawToken))
                {
                    ShowError("Missing password reset token. Please use the full link sent to your email.");
                    return;
                }

                string tokenHash = security_email_helper.HashTokenSha256(rawToken);
                var reg = new register_bl();
                DataRow tokenRow;
                string err;
                if (!reg.validatePasswordResetToken(tokenHash, out tokenRow, out err))
                {
                    ShowError(err);
                    return;
                }

                hfToken.Value = rawToken;
                pnlForm.Visible = true;
                pnlError.Visible = false;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowError("Security verification failed. Please reload the reset link and try again.");
                pnlForm.Visible = false;
                return;
            }

            string rawToken = (hfToken.Value ?? "").Trim();
            string newPass = txtNewPassword.Text ?? "";
            string confirmPass = txtConfirmPassword.Text ?? "";

            if (string.IsNullOrEmpty(rawToken))
            {
                ShowError("Invalid password reset token.");
                pnlForm.Visible = false;
                return;
            }

            if (newPass != confirmPass)
            {
                lblError.Text = "New password and confirmation do not match.";
                pnlError.Visible = true;
                pnlForm.Visible = true;
                return;
            }

            string tokenHash = security_email_helper.HashTokenSha256(rawToken);
            var reg = new register_bl();
            string role;
            string email;
            string err;
            if (!reg.consumeResetTokenAndUpdatePassword(tokenHash, newPass, out role, out email, out err))
            {
                ShowError(err);
                pnlForm.Visible = false;
                return;
            }

            // Notify user (never include password)
            if (string.Equals(role, "user", StringComparison.OrdinalIgnoreCase))
            {
                var notif = new notification_bl();
                notif.insertForUser(email, email, "Password Changed", "Your QueueSense account password was successfully updated.", "success");
            }
            string mailNote;
            security_email_helper.TrySendEmail(
                email,
                "QueueSense — Password Updated",
                security_email_helper.BuildEmailHtml(
                    "Your password has been updated",
                    "The password for your QueueSense " + role + " account was just changed. If you did not make this change, contact support immediately."),
                "PasswordChanged",
                out mailNote);

            Response.Redirect("login.aspx?reset=success", true);
        }

        private void ShowError(string message)
        {
            lblError.Text = HttpUtility.HtmlEncode(message);
            pnlError.Visible = true;
        }
    }
}
