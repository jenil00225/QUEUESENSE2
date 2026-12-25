using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    /// <summary>
    /// Shared security, validation, upload, CSRF, session, and SMTP utility helper.
    /// NOT a Business Logic (*_bl.cs) class.
    /// </summary>
    public static class security_email_helper
    {
        private const string HashPrefix = "PBKDF2-SHA256";
        private const int SaltBytes = 16;
        private const int HashBytes = 32;
        private const int Pbkdf2Iterations = 100000;
        private const string CsrfSessionKey = "qs_csrf_token";
        private const string CsrfFieldName = "__qs_csrf";
        private const string AuthNonceSessionKey = "qs_auth_nonce";
        private const string AuthNonceCookieName = "QS_AuthNonce";
        private const int MaxImageBytes = 3 * 1024 * 1024; // 3 MB

        private static readonly string ConnStr = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        // =====================================================================
        // 1. PBKDF2 Password Hashing & Constant-Time Verification
        // =====================================================================

        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.", "password");

            byte[] salt = new byte[SaltBytes];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashBytes);
            }

            return HashPrefix + "$" + Pbkdf2Iterations + "$" +
                   Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool IsHashedPassword(string storedValue)
        {
            return !string.IsNullOrEmpty(storedValue) &&
                   storedValue.StartsWith(HashPrefix + "$", StringComparison.Ordinal);
        }

        /// <summary>
        /// Verifies a password against a PBKDF2-SHA256 hash or (optionally) a legacy
        /// plaintext record so existing accounts can be upgraded transparently on login.
        /// Never returns true for empty values.
        /// </summary>
        public static bool VerifyPassword(string candidatePassword, string storedPassword, out bool needsRehash)
        {
            needsRehash = false;
            if (string.IsNullOrEmpty(candidatePassword) || string.IsNullOrEmpty(storedPassword))
                return false;

            if (IsHashedPassword(storedPassword))
            {
                string[] parts = storedPassword.Split('$');
                if (parts.Length != 4) return false;

                int iterations;
                if (!int.TryParse(parts[1], out iterations) || iterations < 10000 || iterations > 2000000)
                    return false;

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
                using (var pbkdf2 = new Rfc2898DeriveBytes(candidatePassword, salt, iterations, HashAlgorithmName.SHA256))
                {
                    actualHash = pbkdf2.GetBytes(expectedHash.Length);
                }

                bool match = ConstantTimeEquals(actualHash, expectedHash);
                if (match && iterations < Pbkdf2Iterations)
                {
                    needsRehash = true;
                }
                return match;
            }

            // Legacy plaintext migration support (only for pre-existing unhashed rows).
            byte[] candidateBytes = Encoding.UTF8.GetBytes(candidatePassword);
            byte[] storedBytes = Encoding.UTF8.GetBytes(storedPassword.Trim());
            if (ConstantTimeEquals(candidateBytes, storedBytes))
            {
                needsRehash = true;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Generates a strong non-guessable random password hash (used for demo accounts
        /// so no sample password is ever stored or exposed).
        /// </summary>
        public static string GenerateUnusableRandomPasswordHash()
        {
            return HashPassword(GenerateSecureToken(32) + "Aa1!");
        }

        public static bool ConstantTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }

        // =====================================================================
        // 2. Secure Random Token Generation & SHA-256 Hashing
        // =====================================================================

        public static string GenerateSecureToken(int byteLength = 32)
        {
            byte[] data = new byte[byteLength];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(data);
            }
            return Convert.ToBase64String(data)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }

        public static string HashTokenSha256(string rawToken)
        {
            if (string.IsNullOrEmpty(rawToken)) return "";
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawToken));
                StringBuilder sb = new StringBuilder(bytes.Length * 2);
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        // =====================================================================
        // 3. CSRF Protection & Session Helpers
        // =====================================================================

        public static string GetOrCreateCsrfToken(HttpContext context)
        {
            if (context == null || context.Session == null) return "";
            string token = context.Session[CsrfSessionKey] as string;
            if (string.IsNullOrEmpty(token))
            {
                token = GenerateSecureToken(32);
                context.Session[CsrfSessionKey] = token;
            }
            return token;
        }

        /// <summary>
        /// Sets ViewStateUserKey and registers/validates the anti-CSRF hidden field on postbacks.
        /// Call from Page_Init (before ViewState load) and verify IsPostBack with ValidateCsrf.
        /// </summary>
        public static void BindPageSecurity(Page page)
        {
            if (page == null || page.Session == null) return;
            page.ViewStateUserKey = page.Session.SessionID;

            if (!page.IsPostBack)
            {
                string token = GetOrCreateCsrfToken(HttpContext.Current);
                page.ClientScript.RegisterHiddenField(CsrfFieldName, token);
            }
            else
            {
                string token = GetOrCreateCsrfToken(HttpContext.Current);
                page.ClientScript.RegisterHiddenField(CsrfFieldName, token);
            }
        }

        public static bool ValidateCsrf(Page page)
        {
            if (page == null || page.Request == null || page.Session == null) return false;
            if (!page.IsPostBack) return true;

            string expected = page.Session[CsrfSessionKey] as string;
            string submitted = page.Request.Form[CsrfFieldName];

            if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(submitted))
                return false;

            return ConstantTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(submitted));
        }

        /// <summary>
        /// Mitigates session fixation by clearing old session data, rotating CSRF token,
        /// and issuing a fresh HttpOnly auth-nonce cookie bound to the session.
        /// </summary>
        public static void ResetSessionForLogin(HttpContext context)
        {
            if (context == null || context.Session == null) return;
            context.Session.Clear();
            context.Session[CsrfSessionKey] = GenerateSecureToken(32);

            string authNonce = GenerateSecureToken(32);
            context.Session[AuthNonceSessionKey] = authNonce;

            var cookie = new HttpCookie(AuthNonceCookieName, authNonce);
            cookie.HttpOnly = true;
            cookie.SameSite = SameSiteMode.Lax;
            if (context.Request != null && context.Request.IsSecureConnection)
            {
                cookie.Secure = true;
            }
            context.Response.Cookies.Set(cookie);
        }

        public static bool ValidateSessionAuthNonce(HttpContext context)
        {
            if (context == null || context.Session == null || context.Request == null) return false;
            string expected = context.Session[AuthNonceSessionKey] as string;
            if (string.IsNullOrEmpty(expected)) return true; // Allows sessions started by legacy pages.

            var cookie = context.Request.Cookies[AuthNonceCookieName];
            if (cookie == null || string.IsNullOrEmpty(cookie.Value)) return false;

            return ConstantTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(cookie.Value));
        }

        public static void ClearSessionAndAuthCookies(HttpContext context)
        {
            if (context == null) return;
            if (context.Session != null)
            {
                context.Session.Clear();
                context.Session.Abandon();
            }
            if (context.Response != null)
            {
                var sid = new HttpCookie("ASP.NET_SessionId", "");
                sid.HttpOnly = true;
                sid.Expires = DateTime.UtcNow.AddMonths(-20);
                context.Response.Cookies.Set(sid);

                var nonce = new HttpCookie(AuthNonceCookieName, "");
                nonce.HttpOnly = true;
                nonce.Expires = DateTime.UtcNow.AddMonths(-20);
                context.Response.Cookies.Set(nonce);
            }
        }

        public static void ApplyNoCacheHeaders(HttpResponse response)
        {
            if (response == null) return;
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            response.Cache.SetNoStore();
            response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate, private";
            response.Headers["Pragma"] = "no-cache";
            response.Headers["Expires"] = "0";
        }

        public static void ApplySecurityHeaders(HttpResponse response)
        {
            if (response == null) return;
            response.Headers["X-Content-Type-Options"] = "nosniff";
            response.Headers["X-Frame-Options"] = "SAMEORIGIN";
            response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        }

        public static string GetClientIp(HttpRequest request)
        {
            if (request == null) return "";
            string ip = request.UserHostAddress ?? "";
            return ip.Length > 64 ? ip.Substring(0, 64) : ip;
        }

        // =====================================================================
        // 4. Input Validation & Safe File Upload
        // =====================================================================

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string trimmed = email.Trim();
            if (trimmed.Length > 150) return false;
            try
            {
                var addr = new MailAddress(trimmed);
                return string.Equals(addr.Address, trimmed, StringComparison.OrdinalIgnoreCase)
                       && trimmed.Contains(".")
                       && !trimmed.EndsWith(".");
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            string cleaned = phone.Trim();
            return cleaned.Length <= 15 && Regex.IsMatch(cleaned, @"^[0-9+\-\s()]{7,15}$");
        }

        public static bool IsStrongPassword(string password, out string error)
        {
            error = "";
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                error = "Password must be at least 8 characters long.";
                return false;
            }
            if (password.Length > 128)
            {
                error = "Password must not exceed 128 characters.";
                return false;
            }
            bool hasUpper = false, hasLower = false, hasDigit = false;
            foreach (char ch in password)
            {
                if (char.IsUpper(ch)) hasUpper = true;
                else if (char.IsLower(ch)) hasLower = true;
                else if (char.IsDigit(ch)) hasDigit = true;
            }
            if (!hasUpper || !hasLower || !hasDigit)
            {
                error = "Password must include at least one uppercase letter, one lowercase letter, and one digit.";
                return false;
            }
            return true;
        }

        public static bool ValidateAndSaveImage(HttpPostedFile file, HttpServerUtility server, out string relativePath, out string error)
        {
            relativePath = "";
            error = "";
            if (file == null || file.ContentLength <= 0)
                return true;

            if (file.ContentLength > MaxImageBytes)
            {
                error = "Image size must not exceed 3 MB.";
                return false;
            }

            string ext = (Path.GetExtension(file.FileName) ?? "").ToLowerInvariant();
            if (ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".webp" && ext != ".gif")
            {
                error = "Please select only png, jpg, jpeg, webp or gif image files.";
                return false;
            }

            byte[] header = new byte[12];
            int read = file.InputStream.Read(header, 0, header.Length);
            file.InputStream.Position = 0;

            bool validMagic = false;
            if (read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47)
                validMagic = (ext == ".png");
            else if (read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                validMagic = (ext == ".jpg" || ext == ".jpeg");
            else if (read >= 6 && header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46)
                validMagic = (ext == ".gif");
            else if (read >= 12 && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                     header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
                validMagic = (ext == ".webp");

            if (!validMagic)
            {
                error = "Uploaded file content does not match the image extension.";
                return false;
            }

            string folder = server.MapPath("~/image_upload/");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string safeName = "usr_" + Guid.NewGuid().ToString("N") + ext;
            string fullPath = Path.Combine(folder, safeName);
            file.SaveAs(fullPath);
            relativePath = "image_upload/" + safeName;
            return true;
        }

        public static bool IsSafeRelativeImagePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;
            string trimmed = path.Trim();
            if (trimmed.Contains("..") || trimmed.Contains(":") || trimmed.Contains("\"") || trimmed.Contains("'") || trimmed.Contains("<") || trimmed.Contains(">"))
                return false;
            return trimmed.StartsWith("image_upload/", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsDemoEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string lower = email.Trim().ToLowerInvariant();
            return lower.EndsWith("@x.dummyjson.com") || lower.EndsWith("@dummyjson.com");
        }

        // =====================================================================
        // 5. Initial Admin Bootstrap (env-var driven, never hardcoded)
        // =====================================================================

        /// <summary>
        /// Seeds the AdminAccounts row once when QUEUESENSE_ADMIN_INIT_PASSWORD is set.
        /// Never overwrites an existing Admin account's password.
        /// </summary>
        public static void EnsureInitialAdminFromEnvironment()
        {
            string initPassword = Environment.GetEnvironmentVariable("QUEUESENSE_ADMIN_INIT_PASSWORD");
            if (string.IsNullOrWhiteSpace(initPassword)) return;

            string adminEmail = Environment.GetEnvironmentVariable("QUEUESENSE_ADMIN_EMAIL");
            if (string.IsNullOrWhiteSpace(adminEmail)) adminEmail = "admin@queuesense.io";
            adminEmail = adminEmail.Trim();

            try
            {
                using (var con = new SqlConnection(ConnStr))
                {
                    con.Open();
                    using (var checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.AdminAccounts WHERE LTRIM(RTRIM(LOWER(Email))) = LTRIM(RTRIM(LOWER(@Email)))", con))
                    {
                        checkCmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = adminEmail;
                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                            return; // Do not overwrite existing password on repeated runs.
                    }

                    string hash = HashPassword(initPassword);
                    using (var insCmd = new SqlCommand(
                        "INSERT INTO dbo.AdminAccounts(Name, Email, PasswordHash, AccountStatus, CreatedAt) " +
                        "VALUES(@Name, @Email, @PasswordHash, 'Active', GETDATE())", con))
                    {
                        insCmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = "Superadmin";
                        insCmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = adminEmail;
                        insCmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = hash;
                        insCmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Table may not exist prior to migration; ignore silently during startup.
            }
        }

        // =====================================================================
        // 6. Configurable SMTP Email Delivery & Safe Error Logging
        // =====================================================================

        private static string GetSettingOrEnv(string appSettingKey, string envVarName, string fallback)
        {
            if (!string.IsNullOrEmpty(envVarName))
            {
                string envVal = Environment.GetEnvironmentVariable(envVarName);
                if (!string.IsNullOrWhiteSpace(envVal))
                    return envVal.Trim();
            }
            string cfgVal = ConfigurationManager.AppSettings[appSettingKey];
            if (!string.IsNullOrWhiteSpace(cfgVal))
                return cfgVal.Trim();
            return fallback;
        }

        public static string GetConfiguredBaseUrl(HttpRequest request)
        {
            string configured = ConfigurationManager.AppSettings["AppBaseUrl"];
            if (!string.IsNullOrWhiteSpace(configured))
                return configured.Trim().TrimEnd('/');

            if (request != null && request.Url != null)
            {
                string appPath = (request.ApplicationPath ?? "").TrimEnd('/');
                return request.Url.GetLeftPart(UriPartial.Authority).TrimEnd('/') + appPath;
            }
            return "http://localhost:50000";
        }

        public static bool IsPickupMode()
        {
            string mode = GetSettingOrEnv("SmtpDeliveryMode", "QUEUESENSE_SMTP_MODE", "Disabled");
            return mode.Equals("PickupDirectory", StringComparison.OrdinalIgnoreCase);
        }

        public static bool TrySendEmail(string toEmail, string subject, string htmlBody, string eventType, out string statusMessage)
        {
            statusMessage = "";
            if (!IsValidEmail(toEmail))
            {
                statusMessage = "Invalid recipient email address.";
                LogEmailAttempt(toEmail ?? "", subject ?? "", eventType ?? "general", "Skipped", statusMessage);
                return false;
            }

            if (IsDemoEmail(toEmail) && !IsPickupMode())
            {
                statusMessage = "Skipped sending external email to demo account.";
                LogEmailAttempt(toEmail, subject ?? "", eventType ?? "general", "SkippedDemo", statusMessage);
                return false;
            }

            string mode = GetSettingOrEnv("SmtpDeliveryMode", "QUEUESENSE_SMTP_MODE", "PickupDirectory");
            string host = GetSettingOrEnv("SmtpHost", "QUEUESENSE_SMTP_HOST", "smtp.gmail.com");
            string portRaw = GetSettingOrEnv("SmtpPort", "QUEUESENSE_SMTP_PORT", "587");
            string enableSslRaw = GetSettingOrEnv("SmtpEnableSsl", "QUEUESENSE_SMTP_SSL", "true");
            string senderEmail = GetSettingOrEnv("SmtpSenderEmail", "QUEUESENSE_EMAIL", "");
            string senderDisplay = GetSettingOrEnv("SmtpDisplayName", "QUEUESENSE_EMAIL_DISPLAY", "QueueSense");
            string smtpPassword = GetSettingOrEnv("SmtpPassword", "QUEUESENSE_APP_PASSWORD", "");
            string pickupDir = GetSettingOrEnv("SmtpPickupDirectory", "QUEUESENSE_SMTP_PICKUP_DIR", "~/App_Data/mail_pickup");

            int port = 587;
            int.TryParse(portRaw, out port);
            if (port <= 0) port = 587;
            bool enableSsl = !enableSslRaw.Equals("false", StringComparison.OrdinalIgnoreCase);

            bool hasRealSender = !string.IsNullOrWhiteSpace(senderEmail) &&
                                 !senderEmail.Equals("QUEUESENSE_EMAIL", StringComparison.OrdinalIgnoreCase) &&
                                 IsValidEmail(senderEmail);
            bool hasRealPass = !string.IsNullOrWhiteSpace(smtpPassword) &&
                               !smtpPassword.Equals("QUEUESENSE_APP_PASSWORD", StringComparison.OrdinalIgnoreCase);

            if (mode.Equals("Disabled", StringComparison.OrdinalIgnoreCase))
            {
                statusMessage = "SMTP delivery is disabled in configuration.";
                LogEmailAttempt(toEmail, subject ?? "", eventType ?? "general", "Disabled", statusMessage);
                return false;
            }

            if (mode.Equals("Network", StringComparison.OrdinalIgnoreCase) && (!hasRealSender || !hasRealPass))
            {
                statusMessage = "SMTP credentials are not configured (set QUEUESENSE_EMAIL and QUEUESENSE_APP_PASSWORD).";
                LogEmailAttempt(toEmail, subject ?? "", eventType ?? "general", "NotConfigured", statusMessage);
                return false;
            }

            string effectiveFrom = hasRealSender ? senderEmail : "noreply@localhost.local";

            try
            {
                using (var message = new MailMessage())
                {
                    message.From = new MailAddress(effectiveFrom, senderDisplay);
                    message.To.Add(new MailAddress(toEmail));
                    message.Subject = subject ?? "QueueSense Notification";
                    message.Body = htmlBody ?? "";
                    message.IsBodyHtml = true;

                    using (var smtp = new SmtpClient())
                    {
                        if (mode.Equals("PickupDirectory", StringComparison.OrdinalIgnoreCase))
                        {
                            string resolvedDir = pickupDir;
                            if (pickupDir.StartsWith("~") && HttpContext.Current != null)
                            {
                                resolvedDir = HttpContext.Current.Server.MapPath(pickupDir);
                            }
                            else if (!Path.IsPathRooted(pickupDir))
                            {
                                resolvedDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, pickupDir);
                            }
                            if (!Directory.Exists(resolvedDir))
                            {
                                Directory.CreateDirectory(resolvedDir);
                            }

                            smtp.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                            smtp.PickupDirectoryLocation = resolvedDir;
                            smtp.EnableSsl = false;
                            smtp.Send(message);
                            statusMessage = "Written to local pickup directory (development mode; real SMTP not yet verified).";
                            LogEmailAttempt(toEmail, message.Subject, eventType ?? "general", "PickedUpLocal", statusMessage);
                            return true;
                        }
                        else
                        {
                            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                            smtp.Host = host;
                            smtp.Port = port;
                            smtp.EnableSsl = enableSsl;
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(senderEmail, smtpPassword);
                            smtp.Timeout = 15000;
                            smtp.Send(message);
                            statusMessage = "Sent via SMTP.";
                            LogEmailAttempt(toEmail, message.Subject, eventType ?? "general", "Sent", "");
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Never log passwords, SMTP auth tokens, or reset URLs.
                string safeErr = ex.GetType().Name + ": " + ex.Message;
                if (safeErr.Length > 480) safeErr = safeErr.Substring(0, 480);
                statusMessage = "Email delivery failed; action was still saved.";
                LogEmailAttempt(toEmail, subject ?? "", eventType ?? "general", "Failed", safeErr);
                return false;
            }
        }

        private static void LogEmailAttempt(string toEmail, string subject, string eventType, string status, string errorMessage)
        {
            try
            {
                using (var con = new SqlConnection(ConnStr))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.EmailLogs(RecipientEmail, Subject, EventType, Status, ErrorMessage, CreatedAt) " +
                        "VALUES(@RecipientEmail, @Subject, @EventType, @Status, @ErrorMessage, GETDATE())", con))
                    {
                        cmd.Parameters.Add("@RecipientEmail", SqlDbType.NVarChar, 150).Value = Truncate(toEmail, 150);
                        cmd.Parameters.Add("@Subject", SqlDbType.NVarChar, 200).Value = Truncate(subject, 200);
                        cmd.Parameters.Add("@EventType", SqlDbType.VarChar, 50).Value = Truncate(eventType, 50);
                        cmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = Truncate(status, 30);
                        cmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar, 500).Value = (object)Truncate(errorMessage, 500) ?? DBNull.Value;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Avoid breaking caller if EmailLogs table isn't migrated yet.
            }
        }

        public static string BuildEmailHtml(string heading, string bodyText, string actionLabel = null, string actionUrl = null)
        {
            string safeHeading = HttpUtility.HtmlEncode(heading ?? "");
            string safeBody = HttpUtility.HtmlEncode(bodyText ?? "").Replace("\n", "<br/>");
            string buttonHtml = "";
            if (!string.IsNullOrWhiteSpace(actionLabel) && !string.IsNullOrWhiteSpace(actionUrl))
            {
                string safeUrl = HttpUtility.HtmlAttributeEncode(actionUrl);
                string safeLabel = HttpUtility.HtmlEncode(actionLabel);
                buttonHtml = "<p style='margin:24px 0;'><a href='" + safeUrl + "' style='display:inline-block;padding:12px 22px;background:#2563EB;color:#FFFFFF;text-decoration:none;border-radius:8px;font-weight:600;font-size:14px;'>" + safeLabel + "</a></p>" +
                             "<p style='font-size:12px;color:#64748B;word-break:break-all;'>If the button does not work, copy this link into your browser:<br/>" + HttpUtility.HtmlEncode(actionUrl) + "</p>";
            }

            return "<!DOCTYPE html><html><body style='font-family:Inter,Segoe UI,Arial,sans-serif;background:#F8FAFC;color:#0F172A;padding:24px;'>" +
                   "<div style='max-width:560px;margin:0 auto;background:#FFFFFF;border:1px solid #E2E8F0;border-radius:12px;padding:28px;'>" +
                   "<div style='font-size:18px;font-weight:700;color:#2563EB;margin-bottom:12px;'>QueueSense</div>" +
                   "<h2 style='font-size:20px;margin:0 0 12px 0;color:#0F172A;'>" + safeHeading + "</h2>" +
                   "<p style='font-size:14px;line-height:1.6;color:#334155;margin:0;'>" + safeBody + "</p>" +
                   buttonHtml +
                   "<hr style='border:none;border-top:1px solid #E2E8F0;margin:24px 0;'/>" +
                   "<p style='font-size:12px;color:#94A3B8;margin:0;'>This is an automated message from QueueSense. Please do not share passwords or reset links.</p>" +
                   "</div></body></html>";
        }

        private static string Truncate(string s, int maxLen)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= maxLen ? s : s.Substring(0, maxLen);
        }
    }
}
