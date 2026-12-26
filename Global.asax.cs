using System;
using System.Web;

namespace QueueSense
{
    public class Global : HttpApplication
    {
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return;

            string path = ctx.Request.AppRelativeCurrentExecutionFilePath ?? "";
            string requiredRole = GetRequiredRole(path);
            if (requiredRole == null) return;

            // Prevent browser HTTP cache & Chrome back/forward cache (bfcache)
            // so pressing Back after logout forces a server check instead of showing a cached page.
            ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            ctx.Response.Cache.SetNoStore();
            ctx.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            ctx.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            ctx.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate, private";
            ctx.Response.Headers["Pragma"] = "no-cache";
            ctx.Response.Headers["Expires"] = "0";

            string unm = ctx.Session["unm"] as string;
            string role = ctx.Session["role"] as string;
            bool hasRoleId = false;

            if (string.Equals(requiredRole, "admin", StringComparison.OrdinalIgnoreCase))
            {
                hasRoleId = app_security.GetSessionId("aid") > 0;
            }
            else if (string.Equals(requiredRole, "business", StringComparison.OrdinalIgnoreCase))
            {
                hasRoleId = app_security.GetSessionId("bid") > 0;
            }
            else if (string.Equals(requiredRole, "user", StringComparison.OrdinalIgnoreCase))
            {
                hasRoleId = app_security.GetSessionId("uid") > 0;
            }

            if (string.IsNullOrEmpty(unm) || !string.Equals(role, requiredRole, StringComparison.OrdinalIgnoreCase) || !hasRoleId)
            {
                ctx.Session.Clear();
                ctx.Response.Redirect("~/login.aspx", true);
            }
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null) return;

            Exception ex = Server.GetLastError();
            Exception baseEx = ex != null ? ex.GetBaseException() : null;
            bool isViewStateError =
                baseEx is System.Web.UI.ViewStateException ||
                ex is System.Web.UI.ViewStateException ||
                (ex != null && ex.Message != null && ex.Message.IndexOf("viewstate MAC failed", StringComparison.OrdinalIgnoreCase) >= 0);

            if (isViewStateError)
            {
                Server.ClearError();
                ctx.Response.Clear();

                string appRel = ctx.Request.AppRelativeCurrentExecutionFilePath ?? "";
                string target = GetRequiredRole(appRel) != null
                    ? "~/login.aspx?stale=1"
                    : (ctx.Request.Url != null ? ctx.Request.Url.AbsolutePath + "?stale=1" : "~/login.aspx?stale=1");

                ctx.Response.Redirect(target, false);
                ctx.ApplicationInstance.CompleteRequest();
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
