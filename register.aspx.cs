using System;
using System.Data;
using System.IO;
using System.Web.UI;

namespace QueueSense
{
    public partial class Register : Page
    {
        register_bl register_Bl;
        business_bl biz_Bl;
        category_bl cat_Bl;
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
                fillCategory();
            }
        }

        void startcon()
        {
            register_Bl = new register_bl();
            biz_Bl = new business_bl();
            cat_Bl = new category_bl();
        }

        bool imageUpload()
        {
            fnm = "";
            if (flpimg.HasFile)
            {
                if (flpimg.PostedFile != null && flpimg.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    lblMsg.Text = "Image size must be 2 MB or smaller.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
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
                    lblMsg.Text = "Please select only png, jpg, jpeg, webp or gif image file.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            return true;
        }

        void fillCategory()
        {
            ds = cat_Bl.selectActive();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                ddlBizCategory.DataSource = ds;
                ddlBizCategory.DataTextField = "CategoryName";
                ddlBizCategory.DataValueField = "CategoryName";
                ddlBizCategory.DataBind();
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            startcon();

            settings_bl st = new settings_bl();
            DataSet dsSt = st.select();
            if (dsSt.Tables.Count > 0 && dsSt.Tables[0].Rows.Count > 0)
            {
                if (!Convert.ToBoolean(dsSt.Tables[0].Rows[0]["AllowRegistrations"]))
                {
                    lblMsg.Text = "New registrations are currently disabled by Admin.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }

            string fullName = (txtFullName.Text ?? "").Trim();
            string email = (txtEmail.Text ?? "").Trim();
            string phone = (txtPhone.Text ?? "").Trim();
            string pass = (txtPassword.Text ?? "").Trim();
            string cpass = (txtConfirmPassword.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 100)
            {
                lblMsg.Text = "Please enter a valid full name (max 100 characters).";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (!app_security.IsValidEmail(email))
            {
                lblMsg.Text = "Please enter a valid email address.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (!app_security.IsValidPhone(phone))
            {
                lblMsg.Text = "Please enter a valid phone number (7-15 digits).";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (pass.Length < 6)
            {
                lblMsg.Text = "Password must be at least 6 characters long.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (pass != cpass)
            {
                lblMsg.Text = "Password and Confirm Password do not match.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (register_Bl.EmailExists(email) || biz_Bl.EmailExists(email))
            {
                lblMsg.Text = "An account with this email address already exists.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!imageUpload()) return;

            lblMsg.ForeColor = System.Drawing.Color.Green;

            if (hfRole.Value == "business")
            {
                string bizName = (txtBizName.Text ?? "").Trim();
                string addr = (txtBizAddress.Text ?? "").Trim();
                string capStr = (txtBizCapacity.Text ?? "").Trim();
                int capNum;
                if (string.IsNullOrWhiteSpace(bizName) || string.IsNullOrWhiteSpace(addr) || !int.TryParse(capStr, out capNum) || capNum <= 0)
                {
                    lblMsg.Text = "Please provide valid business name, address, and positive numeric capacity.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string selectedCat = ddlBizCategory.SelectedValue ?? "";
                int cid = biz_Bl.GetCategoryIdByName(selectedCat);

                biz_Bl.insert(
                    cid,
                    fullName,
                    app_security.NormalizePhone(phone),
                    email,
                    bizName,
                    selectedCat,
                    addr,
                    capNum.ToString(),
                    (txtBizOpen.Text ?? "").Trim(),
                    (txtBizClose.Text ?? "").Trim(),
                    pass,
                    "Pending",
                    fnm
                );

                notification_bl notif = new notification_bl();
                notif.insert("admin", "Superadmin", "New Business Registration", bizName + " (" + selectedCat + ") registered and is pending approval.", "info");
                app_security.LogAudit("business", email, "BusinessRegistered", "Business", bizName, "Registered pending admin approval.");

                lblMsg.Text = "Business registered successfully! Waiting for Admin approval.";
            }
            else
            {
                register_Bl.insert(
                    fullName,
                    email,
                    app_security.NormalizePhone(phone),
                    pass,
                    fnm,
                    isDemo: false,
                    isActive: true
                );

                notification_bl notif = new notification_bl();
                notif.insert("admin", "Superadmin", "New User Registered", fullName + " (" + email + ") created an account.", "info");
                app_security.LogAudit("user", email, "UserRegistered", "Register", email, "New user account created.");

                lblMsg.Text = "Registration successful! You can now sign in.";
            }

            clear();
        }

        void clear()
        {
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtBizName.Text = "";
            txtBizAddress.Text = "";
        }
    }
}
