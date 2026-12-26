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
            emp = new queue_bl();
            crd = new crowd_bl();
        }

        void clear()
        {
            txttkn.Text = "";
            txtcnm.Text = "";
            txtbnm.Text = "";
            txtsrv.Text = "";
            drpst.SelectedIndex = 0;
            ViewState["id"] = null;
            ViewState["tm"] = null;
            Button1.Text = "Save Token";
            btnCancelEdit.Visible = false;
        }

        void fillGrid()
        {
            startcon();
            GridView1.DataSource = emp.selectFiltered(txtSearch.Text, ddlFilterStatus.SelectedValue, ddlFilterType.SelectedValue);
            GridView1.DataBind();

            GridViewCrowd.DataSource = crd.select();
            GridViewCrowd.DataBind();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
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
            lblMsg.Visible = false;
        }

        void fillText()
        {
            if (ViewState["id"] == null) return;
            startcon();
            ds = emp.selectbyId(Convert.ToInt32(ViewState["id"]));
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return;

            txttkn.Text = ds.Tables[0].Rows[0]["TokenNumber"].ToString();
            txtcnm.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtbnm.Text = ds.Tables[0].Rows[0]["BusinessName"].ToString();
            txtsrv.Text = ds.Tables[0].Rows[0]["ServiceName"].ToString();
            string st = ds.Tables[0].Rows[0]["Status"].ToString().Trim();
            if (drpst.Items.FindByValue(st) != null)
            {
                drpst.SelectedValue = st;
            }
            ViewState["tm"] = ds.Tables[0].Rows[0]["JoinedTime"].ToString();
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
                app_security.LogAudit("admin", adminEmail, "QueueTokenDeleted", "Queue", id.ToString(), "Queue token deleted by administrator.");
                ShowMsg("Queue token deleted.", false);
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string tkn = (txttkn.Text ?? "").Trim();
            string cnm = (txtcnm.Text ?? "").Trim();
            string bnm = (txtbnm.Text ?? "").Trim();
            string srv = (txtsrv.Text ?? "").Trim();
            string status = drpst.SelectedValue;
            string adminEmail = app_security.GetSessionString("unm");

            if (string.IsNullOrWhiteSpace(tkn) || string.IsNullOrWhiteSpace(cnm) || string.IsNullOrWhiteSpace(bnm) || string.IsNullOrWhiteSpace(srv))
            {
                ShowMsg("Token #, Customer Name, Business Name, and Service are all required.", true);
                return;
            }

            if (Button1.Text == "Save Token" || Button1.Text == "Save")
            {
                emp.insert(
                    tkn,
                    cnm,
                    bnm,
                    srv,
                    status,
                    DateTime.Now.ToString("hh:mm tt")
                );
                app_security.LogAudit("admin", adminEmail, "QueueTokenCreated", "Queue", tkn, "Token created for " + cnm + " at " + bnm + " (" + status + ").");
                ShowMsg("Queue token created.", false);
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
                string joinedTime = ViewState["tm"] != null ? ViewState["tm"].ToString() : DateTime.Now.ToString("hh:mm tt");
                emp.update(
                    id,
                    tkn,
                    cnm,
                    bnm,
                    srv,
                    status,
                    joinedTime
                );
                app_security.LogAudit("admin", adminEmail, "QueueTokenUpdated", "Queue", id.ToString(), "Updated token " + tkn + " status to " + status + ".");
                ShowMsg("Queue token updated.", false);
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
            Crypath = "~/QueueReport.rpt";
            using (SqlConnection con = emp.getcon())
            {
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
