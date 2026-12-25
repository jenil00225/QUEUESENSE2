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

                // 2. Business / Hospital Login Check (Business Table via business_bl)
                business_bl bizBl = new business_bl();
                bizBl.getcon();
                DataRow bizRow = bizBl.loginBusiness(email, pass);

                if (bizRow != null)
                {
                    string status = bizRow["Status"].ToString().Trim();
                    if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                        lblPassword.Text = "Your Business account status is '" + Server.HtmlEncode(status) + "'. Please contact Admin.";
                        lblPassword.ForeColor = System.Drawing.Color.Red;
                        ClientScript.RegisterStartupScript(this.GetType(), "bizStatus", "alert('Your Business account is " + status.Replace("'", "\\'") + ". Only Active accounts can sign in.');", true);
                        return;
                    }

                    Session["unm"] = bizRow["Email"].ToString();
                    Session["name"] = bizRow["BusinessName"].ToString();
                    Session["cat"] = bizRow["Category"].ToString();
                    Session["role"] = "business";
                    Response.Redirect("business/dashboard.aspx");
                    return;
                }

                // 3. Normal User Login Check (Register Table - supports PBKDF2 + legacy upgrade, blocks IsDemoUser)
                SqlCommand cmdUser = new SqlCommand("select Id, Name, Email, Password, PasswordHash, ISNULL(IsDemoUser, 0) AS IsDemoUser from Register where LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml)))", con);
                cmdUser.Parameters.AddWithValue("@eml", email);
                da = new SqlDataAdapter(cmdUser);
                ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow uRow = ds.Tables[0].Rows[0];
                    if (Convert.ToBoolean(uRow["IsDemoUser"]))
                    {
                        lblPassword.Text = "Demo accounts cannot sign in to production.";
                        lblPassword.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    string storedHash = uRow["PasswordHash"] != DBNull.Value ? uRow["PasswordHash"].ToString() : "";
                    string legacyPass = uRow["Password"] != DBNull.Value ? uRow["Password"].ToString() : "";
                    if (business_bl.VerifyPassword(pass, storedHash, legacyPass))
                    {
                        if (string.IsNullOrEmpty(storedHash))
                        {
                            SqlCommand cmdUpg = new SqlCommand("UPDATE Register SET PasswordHash=@ph, Password='' WHERE Id=@id", con);
                            cmdUpg.Parameters.AddWithValue("@ph", business_bl.HashPassword(pass));
                            cmdUpg.Parameters.AddWithValue("@id", Convert.ToInt32(uRow["Id"]));
                            cmdUpg.ExecuteNonQuery();
                        }
                        Session["unm"] = uRow["Email"].ToString();
                        Session["name"] = uRow["Name"].ToString();
                        Session["role"] = "user";
                        Response.Redirect("index.aspx");
                        return;
                    }
                }

                // 4. Invalid Credentials
                lblPassword.Text = "Invalid Username or Password";
                lblPassword.ForeColor = System.Drawing.Color.Red;
                ClientScript.RegisterStartupScript(this.GetType(), "invalidLogin", "alert('Invalid Username or Password');", true);
            }
        }
    }
}
