using System;
using System.Web;

namespace QueueSense
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Bootstraps initial Admin account once ONLY if QUEUESENSE_ADMIN_INIT_PASSWORD is set.
            security_email_helper.EnsureInitialAdminFromEnvironment();
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null) return;

            if (ctx.Session == null) return;

            string path = ctx.Request.AppRelativeCurrentExecutionFilePath ?? "";
            string requiredRole = GetRequiredRole(path);
            if (requiredRole == null) return;

            // Prevent browser HTTP cache & back/forward cache (bfcache)
            // so pressing Back after logout forces a server check.
            security_email_helper.ApplyNoCacheHeaders(ctx.Response);

            string unm = ctx.Session["unm"] as string;
            string role = ctx.Session["role"] as string;

            if (string.IsNullOrEmpty(unm) ||
                !string.Equals(role, requiredRole, StringComparison.OrdinalIgnoreCase) ||
                !security_email_helper.ValidateSessionAuthNonce(ctx))
            {
                ctx.Response.Redirect("~/login.aspx", true);
                return;
            }

            // Re-validate User account status on protected user requests so suspended
            // or disabled accounts lose access immediately.
            if (string.Equals(requiredRole, "user", StringComparison.OrdinalIgnoreCase) && ctx.Session["uid"] != null)
            {
                int uid;
                if (int.TryParse(ctx.Session["uid"].ToString(), out uid) && uid > 0)
                {
                    try
                    {
                        var reg = new register_bl();
                        string status;
                        bool isDemo;
                        if (!reg.getUserStatusAndDemo(uid, out status, out isDemo) ||
                            !status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                        {
                            security_email_helper.ClearSessionAndAuthCookies(ctx);
                            ctx.Response.Redirect("~/login.aspx?status=disabled", true);
                            return;
                        }
                        ctx.Session["is_demo"] = isDemo;
                    }
                    catch
                    {
                        // Avoid hard outage if DB schema migration has not yet run.
                    }
                }
            }
        }

        private static string GetRequiredRole(string appRelativePath)
        {
            if (appRelativePath.StartsWith("~/admin/", StringComparison.OrdinalIgnoreCase))
                return "admin";
            if (appRelativePath.StartsWith("~/business/", StringComparison.OrdinalIgnoreCase))
                return "business";
            if (appRelativePath.StartsWith("~/user/", StringComparison.OrdinalIgnoreCase))
                return "user";
            return null;
        }
    }
}
