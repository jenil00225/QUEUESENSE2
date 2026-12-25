using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Admin
{
    public partial class Reports : Page
    {
        protected global::System.Web.UI.WebControls.DropDownList ddlReportType;
        protected global::System.Web.UI.WebControls.DropDownList ddlStatusFilter;
        protected global::System.Web.UI.WebControls.Label lblReportInfo;
        protected global::System.Web.UI.WebControls.GridView GridViewReport;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["role"] == null || Session["role"].ToString() != "admin")
            {
                Response.Redirect("~/login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                LoadReport();
            }
        }

        DataTable FetchReportTable()
        {
            string rType = ddlReportType.SelectedValue;
            string statusFilter = ddlStatusFilter.SelectedValue;
            DataSet ds = new DataSet();

            if (rType == "queues")
            {
                queue_bl q = new queue_bl();
                q.getcon();
                ds = q.select();
            }
            else if (rType == "crowd")
            {
                crowd_bl crd = new crowd_bl();
                crd.getcon();
                ds = crd.select();
            }
            else if (rType == "users")
            {
                register_bl reg = new register_bl();
                reg.getcon();
                ds = reg.select();
                if (ds.Tables.Count > 0 && ds.Tables[0].Columns.Contains("Password"))
                {
                    ds.Tables[0].Columns.Remove("Password");
                }
            }
            else if (rType == "complaints")
            {
                complaint_bl cmp = new complaint_bl();
                cmp.getcon();
                ds = cmp.select();
            }
            else if (rType == "reviews")
            {
                review_bl rev = new review_bl();
                rev.getcon();
                ds = rev.select();
            }
            else
            {
                business_bl biz = new business_bl();
                biz.getcon();
                ds = biz.select();
                if (ds.Tables.Count > 0 && ds.Tables[0].Columns.Contains("Password"))
                {
                    ds.Tables[0].Columns.Remove("Password");
                }
            }

            if (ds.Tables.Count == 0) return new DataTable();
            DataTable dt = ds.Tables[0];

            if (statusFilter != "ALL" && dt.Columns.Contains("Status"))
            {
                DataRow[] matched = dt.Select("Status = '" + statusFilter.Replace("'", "''") + "'");
                DataTable filtered = dt.Clone();
                foreach (DataRow r in matched)
                {
                    filtered.ImportRow(r);
                }
                return filtered;
            }

            return dt;
        }

        void LoadReport()
        {
            DataTable dt = FetchReportTable();
            GridViewReport.DataSource = dt;
            GridViewReport.DataBind();
            lblReportInfo.Text = "Showing " + dt.Rows.Count + " record(s) from SQL Server";
        }

        protected void BtnGenerate_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        protected void BtnExportCsv_Click(object sender, EventArgs e)
        {
            DataTable dt = FetchReportTable();
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append("\"" + dt.Columns[i].ColumnName.Replace("\"", "\"\"") + "\"");
                if (i < dt.Columns.Count - 1) sb.Append(",");
            }
            sb.AppendLine();

            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string val = row[i] != null ? row[i].ToString() : "";
                    if (val.Length > 0 && (val[0] == '=' || val[0] == '+' || val[0] == '-' || val[0] == '@'))
                    {
                        val = "'" + val;
                    }
                    sb.Append("\"" + val.Replace("\"", "\"\"") + "\"");
                    if (i < dt.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();
            }

            string fileName = "QueueSense_" + ddlReportType.SelectedValue + "_Report.csv";
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=" + fileName);
            Response.Charset = "";
            Response.ContentType = "text/csv";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
}
