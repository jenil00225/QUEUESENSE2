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
        SqlConnection con;
        DataSet ds;

        static string Crypath = "";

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
            con = emp.getcon();
        }

        void clear()
        {
            txtnm.Text = "";
            txticon.Text = "";
            txtcap.Text = "";
            drpst.SelectedIndex = 0;
        }

        void fillGrid()
        {
            startcon();
            GridView1.DataSource = emp.select();
            GridView1.DataBind();
        }

        void fillText()
        {
            startcon();
            ds = emp.selectbyId(Convert.ToInt32(ViewState["id"]));
            txtnm.Text = ds.Tables[0].Rows[0]["CategoryName"].ToString();
            txticon.Text = ds.Tables[0].Rows[0]["Icon"].ToString();
            txtcap.Text = ds.Tables[0].Rows[0]["Capacity"].ToString();
            string st = ds.Tables[0].Rows[0]["Status"].ToString();
            if (drpst.Items.FindByValue(st) != null)
            {
                drpst.SelectedValue = st;
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                ViewState["id"] = e.CommandArgument;
                Button1.Text = "Update";
                fillText();
            }
            else
            {
                int id = Convert.ToInt32(e.CommandArgument);
                ViewState["id"] = id;
                emp.delete(Convert.ToInt16(ViewState["id"]));
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Button1.Text == "Save" || Button1.Text == "Save Category")
            {
                emp = new category_bl();
                emp.getcon();
                emp.insert(txtnm.Text, txticon.Text, txtcap.Text, "", drpst.SelectedValue);
                clear();
                fillGrid();
            }
            else
            {
                emp.update(Convert.ToInt32(ViewState["id"]), txtnm.Text, txticon.Text, txtcap.Text, "", drpst.SelectedValue);
                clear();
                fillGrid();
                Button1.Text = "Save";
            }
        }

        protected void btnDownloadReport_Click(object sender, EventArgs e)
        {
            generateCrystalReport();
        }

        void generateCrystalReport()
        {
            startcon();
            string msg;
            Crypath = "~/CategoriesReport.rpt";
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
                lblReportMsg.Text = msg;
                lblReportMsg.Visible = true;
            }
        }
    }
}
