using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net.Configuration;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    public partial class ForgotPassword : Page
    {
        protected global::System.Web.UI.WebControls.DropDownList ddlRole;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.Label lblMsg;

        protected void Page_Load(object sender, EventArgs e) { }

        protected void BtnSendReset_Click(object sender, EventArgs e)
        {
            string email = (txtEmail.Text ?? "").Trim();
            string role = ddlRole.SelectedValue == "business" ? "business" : "user";
            if (email == "")
            {
                lblMsg.Text = "Please enter a valid email address.";
                return;
            }

            string genericMsg = "If an account exists for that email address, a password reset link has been sent.";
            string connStr = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // Rate limiting: max 3 requests in 15 minutes per email
                using (SqlCommand cmdRate = new SqlCommand(
                    "SELECT COUNT(*) FROM PasswordResetTokens WHERE LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml))) AND CreatedAt >= DATEADD(MINUTE, -15, GETDATE())", con))
                {
                    cmdRate.Parameters.AddWithValue("@eml", email);
                    if (Convert.ToInt32(cmdRate.ExecuteScalar()) >= 3)
                    {
                        lblMsg.Text = genericMsg;
                        return;
                    }
                }

                string table = role == "business" ? "Business" : "Register";
                bool exists = false;
                using (SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM " + table + " WHERE LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml)))", con))
                {
                    cmdCheck.Parameters.AddWithValue("@eml", email);
                    exists = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0;
                }

                if (!exists)
                {
                    lblMsg.Text = genericMsg;
                    return;
                }

                // Generate cryptographically secure 32-byte token and store only its SHA-256 hash
                byte[] tokenBytes = new byte[32];
                using (var rng = new RNGCryptoServiceProvider())
                {
                    rng.GetBytes(tokenBytes);
                }
                string rawToken = Convert.ToBase64String(tokenBytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');
                string tokenHash = ComputeSha256(rawToken);
                string ip = Request.UserHostAddress ?? "";

                using (SqlCommand cmdIns = new SqlCommand(
                    "INSERT INTO PasswordResetTokens(Role, Email, TokenHash, ExpiresAt, IsUsed, RequestIp) VALUES(@role, @eml, @hash, DATEADD(MINUTE, 30, GETDATE()), 0, @ip)", con))
                {
                    cmdIns.Parameters.AddWithValue("@role", role);
                    cmdIns.Parameters.AddWithValue("@eml", email);
                    cmdIns.Parameters.AddWithValue("@hash", tokenHash);
                    cmdIns.Parameters.AddWithValue("@ip", ip);
                    cmdIns.ExecuteNonQuery();
                }

                string resetUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/reset-password.aspx?token=" + HttpUtility.UrlEncode(rawToken));
                SendResetEmailSafe(email, resetUrl);
            }

            lblMsg.Text = genericMsg;
        }

        void SendResetEmailSafe(string toEmail, string resetUrl)
        {
            string subject = "QueueSense Password Reset";
            string body = "Use this single-use link within 30 minutes to reset your QueueSense password:\r\n\r\n" + resetUrl;
            try
            {
                var smtpSection = ConfigurationManager.GetSection("system.net/mailSettings/smtp") as SmtpSection;
                if (smtpSection != null && smtpSection.Network != null && !string.IsNullOrWhiteSpace(smtpSection.Network.Host))
                {
                    using (var msg = new MailMessage(smtpSection.From ?? "noreply@queuesense.io", toEmail, subject, body))
                    using (var client = new SmtpClient())
                    {
                        client.Send(msg);
                    }
                    return;
                }
            }
            catch { }

            // Fallback dev outbox when SMTP is not yet configured in Web.config
            try
            {
                string outbox = Server.MapPath("~/App_Data/EmailOutbox/");
                if (!Directory.Exists(outbox)) Directory.CreateDirectory(outbox);
                File.WriteAllText(Path.Combine(outbox, DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_reset.txt"),
                    "To: " + toEmail + "\r\nSubject: " + subject + "\r\n\r\n" + body);
            }
            catch { }
        }

        public static string ComputeSha256(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input ?? ""));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
