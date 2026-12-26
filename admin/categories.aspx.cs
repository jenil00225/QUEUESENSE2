using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace QueueSense.Admin
{
    public partial class Categories : System.Web.UI.Page
    {
        category_bl emp;
        DataSet ds;

        static string Crypath = "";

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
            emp = new category_bl();
        }

        void clear()
        {
            txtnm.Text = "";
            txticon.Text = "";
            txtcap.Text = "";
            drpst.SelectedIndex = 0;
            ViewState["id"] = null;
            Button1.Text = "Save";
            btnCancelEdit.Visible = false;
        }

        void fillGrid()
        {
            startcon();
            GridView1.DataSource = emp.select();
            GridView1.DataBind();

            GridViewCategoryPerf.DataSource = emp.selectCategoryPerformance();
            GridViewCategoryPerf.DataBind();
        }

        void fillText()
        {
            if (ViewState["id"] == null) return;
            startcon();
            ds = emp.selectbyId(Convert.ToInt32(ViewState["id"]));
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return;

            txtnm.Text = ds.Tables[0].Rows[0]["CategoryName"].ToString();
            txticon.Text = ds.Tables[0].Rows[0]["Icon"].ToString();
            txtcap.Text = ds.Tables[0].Rows[0]["Capacity"].ToString();
            string st = ds.Tables[0].Rows[0]["Status"].ToString().Trim();
            if (drpst.Items.FindByValue(st) != null)
            {
                drpst.SelectedValue = st;
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            clear();
            lblMsg.Visible = false;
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
            else if (e.CommandName == "cmd_dlt")
            {
                emp.delete(id);
                app_security.LogAudit("admin", adminEmail, "CategoryDeleted", "Category", id.ToString(), "Category removed by administrator.");
                ShowMsg("Category deleted.", false);
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = (txtnm.Text ?? "").Trim();
            string icon = (txticon.Text ?? "").Trim();
            string cap = (txtcap.Text ?? "").Trim();
            string status = drpst.SelectedValue == "Inactive" ? "Inactive" : "Active";
            string adminEmail = app_security.GetSessionString("unm");

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMsg("Category Name is required.", true);
                return;
            }
            int parsedCap;
            if (!string.IsNullOrEmpty(cap) && (!int.TryParse(cap, out parsedCap) || parsedCap <= 0 || parsedCap > 10000))
            {
                ShowMsg("Default Capacity must be a positive number (1-10000).", true);
                return;
            }

            if (Button1.Text == "Save" || Button1.Text == "Save Category")
            {
                emp.insert(name, icon, cap, "", status);
                app_security.LogAudit("admin", adminEmail, "CategoryCreated", "Category", name, "Created category (" + status + ").");
                ShowMsg("Category created.", false);
                clear();
                fillGrid();
            }
            else
            {
                if (ViewState["id"] == null)
                {
                    clear();
                    return;
                }
                int id = Convert.ToInt32(ViewState["id"]);
                emp.update(id, name, icon, cap, "", status);
                app_security.LogAudit("admin", adminEmail, "CategoryUpdated", "Category", id.ToString(), "Updated category '" + name + "' (" + status + ").");
                ShowMsg("Category updated.", false);
                clear();
                fillGrid();
            }
        }

        protected void btnDownloadReport_Click(object sender, EventArgs e)
        {
            generateCrystalReport();
        }

        void generateCrystalReport()
        {
            string msg;
            Crypath = "~/CategoriesReport.rpt";
            using (SqlConnection con = emp.getcon())
            {
                if (!crystal_report_helper.ExportPdf(
                    Server,
                    Response,
                    con,
                    "select * from Category",
                    "~/categories_data.xml",
                    Crypath,
                    "Categories_Report",
                    out msg))
                {
                    lblReportMsg.Text = Server.HtmlEncode(msg);
                    lblReportMsg.Visible = true;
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
