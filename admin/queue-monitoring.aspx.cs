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
    public partial class QueueMonitoring : System.Web.UI.Page
    {
        queue_bl emp;
        crowd_bl crd;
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
            emp = new queue_bl();
            con = emp.getcon();

            crd = new crowd_bl();
            crd.getcon();
        }

        void clear()
        {
            txttkn.Text = "";
            txtcnm.Text = "";
            txtbnm.Text = "";
            txtsrv.Text = "";
            drpst.SelectedIndex = 0;
        }

        void fillGrid()
        {
            startcon();
            GridView1.DataSource = emp.select();
            GridView1.DataBind();

            GridViewCrowd.DataSource = crd.select();
            GridViewCrowd.DataBind();
        }

        void fillText()
        {
            startcon();
            ds = emp.selectbyId(Convert.ToInt32(ViewState["id"]));
            txttkn.Text = ds.Tables[0].Rows[0]["TokenNumber"].ToString();
            txtcnm.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtbnm.Text = ds.Tables[0].Rows[0]["BusinessName"].ToString();
            txtsrv.Text = ds.Tables[0].Rows[0]["ServiceName"].ToString();
            string st = ds.Tables[0].Rows[0]["Status"].ToString();
            if (drpst.Items.FindByValue(st) != null)
            {
                drpst.SelectedValue = st;
            }
            ViewState["tm"] = ds.Tables[0].Rows[0]["JoinedTime"].ToString();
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
            if (Button1.Text == "Save Token")
            {
                emp = new queue_bl();
                emp.getcon();
                emp.insert(
                    txttkn.Text,
                    txtcnm.Text,
                    txtbnm.Text,
                    txtsrv.Text,
                    drpst.SelectedValue,
                    DateTime.Now.ToString("hh:mm tt")
                );
                clear();
                fillGrid();
            }
            else
            {
                string joinedTime = ViewState["tm"] != null ? ViewState["tm"].ToString() : DateTime.Now.ToString("hh:mm tt");
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    txttkn.Text,
                    txtcnm.Text,
                    txtbnm.Text,
                    txtsrv.Text,
                    drpst.SelectedValue,
                    joinedTime
                );
                clear();
                fillGrid();
                Button1.Text = "Save Token";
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
            Crypath = "~/QueueReport.rpt";
            if (!crystal_report_helper.ExportPdf(
                Server,
                Response,
                con,
                "select * from Queue",
                "~/queue_data.xml",
                Crypath,
                "Queue_Report",
                out msg))
            {
                lblReportMsg.Text = msg;
                lblReportMsg.Visible = true;
            }
        }
    }
}
