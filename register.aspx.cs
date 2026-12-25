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

            string pass = (txtPassword.Text ?? "").Trim();
            string cpass = (txtConfirmPassword.Text ?? "").Trim();
            if (pass != cpass)
            {
                lblMsg.Text = "Password and Confirm Password do not match!";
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
                con = biz_Bl.getcon();
                int cid = 0;
                if (ddlBizCategory.SelectedItem != null)
                {
                    string safeCat = ddlBizCategory.SelectedItem.Text.Replace("'", "''");
                    da = new SqlDataAdapter("select Id from Category where CategoryName='" + safeCat + "'", con);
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
                    txtFullName.Text.Trim(),
                    txtPhone.Text.Trim(),
                    txtEmail.Text.Trim(),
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
                    txtFullName.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtPhone.Text.Trim(),
                    pass,
                    fnm
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                notif.insert("admin", "Superadmin", "New User Registered", txtFullName.Text.Trim() + " (" + txtEmail.Text.Trim() + ") created an account.", "info");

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
