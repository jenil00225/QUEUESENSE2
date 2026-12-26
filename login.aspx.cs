using System;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    public partial class Login : System.Web.UI.Page
    {
        admin_bl adm;
        user_bl usr;
        business_bl biz;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            if (Request.QueryString["action"] == "logout")
            {
                string actorRole = app_security.GetSessionString("role");
                string actorEmail = app_security.GetSessionString("unm");
                if (!string.IsNullOrEmpty(actorEmail))
                {
                    app_security.LogAudit(actorRole, actorEmail, "Logout", actorRole, string.Empty, "Signed out.");
                }

                Session.Clear();
                Session.Abandon();
                if (Request.Cookies["ASP.NET_SessionId"] != null)
                {
                    Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.UtcNow.AddMonths(-20);
                }
                Response.Redirect("login.aspx", true);
                return;
            }

            if (!IsPostBack && Request.QueryString["stale"] == "1")
            {
                lblPassword.Text = "Your page session refreshed. Please sign in again.";
                lblPassword.ForeColor = System.Drawing.Color.DarkOrange;
            }

            startcon();
        }

        void startcon()
        {
            adm = new admin_bl();
            usr = new user_bl();
            biz = new business_bl();
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            startcon();
            lblEmail.Text = "";
            lblPassword.Text = "";

            string email = (txtEmail.Text ?? "").Trim();
            string pass = (txtPassword.Text ?? "").Trim();

            if (!app_security.IsValidEmail(email) || string.IsNullOrEmpty(pass))
            {
                lblPassword.Text = "Please enter a valid email address and password.";
                lblPassword.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // 1. Admin Login Check (Admins table with PBKDF2-SHA256)
            int adminId;
            string adminName, adminEmail;
            if (adm.AuthenticateAdmin(email, pass, out adminId, out adminName, out adminEmail))
            {
                app_security.SetAuthenticatedSession(Session, "admin", adminId, adminEmail, adminName);
                app_security.LogAudit("admin", adminEmail, "AdminLogin", "Admins", adminId.ToString(), "Administrator signed in.");
                Response.Redirect("admin/dashboard.aspx", true);
                return;
            }

            // 2. Business Account Check (single business_bl.cs)
            int bizId;
            string bizName, cat, status, bizEmail;
            if (biz.AuthenticateBusiness(email, pass, out bizId, out bizName, out cat, out status, out bizEmail))
            {
                if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                {
                    lblPassword.Text = "Your Business account status is '" + Server.HtmlEncode(status) + "'. Please wait for Admin activation.";
                    lblPassword.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                app_security.SetAuthenticatedSession(Session, "business", bizId, bizEmail, bizName, cat);
                app_security.LogAudit("business", bizEmail, "BusinessLogin", "Business", bizId.ToString(), bizName + " signed in.");
                Response.Redirect("business/dashboard.aspx", true);
                return;
            }

            // 3. Normal User Account Check (excludes IsActive=0)
            int userId;
            string userName, userEmail, failReason;
            if (usr.AuthenticateUser(email, pass, out userId, out userName, out userEmail, out failReason))
            {
                app_security.SetAuthenticatedSession(Session, "user", userId, userEmail, userName);
                Response.Redirect("index.aspx", true);
                return;
            }

            if (!string.IsNullOrEmpty(failReason))
            {
                lblPassword.Text = Server.HtmlEncode(failReason);
                lblPassword.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // 4. Generic Invalid Credentials
            lblPassword.Text = "Invalid email address or password.";
            lblPassword.ForeColor = System.Drawing.Color.Red;
        }
    }
}
