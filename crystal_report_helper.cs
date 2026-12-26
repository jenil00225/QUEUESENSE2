using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace QueueSense
{
    /// <summary>
    /// Shared Crystal Reports schema generator and PDF export helper.
    /// </summary>
    public static class crystal_report_helper
    {
        /// <summary>
        /// Writes the XML schema from SQL Server and exports the matching Crystal Report as PDF.
        /// Safely disposes both the ReportDocument and SQL connection.
        /// </summary>
        public static bool ExportPdf(
            HttpServerUtility server,
            HttpResponse response,
            SqlConnection con,
            string query,
            string xmlVirtualPath,
            string rptVirtualPath,
            string pdfFileName,
            out string statusMessage)
        {
            statusMessage = string.Empty;

            if (con == null)
            {
                statusMessage = "Database connection is not initialized.";
                return false;
            }

            DataSet ds = new DataSet();
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(ds);
                }
            }
            finally
            {
                if (con.State != ConnectionState.Closed) con.Close();
                con.Dispose();
            }

            string schemaPath = server.MapPath(xmlVirtualPath);
            ds.WriteXmlSchema(schemaPath);

            string rptPath = server.MapPath(rptVirtualPath);
            if (!File.Exists(rptPath))
            {
                statusMessage = "XML schema saved to " + Path.GetFileName(xmlVirtualPath) +
                                ". Add " + Path.GetFileName(rptVirtualPath) +
                                " in Visual Studio Crystal Reports Designer to enable PDF export.";
                return false;
            }

            ReportDocument cr = new ReportDocument();
            try
            {
                cr.Load(rptPath);
                if (ds.Tables.Count > 0)
                {
                    cr.SetDataSource(ds.Tables[0]);
                }
                else
                {
                    cr.SetDataSource(ds);
                }
                cr.Refresh();
                cr.ExportToHttpResponse(ExportFormatType.PortableDocFormat, response, true, pdfFileName);
                return true;
            }
            finally
            {
                cr.Close();
                cr.Dispose();
            }
        }
    }
}
