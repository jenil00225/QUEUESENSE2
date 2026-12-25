using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class Profile : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.TextBox txtdesc;
        business_bl emp;
        string path, fnm;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["role"] == null || Session["role"].ToString() != "business")
            {
                Response.Redirect("~/login.aspx");
                return;
            }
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
            emp.getcon();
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
                    return false;
                }
            }
            return true;
        }

        void fillCategory()
        {
            ds = emp.selectActiveCategories();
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
            if (Session["unm"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }
            ds = emp.selectbyEmail(Session["unm"].ToString());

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
                if (txtdesc != null && r.Table.Columns.Contains("Description"))
                {
                    txtdesc.Text = r["Description"] != DBNull.Value ? r["Description"].ToString() : "";
                }
                txtcap.Text = r["Capacity"].ToString();
                txtopen.Text = r["OpenTime"].ToString();
                txtclose.Text = r["CloseTime"].ToString();
                txtpass.Text = "";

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
            if (ViewState["id"] == null)
            {
                lblMsg.Text = "No business record found. Please login as a Business first.";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtbnm.Text) || string.IsNullOrWhiteSpace(txteml.Text))
            {
                lblMsg.Text = "Business Name and Email are required.";
                return;
            }
            if (!imageUpload()) return;
            if (fnm == "" && ViewState["img"] != null)
            {
                fnm = ViewState["img"].ToString();
            }

            startcon();
            int cid = 0;
            DataSet dsCats = emp.selectActiveCategories();
            if (dsCats.Tables.Count > 0 && ddlcat.SelectedItem != null)
            {
                foreach (DataRow cr in dsCats.Tables[0].Rows)
                {
                    if (cr["CategoryName"].ToString().Equals(ddlcat.SelectedItem.Text, StringComparison.OrdinalIgnoreCase))
                    {
                        cid = Convert.ToInt32(cr["Id"]);
                        break;
                    }
                }
            }

            emp.updateProfileWithDescription(
                Convert.ToInt32(ViewState["id"]),
                cid,
                txtfnm.Text.Trim(),
                txtphn.Text.Trim(),
                txteml.Text.Trim(),
                txtbnm.Text.Trim(),
                ddlcat.SelectedValue,
                txtaddr.Text.Trim(),
                txtcap.Text.Trim(),
                txtopen.Text.Trim(),
                txtclose.Text.Trim(),
                txtdesc != null ? txtdesc.Text.Trim() : "",
                txtpass.Text.Trim(),
                fnm
            );

            Session["unm"] = txteml.Text.Trim();
            Session["name"] = txtbnm.Text.Trim();
            Session["cat"] = ddlcat.SelectedValue;

            lblMsg.Text = "Business profile updated successfully!";
            fillText();
        }
    }
}
