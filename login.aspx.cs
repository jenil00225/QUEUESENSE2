using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    public partial class Login : Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlStatus;
        protected global::System.Web.UI.WebControls.Label lblStatus;

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            security_email_helper.ApplyNoCacheHeaders(Response);

            if (Request.QueryString["action"] == "logout")
            {
                security_email_helper.ClearSessionAndAuthCookies(Context);
                Response.Redirect("login.aspx?logout=1", true);
                return;
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["reset"] == "success")
                {
                    ShowStatus("Your password has been reset successfully. Please sign in with your new password.", true);
                }
                else if (Request.QueryString["status"] == "disabled")
                {
                    ShowStatus("Your account is currently inactive or suspended. Please contact support.", false);
                }
                else if (Request.QueryString["registered"] == "1")
                {
                    ShowStatus("Account created successfully! Please sign in to continue.", true);
                }
                else if (Request.QueryString["logout"] == "1")
                {
                    ShowStatus("You have been signed out safely.", true);
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowError("Security verification failed. Please refresh the page and try again.");
                return;
            }

            string email = (txtEmail.Text ?? "").Trim();
            string pass = txtPassword.Text ?? "";

            if (!security_email_helper.IsValidEmail(email) || string.IsNullOrEmpty(pass))
            {
                ShowError("Please enter a valid email address and password.");
                return;
            }

            var reg = new register_bl();
            var biz = new business_bl();

            // 1. Admin Login (DB-backed PBKDF2 AdminAccounts — no hardcoded credentials)
            DataRow adminRow;
            string adminError;
            if (reg.authenticateAdmin(email, pass, out adminRow, out adminError))
            {
                security_email_helper.ResetSessionForLogin(Context);
                Session["uid"] = Convert.ToInt32(adminRow["Id"]);
                Session["unm"] = adminRow["Email"].ToString();
                Session["name"] = adminRow["Name"].ToString();
                Session["role"] = "admin";
                Session["is_demo"] = false;
                Response.Redirect("admin/dashboard.aspx", true);
                return;
            }
            if (!string.IsNullOrEmpty(adminError))
            {
                ShowError(adminError);
                return;
            }

            // 2. Business Login (Business table — PBKDF2 + Status='Active')
            DataRow bizRow;
            string bizError;
            if (biz.authenticateBusiness(email, pass, out bizRow, out bizError))
            {
                security_email_helper.ResetSessionForLogin(Context);
                Session["biz_id"] = Convert.ToInt32(bizRow["Id"]);
                Session["unm"] = bizRow["Email"].ToString();
                Session["name"] = bizRow["BusinessName"].ToString();
                Session["cat"] = bizRow["Category"].ToString();
                Session["role"] = "business";
                Session["is_demo"] = false;
                Response.Redirect("business/dashboard.aspx", true);
                return;
            }
            if (!string.IsNullOrEmpty(bizError))
            {
                ShowError(bizError);
                return;
            }

            // 3. Customer / User Login (Register table — PBKDF2 + AccountStatus='Active')
            DataRow userRow;
            string userError;
            if (reg.authenticateUser(email, pass, out userRow, out userError))
            {
                bool isDemo = userRow.Table.Columns.Contains("IsDemo") && userRow["IsDemo"] != DBNull.Value
                    ? Convert.ToBoolean(userRow["IsDemo"])
                    : security_email_helper.IsDemoEmail(userRow["Email"].ToString());

                security_email_helper.ResetSessionForLogin(Context);
                Session["uid"] = Convert.ToInt32(userRow["Id"]);
                Session["unm"] = userRow["Email"].ToString();
                Session["name"] = userRow["Name"].ToString();
                Session["role"] = "user";
                Session["is_demo"] = isDemo;
                Response.Redirect("user/dashboard.aspx", true);
                return;
            }
            if (!string.IsNullOrEmpty(userError))
            {
                ShowError(userError);
                return;
            }

            // 4. Generic invalid credentials message (no user enumeration)
            ShowError("Invalid email address or password.");
        }

        private void ShowError(string message)
        {
            lblPassword.Text = HttpUtility.HtmlEncode(message);
            lblPassword.ForeColor = Color.FromArgb(185, 28, 28);
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            lblStatus.Text = HttpUtility.HtmlEncode(message);
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess
                ? "p-3 rounded-lg border border-emerald-200 bg-emerald-50 text-emerald-800 text-xs font-medium"
                : "p-3 rounded-lg border border-rose-200 bg-rose-50 text-rose-800 text-xs font-medium";
        }
    }
}
