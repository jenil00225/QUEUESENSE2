using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class Profile : System.Web.UI.Page
    {
        business_bl emp;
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
                fillText();
            }
        }

        void startcon()
        {
            emp = new business_bl();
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
            ds = emp.GetActiveCategories();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                ddlcat.DataSource = ds;
                ddlcat.DataTextField = "CategoryName";
                ddlcat.DataValueField = "CategoryName";
                ddlcat.DataBind();
            }
        }

        void fillText()
        {
            startcon();
            int bid = app_security.GetSessionId("bid");
            ds = bid > 0 ? emp.selectbyId(bid) : emp.selectbyEmail(app_security.GetSessionString("unm"));

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                ViewState["id"] = r["Id"].ToString();
                txtfnm.Text = r["FullName"].ToString();
                txtphn.Text = r["Phone"].ToString();
                txteml.Text = r["Email"].ToString();
                txtbnm.Text = r["BusinessName"].ToString();

                string catVal = r["Category"].ToString();
                if (ddlcat.Items.FindByValue(catVal) != null)
                {
                    ddlcat.SelectedValue = catVal;
                }
                else if (catVal != "")
                {
                    ddlcat.Items.Add(new ListItem(catVal, catVal));
                    ddlcat.SelectedValue = catVal;
                }

                txtaddr.Text = r["Address"].ToString();
                txtcap.Text = r["Capacity"].ToString();
                txtopen.Text = r["OpenTime"].ToString();
                txtclose.Text = r["CloseTime"].ToString();
                txtCurrentPassword.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";

                string imgPath = r["Image"].ToString();
                ViewState["img"] = imgPath;
                if (imgPath != "")
                {
                    imgBusiness.ImageUrl = "~/" + imgPath;
                    imgBusiness.Visible = true;
                }
                else
                {
                    imgBusiness.Visible = false;
                }

                Session["name"] = txtbnm.Text;
                Session["cat"] = catVal;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int bid = app_security.GetSessionId("bid");
            if (bid <= 0)
            {
                lblMsg.Text = "Session expired. Please sign in again.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtbnm.Text) || string.IsNullOrWhiteSpace(txtfnm.Text) || string.IsNullOrWhiteSpace(txtaddr.Text))
            {
                lblMsg.Text = "Business name, contact name, and address are required.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int capVal;
            if (!int.TryParse((txtcap.Text ?? "").Trim(), out capVal) || capVal <= 0)
            {
                lblMsg.Text = "Capacity must be a positive number.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!imageUpload()) return;
            if (fnm == "" && ViewState["img"] != null)
            {
                fnm = ViewState["img"].ToString();
            }

            string errorMsg;
            if (emp.UpdateBusinessProfileOwned(
                bid,
                txtfnm.Text.Trim(),
                txtphn.Text.Trim(),
                txteml.Text.Trim(),
                txtbnm.Text.Trim(),
                ddlcat.SelectedValue,
                txtaddr.Text.Trim(),
                capVal.ToString(),
                txtopen.Text.Trim(),
                txtclose.Text.Trim(),
                "",
                fnm,
                out errorMsg))
            {
                Session["unm"] = txteml.Text.Trim();
                Session["name"] = txtbnm.Text.Trim();
                Session["cat"] = ddlcat.SelectedValue;
                app_security.LogAudit("business", txteml.Text.Trim(), "BusinessProfileUpdated", "Business", bid.ToString(), "Updated profile details.");
                lblMsg.ForeColor = System.Drawing.Color.Teal;
                lblMsg.Text = "Business profile updated securely!";
                fillText();
            }
            else
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = Server.HtmlEncode(errorMsg);
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            startcon();
            lblPwdMsg.Text = "";
            int bid = app_security.GetSessionId("bid");
            string currentPwd = txtCurrentPassword.Text ?? "";
            string newPwd = txtNewPassword.Text ?? "";
            string confirmPwd = txtConfirmPassword.Text ?? "";

            // Never echo password values back in the response
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";

            if (bid <= 0)
            {
                lblPwdMsg.ForeColor = System.Drawing.Color.Red;
                lblPwdMsg.Text = "Session expired. Please sign in again.";
                return;
            }

            string errorMsg;
            if (emp.ChangeBusinessPassword(bid, currentPwd, newPwd, confirmPwd, out errorMsg))
            {
                app_security.LogAudit("business", app_security.GetSessionString("unm"), "BusinessPasswordChanged", "Business", bid.ToString(), "Changed account password.");
                lblPwdMsg.ForeColor = System.Drawing.Color.Teal;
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
