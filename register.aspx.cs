using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI;

namespace QueueSense
{
    public partial class Register : Page
    {
        private category_bl cat_Bl;

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            security_email_helper.ApplyNoCacheHeaders(Response);
            if (!IsPostBack)
            {
                fillCategory();
            }
        }

        void fillCategory()
        {
            cat_Bl = new category_bl();
            DataSet ds = cat_Bl.selectActive();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                ddlBizCategory.DataSource = ds;
                ddlBizCategory.DataTextField = "CategoryName";
                ddlBizCategory.DataValueField = "Id";
                ddlBizCategory.DataBind();
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowMessage("Security verification failed. Please refresh the page and try again.", false);
                return;
            }

            try
            {
                var st = new settings_bl();
                DataSet dsSt = st.select();
                if (dsSt.Tables.Count > 0 && dsSt.Tables[0].Rows.Count > 0)
                {
                    if (!Convert.ToBoolean(dsSt.Tables[0].Rows[0]["AllowRegistrations"]))
                    {
                        ShowMessage("New registrations are currently disabled by Admin.", false);
                        return;
                    }
                }
            }
            catch { }

            string fullName = (txtFullName.Text ?? "").Trim();
            string email = (txtEmail.Text ?? "").Trim().ToLowerInvariant();
            string phone = (txtPhone.Text ?? "").Trim();
            string pass = txtPassword.Text ?? "";
            string cpass = txtConfirmPassword.Text ?? "";

            if (fullName.Length < 2 || fullName.Length > 100)
            {
                ShowMessage("Full name must be between 2 and 100 characters.", false);
                return;
            }
            if (!security_email_helper.IsValidEmail(email))
            {
                ShowMessage("Please enter a valid email address.", false);
                return;
            }
            if (!security_email_helper.IsValidPhone(phone))
            {
                ShowMessage("Please enter a valid phone number (7 to 15 digits).", false);
                return;
            }
            string passErr;
            if (!security_email_helper.IsStrongPassword(pass, out passErr))
            {
                ShowMessage(passErr, false);
                return;
            }
            if (pass != cpass)
            {
                ShowMessage("Password and Confirm Password do not match.", false);
                return;
            }

            var reg = new register_bl();
            if (reg.emailExistsAnyRole(email))
            {
                ShowMessage("An account with this email address already exists. Please sign in or use Forgot Password.", false);
                return;
            }

            string savedImagePath = "";
            if (flpimg.HasFile)
            {
                string uploadErr;
                if (!security_email_helper.ValidateAndSaveImage(flpimg.PostedFile, Server, out savedImagePath, out uploadErr))
                {
                    ShowMessage(uploadErr, false);
                    return;
                }
            }

            if (hfRole.Value == "business")
            {
                string bizName = (txtBizName.Text ?? "").Trim();
                string bizAddress = (txtBizAddress.Text ?? "").Trim();
                int capacity;
                if (bizName.Length < 2)
                {
                    ShowMessage("Please enter a valid business name.", false);
                    return;
                }
                if (bizAddress.Length < 4)
                {
                    ShowMessage("Please enter the business address.", false);
                    return;
                }
                if (!int.TryParse((txtBizCapacity.Text ?? "").Trim(), out capacity) || capacity < 5 || capacity > 500)
                {
                    ShowMessage("Hall capacity must be a number between 5 and 500.", false);
                    return;
                }

                int cid = 0;
                string catName = "";
                if (ddlBizCategory.SelectedItem != null)
                {
                    int.TryParse(ddlBizCategory.SelectedValue, out cid);
                    catName = ddlBizCategory.SelectedItem.Text;
                }
                if (cid <= 0 || string.IsNullOrEmpty(catName))
                {
                    ShowMessage("Please select an active category.", false);
                    return;
                }

                var biz = new business_bl();
                biz.insert(
                    cid,
                    fullName,
                    phone,
                    email,
                    bizName,
                    catName,
                    bizAddress,
                    capacity.ToString(),
                    (txtBizOpen.Text ?? "08:00 AM").Trim(),
                    (txtBizClose.Text ?? "08:00 PM").Trim(),
                    pass,
                    "Pending",
                    savedImagePath
                );

                var notif = new notification_bl();
                notif.insert("admin", "Superadmin", "New Business Registration", bizName + " (" + catName + ") registered and is pending approval.", "info");

                ShowMessage("Business registered successfully! Your account is pending Admin approval.", true);
                clear();
            }
            else
            {
                int newUserId;
                string regError;
                if (!reg.registerUser(fullName, email, phone, pass, savedImagePath, false, null, null, out newUserId, out regError))
                {
                    ShowMessage(regError, false);
                    return;
                }

                var notif = new notification_bl();
                notif.insert("admin", "Superadmin", "New User Registered", fullName + " (" + email + ") created an account.", "info");
                notif.insertForUser(email, fullName, "Welcome to QueueSense", "Your account is active. You can now explore businesses and generate queue tokens.", "success");

                clear();
                ShowMessage("Registration successful! You can now sign in with your email and password.", true);
            }
        }

        private void ShowMessage(string msg, bool isSuccess)
        {
            lblMsg.Text = HttpUtility.HtmlEncode(msg);
            lblMsg.ForeColor = isSuccess ? Color.FromArgb(4, 120, 87) : Color.FromArgb(185, 28, 28);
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
