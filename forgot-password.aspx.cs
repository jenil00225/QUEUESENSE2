using System;
using System.Configuration;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    public partial class ForgotPassword : Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            security_email_helper.ApplyNoCacheHeaders(Response);
            pnlPickupNotice.Visible = security_email_helper.IsPickupMode();
        }

        protected void btnSendReset_Click(object sender, EventArgs e)
        {
            const string GenericResponse =
                "If an active account matches that email address, a password reset link has been sent. Please check your inbox and spam folder. The link expires shortly and can only be used once.";

            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowResult("Security verification failed. Please refresh the page and try again.", false);
                return;
            }

            string email = (txtEmail.Text ?? "").Trim().ToLowerInvariant();
            if (!security_email_helper.IsValidEmail(email))
            {
                ShowResult("Please enter a valid email address.", false);
                return;
            }

            string ip = security_email_helper.GetClientIp(Request);
            int maxAttempts = 5;
            int.TryParse(ConfigurationManager.AppSettings["PasswordResetMaxAttemptsPerHour"], out maxAttempts);
            if (maxAttempts <= 0) maxAttempts = 5;

            int expiryMinutes = 30;
            int.TryParse(ConfigurationManager.AppSettings["PasswordResetExpiryMinutes"], out expiryMinutes);
            if (expiryMinutes <= 0) expiryMinutes = 30;

            var reg = new register_bl();

            try
            {
                if (reg.isPasswordResetRateLimited(email, ip, maxAttempts))
                {
                    // Return the exact same non-enumerating message to prevent account discovery.
                    ShowResult(GenericResponse, true);
                    return;
                }

                reg.recordPasswordResetAttempt(email, ip);

                string role;
                int accountId;
                string displayName;
                bool isDemo;
                if (reg.findAccountForReset(email, out role, out accountId, out displayName, out isDemo))
                {
                    // Do not send reset emails for DummyJSON demo accounts outside local dev pickup mode.
                    if (!(isDemo && !security_email_helper.IsPickupMode()))
                    {
                        string rawToken = security_email_helper.GenerateSecureToken(32);
                        string tokenHash = security_email_helper.HashTokenSha256(rawToken);
                        DateTime expiresAt = DateTime.Now.AddMinutes(expiryMinutes);

                        reg.createPasswordResetToken(role, accountId, email, tokenHash, expiresAt, ip);

                        string baseUrl = security_email_helper.GetConfiguredBaseUrl(Request);
                        string resetUrl = baseUrl + "/reset-password.aspx?token=" + Server.UrlEncode(rawToken);

                        string html = security_email_helper.BuildEmailHtml(
                            "Password Reset Request",
                            "Hello " + displayName + ",\n\n" +
                            "We received a request to reset the password for your QueueSense " + role + " account.\n" +
                            "This link will expire in " + expiryMinutes + " minutes and can only be used once.\n\n" +
                            "If you did not request this, you can safely ignore this email.",
                            "Reset Password",
                            resetUrl);

                        string deliveryNote;
                        security_email_helper.TrySendEmail(email, "QueueSense — Reset Your Password", html, "PasswordReset", out deliveryNote);
                    }
                }
            }
            catch
            {
                // Intentionally suppress internal details and avoid revealing whether the account exists.
            }

            txtEmail.Text = "";
            ShowResult(GenericResponse, true);
        }

        private void ShowResult(string message, bool neutralInfo)
        {
            lblResult.Text = HttpUtility.HtmlEncode(message);
            pnlResult.Visible = true;
            pnlResult.CssClass = neutralInfo
                ? "p-3.5 rounded-lg border border-blue-200 bg-blue-50 text-blue-900 text-xs leading-relaxed"
                : "p-3.5 rounded-lg border border-rose-200 bg-rose-50 text-rose-900 text-xs leading-relaxed";
        }
    }
}
