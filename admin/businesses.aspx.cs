using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

namespace QueueSense.Admin
{
    public partial class Businesses : System.Web.UI.Page
    {
        admin_bl adm;
        DataSet ds;
        string path, fnm;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillcombo();
                fillGrid();
            }
        }

        void startcon()
        {
            adm = new admin_bl();
        }

        bool imageUpload()
        {
            fnm = "";
            if (flpimg.HasFile)
            {
                if (flpimg.PostedFile != null && flpimg.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    ShowMsg("Image size must be 2 MB or smaller.", true);
                    return false;
                }
                path = Path.GetExtension(flpimg.FileName).ToLower();
                if (path == ".png" || path == ".jpg" || path == ".jpeg" || path == ".webp")
                {
                    string folder = Server.MapPath("~/image_upload/");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                    string fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + Path.GetFileName(flpimg.FileName).Replace(" ", "_");
                    fnm = "image_upload/" + fileName;
                    flpimg.SaveAs(Server.MapPath("~/" + fnm));
                    return true;
                }
                else
                {
                    ShowMsg("Please select only .png, .jpg, .jpeg or .webp image.", true);
                    return false;
                }
            }
            return true;
        }

        void fillcombo()
        {
            ds = adm.GetCategories();
            ddlcat.Items.Clear();
            ddlFilterCat.Items.Clear();
            ddlFilterCat.Items.Add(new ListItem("All Categories", "All"));

            if (ds.Tables.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string name = ds.Tables[0].Rows[i]["CategoryName"].ToString();
                    ddlcat.Items.Add(new ListItem(name, name));
                    ddlFilterCat.Items.Add(new ListItem(name, name));
                }
            }
        }

        void clear()
        {
            txtnm.Text = "";
            if (ddlcat.Items.Count > 0) ddlcat.SelectedIndex = 0;
            txtfnm.Text = "";
            txtphn.Text = "";
            txteml.Text = "";
            txtaddr.Text = "";
            txtcap.Text = "";
            txtopen.Text = "";
            txtclose.Text = "";
            drpst.SelectedIndex = 0;
            ViewState["img"] = null;
            ViewState["id"] = null;
            Button1.Text = "Save Business";
            btnCancelEdit.Visible = false;
        }

        void fillGrid()
        {
            startcon();
            GridView1.DataSource = adm.GetBusinessesFiltered(txtSearch.Text, ddlFilterStatus.SelectedValue, ddlFilterCat.SelectedValue);
            GridView1.DataBind();
        }

        protected void Filters_Changed(object sender, EventArgs e)
        {
            fillGrid();
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            clear();
        }

        void fillText()
        {
            startcon();
            ds = adm.GetBusinessById(Convert.ToInt32(ViewState["id"]));
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return;

            DataRow r = ds.Tables[0].Rows[0];
            txtfnm.Text = r["FullName"].ToString();
            txtphn.Text = r["Phone"].ToString();
            txteml.Text = r["Email"].ToString();
            txtnm.Text = r["BusinessName"].ToString();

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
            ViewState["img"] = r["Image"].ToString();

            string st = r["Status"].ToString();
            if (drpst.Items.FindByValue(st) != null) drpst.SelectedValue = st;
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string adminEmail = app_security.GetSessionString("unm");

            if (e.CommandName == "cmd_edt")
            {
                ViewState["id"] = id;
                Button1.Text = "Update Business";
                btnCancelEdit.Visible = true;
                fillText();
            }
            else if (e.CommandName == "cmd_approve" || e.CommandName == "cmd_reactivate")
            {
                adm.UpdateBusinessStatusAdmin(id, "Active", adminEmail);
                ShowMsg("Business approved / activated.", false);
                fillGrid();
            }
            else if (e.CommandName == "cmd_reject")
            {
                adm.UpdateBusinessStatusAdmin(id, "Rejected", adminEmail);
                ShowMsg("Business application rejected.", false);
                fillGrid();
            }
            else if (e.CommandName == "cmd_suspend")
            {
                adm.UpdateBusinessStatusAdmin(id, "Suspended", adminEmail);
                ShowMsg("Business account suspended.", false);
                fillGrid();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                adm.DeleteBusiness(id);
                app_security.LogAudit("admin", adminEmail, "BusinessDeleted", "Business", id.ToString(), "Business removed.");
                ShowMsg("Business deleted.", false);
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string bnm = (txtnm.Text ?? "").Trim();
            string fnmOwner = (txtfnm.Text ?? "").Trim();
            string phn = (txtphn.Text ?? "").Trim();
            string eml = (txteml.Text ?? "").Trim();
            string addr = (txtaddr.Text ?? "").Trim();
            int capVal;

            if (string.IsNullOrWhiteSpace(bnm) || string.IsNullOrWhiteSpace(fnmOwner) || string.IsNullOrWhiteSpace(addr))
            {
                ShowMsg("Business name, owner name, and address are required.", true);
                return;
            }
            if (!app_security.IsValidEmail(eml))
            {
                ShowMsg("Please enter a valid business email.", true);
                return;
            }
            if (!app_security.IsValidPhone(phn))
            {
                ShowMsg("Please enter a valid phone number (7-15 digits).", true);
                return;
            }
            if (!int.TryParse((txtcap.Text ?? "").Trim(), out capVal) || capVal <= 0)
            {
                ShowMsg("Capacity must be a positive number.", true);
                return;
            }

            if (!imageUpload()) return;

            int cid = adm.GetCategoryIdByName(ddlcat.SelectedValue);
            string adminEmail = app_security.GetSessionString("unm");

            if (Button1.Text == "Save" || Button1.Text == "Save Business")
            {
                if (adm.BusinessEmailExists(eml) || adm.UserEmailExists(eml))
                {
                    ShowMsg("Another account already uses this email address.", true);
                    return;
                }

                string tempPass = Guid.NewGuid().ToString("N").Substring(0, 12);
                adm.CreateBusiness(cid, fnmOwner, app_security.NormalizePhone(phn), eml, bnm, ddlcat.SelectedValue, addr, capVal.ToString(), txtopen.Text.Trim(), txtclose.Text.Trim(), tempPass, drpst.SelectedValue, fnm);
                app_security.LogAudit("admin", adminEmail, "BusinessCreated", "Business", bnm, "Created by admin; business should use Forgot Password to set credentials.");
                ShowMsg("Business saved! The owner should use Forgot Password to set their login password.", false);
                clear();
                fillGrid();
            }
            else if (ViewState["id"] != null)
            {
                int id = Convert.ToInt32(ViewState["id"]);
                if (adm.BusinessEmailExists(eml, id) || adm.UserEmailExists(eml))
                {
                    ShowMsg("Another account already uses this email address.", true);
                    return;
                }

                string img = (fnm != "") ? fnm : (ViewState["img"] != null ? ViewState["img"].ToString() : "");
                adm.UpdateBusiness(id, cid, fnmOwner, app_security.NormalizePhone(phn), eml, bnm, ddlcat.SelectedValue, addr, capVal.ToString(), txtopen.Text.Trim(), txtclose.Text.Trim(), "", drpst.SelectedValue, img);
                app_security.LogAudit("admin", adminEmail, "BusinessUpdated", "Business", id.ToString(), "Updated " + bnm + " (" + drpst.SelectedValue + ")");

                adm.CreateNotification("business", bnm, "Account Status: " + drpst.SelectedValue, "Admin updated your business profile / status to " + drpst.SelectedValue + ".", drpst.SelectedValue == "Active" ? "success" : "warning");

                ShowMsg("Business updated successfully.", false);
                clear();
                fillGrid();
            }
        }

        protected void btnDownloadReport_Click(object sender, EventArgs e)
        {
            string msg;
            using (SqlConnection con = adm.getcon())
            {
                if (!crystal_report_helper.ExportPdf(
                    Server,
                    Response,
                    con,
                    "SELECT Id, FullName, Phone, Email, BusinessName, Category, Address, Capacity, OpenTime, CloseTime, '***' AS Password, Status, Image, CatId FROM dbo.Business",
                    "~/business_data.xml",
                    "~/BusinessReport.rpt",
                    "Businesses_Report",
                    out msg))
                {
                    ShowMsg(Server.HtmlEncode(msg), true);
                }
            }
        }

        void ShowMsg(string text, bool isError)
        {
            lblMsg.Text = text;
            lblMsg.Visible = true;
            lblMsg.CssClass = isError
                ? "block p-3 rounded-lg text-xs font-medium border bg-rose-50 border-rose-200 text-rose-800"
                : "block p-3 rounded-lg text-xs font-medium border bg-emerald-50 border-emerald-200 text-emerald-800";
        }
    }
}
