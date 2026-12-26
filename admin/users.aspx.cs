using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

namespace QueueSense.Admin
{
    public partial class Users : System.Web.UI.Page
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
                fillGrid();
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
                    ShowMsg("Image size must be 2 MB or smaller.", true);
                    return false;
                }

                path = Path.GetExtension(flpimg.FileName).ToLower();
                if (path == ".png" || path == ".jpg" || path == ".jpeg" || path == ".webp")
                {
                    string folder = Server.MapPath("~/image_upload/");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                    string safeFile = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + Path.GetFileName(flpimg.FileName).Replace(" ", "_");
                    fnm = "image_upload/" + safeFile;
                    flpimg.SaveAs(Server.MapPath("~/" + fnm));
                    return true;
                }
                else
                {
                    ShowMsg("Please select only .png, .jpg, .jpeg, or .webp image.", true);
                    return false;
                }
            }
            return true;
        }

        void clear()
        {
            txtnm.Text = "";
            txteml.Text = "";
            txtmbl.Text = "";
            txtpass.Text = "";
            ViewState["img"] = null;
            ViewState["id"] = null;
            Button1.Text = "Save";
            btnCancelEdit.Visible = false;
        }

        void fillGrid()
        {
            startcon();
            GridView1.DataSource = regi.selectFiltered(txtSearch.Text, ddlFilter.SelectedValue);
            GridView1.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            fillGrid();
        }

        protected void ddlFilter_SelectedIndexChanged(object sender, EventArgs e)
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
            ds = regi.selectbyId(Convert.ToInt32(ViewState["id"]));
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return;

            DataRow r = ds.Tables[0].Rows[0];
            txtnm.Text = r["Name"].ToString();
            txteml.Text = r["Email"].ToString();
            txtmbl.Text = r["Phone"].ToString();
            txtpass.Text = "";
            ViewState["img"] = r["Image"].ToString();
            ViewState["isActive"] = Convert.ToBoolean(r["IsActive"]);
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string adminEmail = app_security.GetSessionString("unm");

            if (e.CommandName == "cmd_edt")
            {
                ViewState["id"] = id;
                Button1.Text = "Update";
                btnCancelEdit.Visible = true;
                fillText();
            }
            else if (e.CommandName == "cmd_toggle")
            {
                ds = regi.selectbyId(id);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    bool currentlyActive = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsActive"]);
                    regi.SetUserActiveStatus(id, !currentlyActive);
                    app_security.LogAudit("admin", adminEmail, !currentlyActive ? "UserActivated" : "UserDeactivated", "Register", id.ToString(), "Account IsActive=" + (!currentlyActive));
                    ShowMsg("User account " + (!currentlyActive ? "activated." : "deactivated."), false);
                }
                fillGrid();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                regi.delete(id);
                app_security.LogAudit("admin", adminEmail, "UserDeleted", "Register", id.ToString(), "User removed by administrator.");
                ShowMsg("User deleted.", false);
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string nm = (txtnm.Text ?? "").Trim();
            string eml = (txteml.Text ?? "").Trim();
            string mbl = (txtmbl.Text ?? "").Trim();
            string pass = (txtpass.Text ?? "").Trim();
            string adminEmail = app_security.GetSessionString("unm");

            if (string.IsNullOrWhiteSpace(nm))
            {
                ShowMsg("Full name is required.", true);
                return;
            }
            if (!app_security.IsValidEmail(eml))
            {
                ShowMsg("Please enter a valid email address.", true);
                return;
            }
            if (!app_security.IsValidPhone(mbl))
            {
                ShowMsg("Please enter a valid phone number (7-15 digits).", true);
                return;
            }

            if (!imageUpload()) return;

            if (Button1.Text == "Save" || Button1.Text == "Save User")
            {
                if (pass.Length < 6)
                {
                    ShowMsg("Password is required (minimum 6 characters) when creating a user.", true);
                    return;
                }
                if (regi.EmailExists(eml) || new business_bl().EmailExists(eml))
                {
                    ShowMsg("An account with this email already exists.", true);
                    return;
                }

                regi.insert(nm, eml, mbl, pass, fnm, isDemo: false, isActive: true);
                app_security.LogAudit("admin", adminEmail, "UserCreated", "Register", eml, "Created genuine user account.");
                ShowMsg("User created securely.", false);
                clear();
                fillGrid();
            }
            else if (ViewState["id"] != null)
            {
                int id = Convert.ToInt32(ViewState["id"]);
                if (regi.EmailExists(eml, id) || new business_bl().EmailExists(eml))
                {
                    ShowMsg("Another account already uses this email.", true);
                    return;
                }
                if (pass != "" && pass.Length < 6)
                {
                    ShowMsg("New password must be at least 6 characters.", true);
                    return;
                }
                if (fnm == "" && ViewState["img"] != null) fnm = ViewState["img"].ToString();
                bool? activeState = ViewState["isActive"] != null ? (bool?)Convert.ToBoolean(ViewState["isActive"]) : null;

                regi.update(id, nm, eml, mbl, pass, fnm, activeState);
                app_security.LogAudit("admin", adminEmail, "UserUpdated", "Register", id.ToString(), "Updated user profile.");
                ShowMsg("User updated.", false);
                clear();
                fillGrid();
            }
        }

        protected void btnImportDummy_Click(object sender, EventArgs e)
        {
            int imported, skipped, failed;
            string report;
            regi.ImportDummyJsonUsers(Server, 50, app_security.GetSessionString("unm"), out imported, out skipped, out failed, out report);
            ddlFilter.SelectedValue = "DemoOnly";
            fillGrid();
            ShowMsg(Server.HtmlEncode(report), failed > 0 && imported == 0);
        }

        protected void btnDownloadReport_Click(object sender, EventArgs e)
        {
            SqlConnection con = regi.getcon();
            string msg;
            // Only export genuine non-demo users and mask password column for UsersReport.rpt compatibility
            if (!crystal_report_helper.ExportPdf(
                Server,
                Response,
                con,
                "SELECT Id, Name, Email, Phone, CASE WHEN ISNULL(IsActive,1)=1 THEN 'Active' ELSE 'Inactive' END AS Password, Image FROM dbo.Register WHERE ISNULL(IsDemo,0)=0",
                "~/users_data.xml",
                "~/UsersReport.rpt",
                "Users_Report",
                out msg))
            {
                ShowMsg(Server.HtmlEncode(msg), true);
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
