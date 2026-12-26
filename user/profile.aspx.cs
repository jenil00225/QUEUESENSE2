using System;
using System.Data;
using System.IO;
using System.Web.UI;

namespace QueueSense.User
{
    public partial class Profile : System.Web.UI.Page
    {
        user_bl regi;
        string path, fnm;
        DataSet ds;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillText();
            }
        }

        void startcon()
        {
            regi = new user_bl();
        }

        bool imageUpload()
        {
            fnm = "";
            if (flpimg.HasFile)
            {
                if (flpimg.PostedFile != null && flpimg.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Image size must be 2 MB or smaller.";
                    return false;
                }

                path = Path.GetExtension(flpimg.FileName).ToLower();
                if (path == ".png" || path == ".jpg" || path == ".jpeg" || path == ".webp" || path == ".gif")
                {
                    string folder = Server.MapPath("~/image_upload/");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }
                    string fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + Path.GetFileName(flpimg.FileName).Replace(" ", "_");
                    fnm = "image_upload/" + fileName;
                    flpimg.SaveAs(Server.MapPath("~/" + fnm));
                    return true;
                }
                else
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Please select only png, jpg, jpeg, webp or gif file.";
                    return false;
                }
            }
            return true;
        }

        void fillText()
        {
            startcon();
            int uid = app_security.GetSessionId("uid");
            ds = uid > 0 ? regi.GetUserById(uid) : regi.GetUserByEmail(app_security.GetSessionString("unm"));

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                ViewState["id"] = r["Id"].ToString();
                txtnm.Text = r["Name"].ToString();
                txteml.Text = r["Email"].ToString();
                txtmbl.Text = r["Phone"].ToString();
                txtCurrentPassword.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";

                string imgPath = r["Image"].ToString();
                ViewState["img"] = imgPath;
                if (imgPath != "")
                {
                    imgProfile.ImageUrl = "~/" + imgPath;
                    imgProfile.Visible = true;
                }
                else
                {
                    imgProfile.Visible = false;
                }
                Session["name"] = txtnm.Text;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int uid = app_security.GetSessionId("uid");
            if (uid <= 0)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Session expired. Please sign in again.";
                return;
            }

            string nm = (txtnm.Text ?? "").Trim();
            string eml = (txteml.Text ?? "").Trim();
            string phn = (txtmbl.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(nm))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Full name is required.";
                return;
            }
            if (!app_security.IsValidEmail(eml))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Please enter a valid email address.";
                return;
            }
            if (!app_security.IsValidPhone(phn))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Please enter a valid phone number (7-15 digits).";
                return;
            }
            if (regi.EmailExists(eml, uid) || regi.BusinessEmailExists(eml))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Another account already uses this email address.";
                return;
            }

            if (!imageUpload()) return;
            if (fnm == "" && ViewState["img"] != null)
            {
                fnm = ViewState["img"].ToString();
            }

            // Password updates are handled exclusively via Change Password with current-password verification
            regi.UpdateUserProfile(uid, nm, eml, phn, "", fnm);
            Session["unm"] = eml;
            Session["name"] = nm;
            lblMsg.ForeColor = System.Drawing.Color.Green;
            lblMsg.Text = "Profile updated securely!";
            fillText();
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            startcon();
            lblPwdMsg.Text = "";
            int uid = app_security.GetSessionId("uid");
            string currentPwd = txtCurrentPassword.Text ?? "";
            string newPwd = txtNewPassword.Text ?? "";
            string confirmPwd = txtConfirmPassword.Text ?? "";

            // Never echo password values back in the response
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";

            if (uid <= 0)
            {
                lblPwdMsg.ForeColor = System.Drawing.Color.Red;
                lblPwdMsg.Text = "Session expired. Please sign in again.";
                return;
            }

            string errorMsg;
            if (regi.ChangeUserPassword(uid, currentPwd, newPwd, confirmPwd, out errorMsg))
            {
                app_security.LogAudit("user", app_security.GetSessionString("unm"), "UserPasswordChanged", "Register", uid.ToString(), "Changed account password.");
                lblPwdMsg.ForeColor = System.Drawing.Color.Green;
                lblPwdMsg.Text = "Password updated successfully.";
            }
            else
            {
                lblPwdMsg.ForeColor = System.Drawing.Color.Red;
                lblPwdMsg.Text = Server.HtmlEncode(errorMsg);
            }
        }
    }
}
