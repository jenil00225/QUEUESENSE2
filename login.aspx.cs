using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;

        register_bl cs = new register_bl();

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

            startcon();
        }

        void startcon()
        {
            cs = new register_bl();
            cs.getcon();
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = (txtEmail.Text ?? "").Trim();
            string pass = (txtPassword.Text ?? "").Trim();

            if (email != "" && pass != "")
            {
                // 1. Admin Login Check
                if (email.Equals("admin@queuesense.io", StringComparison.OrdinalIgnoreCase) && pass == "admin123")
                {
                    Session["unm"] = email;
                    Session["name"] = "Superadmin";
                    Session["role"] = "admin";
                    Response.Redirect("admin/dashboard.aspx");
                    return;
                }

                con = cs.getcon();

                // 2. Business / Hospital Login Check (Business Table)
                SqlCommand cmdBiz = new SqlCommand("select BusinessName, Category, Status, Email from Business where LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml))) and LTRIM(RTRIM(Password))=@pass", con);
                cmdBiz.Parameters.AddWithValue("@eml", email);
                cmdBiz.Parameters.AddWithValue("@pass", pass);
                da = new SqlDataAdapter(cmdBiz);
                ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    string status = ds.Tables[0].Rows[0]["Status"].ToString().Trim();
                    if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                        lblPassword.Text = "Your Business account status is '" + Server.HtmlEncode(status) + "'. Please wait for Admin activation.";
                        lblPassword.ForeColor = System.Drawing.Color.Red;
                        ClientScript.RegisterStartupScript(this.GetType(), "bizStatus", "alert('Your Business account is " + status.Replace("'", "\\'") + ". Please ask Admin to set Status to Active.');", true);
                        return;
                    }

                    Session["unm"] = ds.Tables[0].Rows[0]["Email"].ToString();
                    Session["name"] = ds.Tables[0].Rows[0]["BusinessName"].ToString();
                    Session["cat"] = ds.Tables[0].Rows[0]["Category"].ToString();
                    Session["role"] = "business";
                    Response.Redirect("business/dashboard.aspx");
                    return;
                }

                // 3. Normal User Login Check (Register Table)
                SqlCommand cmdUser = new SqlCommand("select Name, Email from Register where LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml))) and LTRIM(RTRIM(Password))=@pass", con);
                cmdUser.Parameters.AddWithValue("@eml", email);
                cmdUser.Parameters.AddWithValue("@pass", pass);
                da = new SqlDataAdapter(cmdUser);
                ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Session["unm"] = ds.Tables[0].Rows[0]["Email"].ToString();
                    Session["name"] = ds.Tables[0].Rows[0]["Name"].ToString();
                    Session["role"] = "user";
                    Response.Redirect("index.aspx");
                    return;
                }

                // 4. Invalid Credentials
                lblPassword.Text = "Invalid Username or Password";
                lblPassword.ForeColor = System.Drawing.Color.Red;
                ClientScript.RegisterStartupScript(this.GetType(), "invalidLogin", "alert('Invalid Username or Password');", true);
            }
        }
    }
}
