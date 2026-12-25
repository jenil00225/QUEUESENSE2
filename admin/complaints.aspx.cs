using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense.Admin
{
    public partial class Complaints : System.Web.UI.Page
    {
        complaint_bl emp;
        review_bl rev;
        SqlConnection con;
        DataSet ds;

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
            emp = new complaint_bl();
            emp.getcon();

            rev = new review_bl();
            rev.getcon();
        }

        void clear()
        {
            txtvn.Text = "";
            txtcmp.Text = "";
            txtiss.Text = "";
            txtpri.Text = "";
            txtst.Text = "";
        }

        void fillGrid()
        {
            startcon();
            GridView1.DataSource = emp.select();
            GridView1.DataBind();

            GridViewReviews.DataSource = rev.select();
            GridViewReviews.DataBind();
        }

        protected void GridViewReviews_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_dlt_rev")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                rev.delete(id);
                fillGrid();
            }
        }

        void fillText()
        {
            startcon();
            ds = emp.selectbyId(Convert.ToInt32(ViewState["id"]));
            txtvn.Text = ds.Tables[0].Rows[0]["Venue"].ToString();
            txtcmp.Text = ds.Tables[0].Rows[0]["Complainant"].ToString();
            txtiss.Text = ds.Tables[0].Rows[0]["Issue"].ToString();
            txtpri.Text = ds.Tables[0].Rows[0]["Priority"].ToString();
            txtst.Text = ds.Tables[0].Rows[0]["Status"].ToString();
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
            if (Button1.Text == "Save" || Button1.Text == "Save Ticket")
            {
                emp = new complaint_bl();
                emp.getcon();
                emp.insert(
                    txtvn.Text,
                    txtcmp.Text,
                    txtiss.Text,
                    txtpri.Text,
                    txtst.Text
                );
                clear();
                fillGrid();
            }
            else
            {
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    txtvn.Text,
                    txtcmp.Text,
                    txtiss.Text,
                    txtpri.Text,
                    txtst.Text
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                notif.insert("user", txtcmp.Text, "Complaint Status: " + txtst.Text, "Admin updated your complaint regarding " + txtvn.Text + " to " + txtst.Text + ".", txtst.Text == "Resolved" ? "success" : "info");

                clear();
                fillGrid();
                Button1.Text = "Save Ticket";
            }
        }

        protected void btnDownloadComplaintPdf_Click(object sender, EventArgs e)
        {
            generateComplaintPdf();
        }

        protected void btnDownloadReviewPdf_Click(object sender, EventArgs e)
        {
            generateReviewPdf();
        }

        void generateComplaintPdf()
        {
            con = emp.getcon();
            string msg;
            if (!crystal_report_helper.ExportPdf(
                Server,
                Response,
                con,
                "select * from Complaint",
                "~/complaints_data.xml",
                "~/ComplaintsReport.rpt",
                "Complaints_Report",
                out msg))
            {
                lblReportMsg.Text = msg;
                lblReportMsg.Visible = true;
            }
        }

        void generateReviewPdf()
        {
            con = rev.getcon();
            string msg;
            if (!crystal_report_helper.ExportPdf(
                Server,
                Response,
                con,
                "select * from Review",
                "~/reviews_data.xml",
                "~/ReviewsReport.rpt",
                "Reviews_Report",
                out msg))
            {
                lblReportMsg.Text = msg;
                lblReportMsg.Visible = true;
            }
        }
    }
}
