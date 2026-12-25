using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense
{
    public partial class Register : Page
    {
        register_bl register_Bl;
        business_bl biz_Bl;
        category_bl cat_Bl;
        string path, fnm;
        DataSet ds;
        SqlConnection con;
        SqlDataAdapter da;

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
            register_Bl.getcon();

            biz_Bl = new business_bl();
            biz_Bl.getcon();

            cat_Bl = new category_bl();
            cat_Bl.getcon();
        }

        bool imageUpload()
        {
            fnm = "";
            if (flpimg.HasFile)
            {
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
            if (ds.Tables[0].Rows.Count > 0)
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

            try
            {
                settings_bl st = new settings_bl();
                st.getcon();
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
            }
            catch { }

            string fullName = (txtFullName.Text ?? "").Trim();
            string email = (txtEmail.Text ?? "").Trim();
            string phone = (txtPhone.Text ?? "").Trim();
            string pass = (txtPassword.Text ?? "").Trim();
            string cpass = (txtConfirmPassword.Text ?? "").Trim();

            if (fullName == "" || email == "" || phone == "" || pass == "")
            {
                lblMsg.Text = "Please fill in all required fields.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (pass != cpass)
            {
                lblMsg.Text = "Password and Confirm Password do not match!";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (email.Equals("admin@queuesense.io", StringComparison.OrdinalIgnoreCase))
            {
                lblMsg.Text = "This email address is reserved.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            DataSet dsDupBiz = biz_Bl.selectbyEmail(email);
            DataSet dsDupUsr = register_Bl.selectbyEmail(email);
            if ((dsDupBiz.Tables.Count > 0 && dsDupBiz.Tables[0].Rows.Count > 0) ||
                (dsDupUsr.Tables.Count > 0 && dsDupUsr.Tables[0].Rows.Count > 0))
            {
                lblMsg.Text = "This email is already registered! Please sign in.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!imageUpload())
            {
                return;
            }

            lblMsg.ForeColor = System.Drawing.Color.Empty;

            if (hfRole.Value == "business")
            {
                if (string.IsNullOrWhiteSpace(txtBizName.Text) || string.IsNullOrWhiteSpace(txtBizAddress.Text))
                {
                    lblMsg.Text = "Business Name and Address are required for business registration.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                con = biz_Bl.getcon();
                int cid = 0;
                if (ddlBizCategory.SelectedItem != null)
                {
                    SqlCommand cmdCat = new SqlCommand("select Id from Category where CategoryName=@cat", con);
                    cmdCat.Parameters.AddWithValue("@cat", ddlBizCategory.SelectedItem.Text);
                    da = new SqlDataAdapter(cmdCat);
                    ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        ViewState["cid"] = ds.Tables[0].Rows[0][0].ToString();
                        cid = Convert.ToInt32(ViewState["cid"]);
                    }
                }

                biz_Bl.insert(
                    cid,
                    fullName,
                    phone,
                    email,
                    txtBizName.Text.Trim(),
                    ddlBizCategory.SelectedValue,
                    txtBizAddress.Text.Trim(),
                    txtBizCapacity.Text.Trim(),
                    txtBizOpen.Text.Trim(),
                    txtBizClose.Text.Trim(),
                    pass,
                    "Pending",
                    fnm
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                notif.insert("admin", "Superadmin", "New Business Registration", txtBizName.Text.Trim() + " (" + ddlBizCategory.SelectedValue + ") registered and is pending approval.", "info");

                lblMsg.Text = "Business Registered Successfully! Waiting for Admin approval.";
            }
            else
            {
                register_Bl.insert(
                    fullName,
                    email,
                    phone,
                    pass,
                    fnm
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                notif.insert("admin", "Superadmin", "New User Registered", fullName + " (" + email + ") created an account.", "info");

                lblMsg.Text = "Registration successful! Record inserted in database.";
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
