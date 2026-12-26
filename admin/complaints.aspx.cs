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
            emp = new complaint_bl();
            rev = new review_bl();
        }

        void clear()
        {
            txtvn.Text = "";
            txtcmp.Text = "";
            txtiss.Text = "";
            if (ddlPriority.Items.FindByValue("Medium") != null) ddlPriority.SelectedValue = "Medium";
            if (ddlStatus.Items.FindByValue("Pending") != null) ddlStatus.SelectedValue = "Pending";
            ViewState["id"] = null;
            Button1.Text = "Save Ticket";
            btnCancelEdit.Visible = false;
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
                app_security.LogAudit("admin", app_security.GetSessionString("unm"), "ReviewDeleted", "Review", id.ToString(), "Review removed by administrator.");
                ShowMsg("Review deleted.", false);
                fillGrid();
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            clear();
            lblMsg.Visible = false;
        }

        void fillText()
        {
            if (ViewState["id"] == null) return;
            startcon();
            ds = emp.selectbyId(Convert.ToInt32(ViewState["id"]));
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return;

            txtvn.Text = ds.Tables[0].Rows[0]["Venue"].ToString();
            txtcmp.Text = ds.Tables[0].Rows[0]["Complainant"].ToString();
            txtiss.Text = ds.Tables[0].Rows[0]["Issue"].ToString();

            string pri = ds.Tables[0].Rows[0]["Priority"].ToString().Trim();
            if (ddlPriority.Items.FindByValue(pri) != null) ddlPriority.SelectedValue = pri;

            string st = ds.Tables[0].Rows[0]["Status"].ToString().Trim();
            if (ddlStatus.Items.FindByValue(st) != null) ddlStatus.SelectedValue = st;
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
                app_security.LogAudit("admin", adminEmail, "ComplaintDeleted", "Complaint", id.ToString(), "Complaint ticket deleted by administrator.");
                ShowMsg("Complaint ticket deleted.", false);
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string venue = (txtvn.Text ?? "").Trim();
            string comp = (txtcmp.Text ?? "").Trim();
            string issue = (txtiss.Text ?? "").Trim();
            string pri = ddlPriority.SelectedValue;
            string status = ddlStatus.SelectedValue;
            string adminEmail = app_security.GetSessionString("unm");

            if (string.IsNullOrWhiteSpace(venue) || string.IsNullOrWhiteSpace(comp) || string.IsNullOrWhiteSpace(issue))
            {
                ShowMsg("Venue / Business, Complainant, and Issue Description are required.", true);
                return;
            }

            if (Button1.Text == "Save" || Button1.Text == "Save Ticket")
            {
                emp.insert(venue, comp, issue, pri, status);
                app_security.LogAudit("admin", adminEmail, "ComplaintCreated", "Complaint", venue, "Logged ticket for " + comp + " (" + pri + " / " + status + ").");
                ShowMsg("Complaint ticket created.", false);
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
                emp.update(id, venue, comp, issue, pri, status);

                new notification_bl().insert("user", comp, "Complaint Status: " + status, "Admin updated your complaint regarding " + venue + " to " + status + ".", status == "Resolved" ? "success" : "info");
                app_security.LogAudit("admin", adminEmail, "ComplaintUpdated", "Complaint", id.ToString(), "Updated ticket for " + comp + " (" + venue + ") to " + status + ".");

                ShowMsg("Complaint ticket updated and customer notified.", false);
                clear();
                fillGrid();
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
            string msg;
            using (SqlConnection con = emp.getcon())
            {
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
                    lblReportMsg.Text = Server.HtmlEncode(msg);
                    lblReportMsg.Visible = true;
                }
            }
        }

        void generateReviewPdf()
        {
            string msg;
            using (SqlConnection con = rev.getcon())
            {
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
