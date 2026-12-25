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
        /// Returns false with an informational message if the .rpt template has not been created yet.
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

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataSet ds = new DataSet();
            da.Fill(ds);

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
