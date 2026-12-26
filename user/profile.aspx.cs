using System;
using System.Data;
using System.IO;
using System.Web.UI;

namespace QueueSense.User
{
    public partial class Profile : System.Web.UI.Page
    {
        register_bl regi;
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
            regi = new register_bl();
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
            ds = uid > 0 ? regi.selectbyId(uid) : regi.selectbyEmail(app_security.GetSessionString("unm"));

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                ViewState["id"] = r["Id"].ToString();
                txtnm.Text = r["Name"].ToString();
                txteml.Text = r["Email"].ToString();
                txtmbl.Text = r["Phone"].ToString();
                txtpass.Text = "";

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
            string newPass = (txtpass.Text ?? "").Trim();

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
            if (regi.EmailExists(eml, uid) || new business_bl().EmailExists(eml))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Another account already uses this email address.";
                return;
            }
            if (newPass != "" && newPass.Length < 6)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "New password must be at least 6 characters.";
                return;
            }

            if (!imageUpload()) return;
            if (fnm == "" && ViewState["img"] != null)
            {
                fnm = ViewState["img"].ToString();
            }

            regi.update(uid, nm, eml, phn, newPass, fnm);
            Session["unm"] = eml;
            Session["name"] = nm;
            lblMsg.ForeColor = System.Drawing.Color.Green;
            lblMsg.Text = "Profile updated securely!";
            fillText();
        }
    }
}
