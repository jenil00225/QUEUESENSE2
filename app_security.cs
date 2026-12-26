using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Configuration;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;

namespace QueueSense
{
    /// <summary>
    /// Shared security, password hashing (PBKDF2-SHA256), CSRF protection, session helpers,
    /// audit logging, and password-reset token + SMTP utilities.
    /// </summary>
    public static class app_security
    {
        private const string HashPrefix = "PBKDF2$";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["db"].ConnectionString; }
        }

        // ------------------------------------------------------------------
        // PBKDF2-SHA256 Password Hashing
        // ------------------------------------------------------------------

        public static string HashPassword(string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword))
            {
                throw new ArgumentException("Password cannot be empty.");
            }

            byte[] salt = new byte[SaltSize];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(plainPassword, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashSize);
            }

            return HashPrefix + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string plainPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            if (!storedHash.StartsWith(HashPrefix, StringComparison.Ordinal))
            {
                return false;
            }

            string[] parts = storedHash.Split('$');
            if (parts.Length != 4) return false;

            int iter;
            if (!int.TryParse(parts[1], out iter) || iter <= 0) return false;

            byte[] salt;
            byte[] expectedHash;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expectedHash = Convert.FromBase64String(parts[3]);
            }
            catch
            {
                return false;
            }

            byte[] actualHash;
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(plainPassword, salt, iter, HashAlgorithmName.SHA256))
            {
                actualHash = pbkdf2.GetBytes(expectedHash.Length);
            }

            return FixedTimeEquals(actualHash, expectedHash);
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }

        // ------------------------------------------------------------------
        // Cryptographic Tokens & Hashing
        // ------------------------------------------------------------------

        public static void GenerateResetToken(out string rawToken, out string tokenHash)
        {
            byte[] bytes = new byte[32];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }

            rawToken = Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');

            tokenHash = HashToken(rawToken);
        }

        public static string HashToken(string rawToken)
        {
            if (string.IsNullOrEmpty(rawToken)) return string.Empty;
            using (SHA256 sha = SHA256.Create())
            {
                byte[] digest = sha.ComputeHash(Encoding.UTF8.GetBytes(rawToken));
                StringBuilder sb = new StringBuilder(digest.Length * 2);
                foreach (byte b in digest)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        // ------------------------------------------------------------------
        // CSRF Protection & Session Helpers
        // ------------------------------------------------------------------

        public static void ApplyCsrfProtection(Page page)
        {
            if (page == null || HttpContext.Current == null) return;
            HttpContext ctx = HttpContext.Current;
            HttpSessionState session = ctx.Session;

            // Authenticated pages bind ViewStateUserKey to the active server-side session secret
            string unm = session != null ? session["unm"] as string : null;
            if (!string.IsNullOrEmpty(unm))
            {
                string key = session["__CsrfKey"] as string;
                if (string.IsNullOrEmpty(key))
                {
                    key = Guid.NewGuid().ToString("N");
                    session["__CsrfKey"] = key;
                }
                page.ViewStateUserKey = key;
                return;
            }

            // Unauthenticated forms (login, register, forgot-password, public) bind to an HttpOnly SameSite=Lax cookie
            // so InProc session timeouts or IIS restarts never break login with false ViewState MAC errors.
            HttpCookie existingCookie = ctx.Request.Cookies["QS_Csrf"];
            string cookieKey = existingCookie != null ? existingCookie.Value : null;
            if (string.IsNullOrEmpty(cookieKey) || cookieKey.Length < 16)
            {
                byte[] buf = new byte[16];
                using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
                {
                    rng.GetBytes(buf);
                }
                StringBuilder sb = new StringBuilder(32);
                foreach (byte b in buf) sb.Append(b.ToString("x2"));
                cookieKey = sb.ToString();

                HttpCookie newCookie = new HttpCookie("QS_Csrf", cookieKey)
                {
                    HttpOnly = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/"
                };
                ctx.Response.Cookies.Set(newCookie);
            }
            page.ViewStateUserKey = cookieKey;
        }

        public static void SetAuthenticatedSession(
            HttpSessionState session,
            string role,
            int accountId,
            string email,
            string displayName,
            string businessCategory = "")
        {
            if (session == null) return;
            session.Clear();
            session["__CsrfKey"] = Guid.NewGuid().ToString("N");
            session["role"] = role;
            session["unm"] = email;
            session["name"] = displayName;
            session["cat"] = businessCategory ?? string.Empty;

            if (string.Equals(role, "user", StringComparison.OrdinalIgnoreCase))
            {
                session["uid"] = accountId;
            }
            else if (string.Equals(role, "business", StringComparison.OrdinalIgnoreCase))
            {
                session["bid"] = accountId;
            }
            else if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                session["aid"] = accountId;
            }
        }

        public static int GetSessionId(string key)
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null) return 0;
            object val = HttpContext.Current.Session[key];
            if (val == null) return 0;
            int id;
            return int.TryParse(val.ToString(), out id) ? id : 0;
        }

        public static string GetSessionString(string key)
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null) return string.Empty;
            object val = HttpContext.Current.Session[key];
            return val != null ? val.ToString() : string.Empty;
        }

        // ------------------------------------------------------------------
        // Input Validation Helpers
        // ------------------------------------------------------------------

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > 150) return false;
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static string NormalizePhone(string phone)
        {
            string digits = Regex.Replace(phone ?? string.Empty, @"[^0-9]", string.Empty);
            if (digits.Length > 15) digits = digits.Substring(digits.Length - 15);
            return digits;
        }

        public static bool IsValidPhone(string phone)
        {
            string digits = NormalizePhone(phone);
            return digits.Length >= 7 && digits.Length <= 15;
        }

        public static string SafeText(object value)
        {
            return HttpUtility.HtmlEncode(value != null && value != DBNull.Value ? value.ToString() : string.Empty);
        }

        // ------------------------------------------------------------------
        // Audit Logging
        // ------------------------------------------------------------------

        public static void LogAudit(string actorRole, string actorEmail, string action, string targetEntity, string targetId, string details)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO dbo.AuditLogs(ActorRole, ActorEmail, Action, TargetEntity, TargetId, Details) " +
                    "VALUES(@role, @email, @action, @entity, @tid, @details)", con))
                {
                    cmd.Parameters.AddWithValue("@role", (actorRole ?? "system").Trim());
                    cmd.Parameters.AddWithValue("@email", (actorEmail ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@action", (action ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@entity", (object)targetEntity ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tid", (object)targetId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@details", (details ?? string.Empty).Length > 500 ? details.Substring(0, 500) : (details ?? string.Empty));
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Audit logging failures should never break primary business transactions
            }
        }

        public static DataSet GetAuditLogs(int maxRows = 100)
        {
            int limit = maxRows <= 0 ? 100 : (maxRows > 500 ? 500 : maxRows);
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP (@lim) Id, ActorRole, ActorEmail, Action, TargetEntity, TargetId, Details, CreatedAt " +
                "FROM dbo.AuditLogs ORDER BY Id DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@lim", SqlDbType.Int).Value = limit;
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        // ------------------------------------------------------------------
        // Forgot Password & SMTP Delivery
        // ------------------------------------------------------------------

        public static bool IsResetRateLimited(string email, string ipAddress)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.PasswordResetTokens " +
                "WHERE CreatedAt >= DATEADD(MINUTE, -15, GETUTCDATE()) " +
                "AND (LOWER(LTRIM(RTRIM(Email))) = LOWER(@em) OR (@ip <> '' AND RequestIp = @ip))", con))
            {
                cmd.Parameters.AddWithValue("@em", (email ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@ip", (ipAddress ?? string.Empty).Trim());
                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count >= 3;
            }
        }

        public static bool TryFindActiveAccountForReset(string email, out string role, out int accountId, out string normalizedEmail)
        {
            role = string.Empty;
            accountId = 0;
            normalizedEmail = (email ?? string.Empty).Trim();

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (SqlCommand cmdA = new SqlCommand(
                    "SELECT TOP 1 Id, Email FROM dbo.Admins WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em) AND IsActive=1", con))
                {
                    cmdA.Parameters.AddWithValue("@em", normalizedEmail);
                    using (SqlDataReader r = cmdA.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            role = "admin";
                            accountId = Convert.ToInt32(r["Id"]);
                            normalizedEmail = r["Email"].ToString();
                            return true;
                        }
                    }
                }

                using (SqlCommand cmdB = new SqlCommand(
                    "SELECT TOP 1 Id, Email FROM dbo.Business WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em) AND Status IN ('Active','Pending')", con))
                {
                    cmdB.Parameters.AddWithValue("@em", normalizedEmail);
                    using (SqlDataReader r = cmdB.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            role = "business";
                            accountId = Convert.ToInt32(r["Id"]);
                            normalizedEmail = r["Email"].ToString();
                            return true;
                        }
                    }
                }

                using (SqlCommand cmdU = new SqlCommand(
                    "SELECT TOP 1 Id, Email FROM dbo.Register WHERE LOWER(LTRIM(RTRIM(Email)))=LOWER(@em) AND ISNULL(IsActive,1)=1", con))
                {
                    cmdU.Parameters.AddWithValue("@em", normalizedEmail);
                    using (SqlDataReader r = cmdU.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            role = "user";
                            accountId = Convert.ToInt32(r["Id"]);
                            normalizedEmail = r["Email"].ToString();
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static void StoreResetToken(string role, int accountId, string email, string tokenHash, string requestIp)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    using (SqlCommand invalidate = new SqlCommand(
                        "UPDATE dbo.PasswordResetTokens SET IsUsed = 1 WHERE AccountRole = @role AND AccountId = @aid AND IsUsed = 0", con, tx))
                    {
                        invalidate.Parameters.AddWithValue("@role", role);
                        invalidate.Parameters.Add("@aid", SqlDbType.Int).Value = accountId;
                        invalidate.ExecuteNonQuery();
                    }

                    using (SqlCommand ins = new SqlCommand(
                        "INSERT INTO dbo.PasswordResetTokens(AccountRole, AccountId, Email, TokenHash, ExpiresAt, IsUsed, RequestIp) " +
                        "VALUES(@role, @aid, @em, @hash, DATEADD(MINUTE, 30, GETUTCDATE()), 0, @ip)", con, tx))
                    {
                        ins.Parameters.AddWithValue("@role", role);
                        ins.Parameters.Add("@aid", SqlDbType.Int).Value = accountId;
                        ins.Parameters.AddWithValue("@em", email);
                        ins.Parameters.AddWithValue("@hash", tokenHash);
                        ins.Parameters.AddWithValue("@ip", (requestIp ?? string.Empty).Trim());
                        ins.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }
        }

        public static bool ValidateResetToken(string rawToken, out int tokenId, out string role, out int accountId, out string email)
        {
            tokenId = 0;
            role = string.Empty;
            accountId = 0;
            email = string.Empty;

            if (string.IsNullOrWhiteSpace(rawToken)) return false;
            string tokenHash = HashToken(rawToken.Trim());

            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 Id, AccountRole, AccountId, Email FROM dbo.PasswordResetTokens " +
                "WHERE TokenHash = @hash AND IsUsed = 0 AND ExpiresAt > GETUTCDATE()", con))
            {
                cmd.Parameters.AddWithValue("@hash", tokenHash);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        tokenId = Convert.ToInt32(r["Id"]);
                        role = r["AccountRole"].ToString();
                        accountId = Convert.ToInt32(r["AccountId"]);
                        email = r["Email"].ToString();
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool ConsumeTokenAndResetPassword(string rawToken, string newPlainPassword, out string errorMsg)
        {
            errorMsg = string.Empty;
            if (string.IsNullOrWhiteSpace(newPlainPassword) || newPlainPassword.Trim().Length < 6)
            {
                errorMsg = "New password must be at least 6 characters.";
                return false;
            }

            string tokenHash = HashToken((rawToken ?? string.Empty).Trim());
            string newHash = HashPassword(newPlainPassword.Trim());

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    int tokenId = 0;
                    string role = string.Empty;
                    int accountId = 0;
                    string email = string.Empty;

                    using (SqlCommand sel = new SqlCommand(
                        "SELECT TOP 1 Id, AccountRole, AccountId, Email FROM dbo.PasswordResetTokens WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE TokenHash = @hash AND IsUsed = 0 AND ExpiresAt > GETUTCDATE()", con, tx))
                    {
                        sel.Parameters.AddWithValue("@hash", tokenHash);
                        using (SqlDataReader r = sel.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                errorMsg = "This password reset link is invalid, expired, or has already been used.";
                                return false;
                            }
                            tokenId = Convert.ToInt32(r["Id"]);
                            role = r["AccountRole"].ToString();
                            accountId = Convert.ToInt32(r["AccountId"]);
                            email = r["Email"].ToString();
                        }
                    }

                    string updateSql;
                    if (role == "admin")
                        updateSql = "UPDATE dbo.Admins SET PasswordHash = @pw WHERE Id = @id";
                    else if (role == "business")
                        updateSql = "UPDATE dbo.Business SET Password = @pw WHERE Id = @id";
                    else
                        updateSql = "UPDATE dbo.Register SET Password = @pw WHERE Id = @id";

                    using (SqlCommand upd = new SqlCommand(updateSql, con, tx))
                    {
                        upd.Parameters.AddWithValue("@pw", newHash);
                        upd.Parameters.Add("@id", SqlDbType.Int).Value = accountId;
                        upd.ExecuteNonQuery();
                    }

                    using (SqlCommand mark = new SqlCommand(
                        "UPDATE dbo.PasswordResetTokens SET IsUsed = 1 WHERE Id = @tid", con, tx))
                    {
                        mark.Parameters.Add("@tid", SqlDbType.Int).Value = tokenId;
                        mark.ExecuteNonQuery();
                    }

                    tx.Commit();
                    LogAudit(role, email, "PasswordResetCompleted", role, accountId.ToString(), "Password reset via email verification token.");
                    return true;
                }
            }
        }

        public static bool SendPasswordResetEmail(string toEmail, string resetLink, out string smtpError)
        {
            smtpError = string.Empty;

            string host = ConfigurationManager.AppSettings["SmtpHost"];
            string portStr = ConfigurationManager.AppSettings["SmtpPort"];
            string sslStr = ConfigurationManager.AppSettings["SmtpEnableSsl"];
            string user = ConfigurationManager.AppSettings["SmtpUser"];
            string pass = ConfigurationManager.AppSettings["SmtpPassword"];
            string from = ConfigurationManager.AppSettings["SmtpFrom"];

            SmtpSection mailSection = ConfigurationManager.GetSection("system.net/mailSettings/smtp") as SmtpSection;
            if (string.IsNullOrWhiteSpace(host) && mailSection != null && mailSection.Network != null)
            {
                host = mailSection.Network.Host;
                if (mailSection.Network.Port > 0) portStr = mailSection.Network.Port.ToString();
                sslStr = mailSection.Network.EnableSsl.ToString();
                if (string.IsNullOrWhiteSpace(user)) user = mailSection.Network.UserName;
                if (string.IsNullOrWhiteSpace(pass)) pass = mailSection.Network.Password;
                if (string.IsNullOrWhiteSpace(from)) from = mailSection.From;
            }

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            {
                smtpError = "SMTP is not configured. Configure SmtpHost, SmtpPort, SmtpEnableSsl, SmtpFrom, SmtpUser, and SmtpPassword in Web.Secrets.config.";
                return false;
            }

            int port = 587;
            if (!string.IsNullOrWhiteSpace(portStr)) int.TryParse(portStr, out port);
            bool enableSsl = true;
            if (!string.IsNullOrWhiteSpace(sslStr)) bool.TryParse(sslStr, out enableSsl);

            try
            {
                using (MailMessage msg = new MailMessage())
                {
                    msg.From = new MailAddress(from, "QueueSense Security");
                    msg.To.Add(new MailAddress(toEmail));
                    msg.Subject = "Reset your QueueSense password";
                    msg.IsBodyHtml = true;
                    msg.Body =
                        "<div style='font-family:Inter,Arial,sans-serif;max-width:520px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:8px;color:#0f172a'>" +
                        "<h2 style='margin:0 0 12px;font-size:18px;'>Password Reset Request</h2>" +
                        "<p style='font-size:14px;line-height:1.5;color:#334155;'>We received a request to reset the password for your QueueSense account. This link expires in 30 minutes and can only be used once.</p>" +
                        "<p style='margin:20px 0;'><a href='" + HttpUtility.HtmlAttributeEncode(resetLink) + "' style='display:inline-block;padding:10px 18px;background:#2563EB;color:#ffffff;text-decoration:none;border-radius:6px;font-weight:600;font-size:14px;'>Reset Password</a></p>" +
                        "<p style='font-size:12px;color:#64748B;'>If you did not request this, you can safely ignore this email.</p>" +
                        "</div>";

                    using (SmtpClient client = new SmtpClient(host, port))
                    {
                        client.EnableSsl = enableSsl;
                        client.Timeout = 10000;
                        if (!string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(pass))
                        {
                            client.Credentials = new NetworkCredential(user, pass);
                        }
                        client.Send(msg);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                smtpError = ex.Message;
                return false;
            }
        }
    }
}
