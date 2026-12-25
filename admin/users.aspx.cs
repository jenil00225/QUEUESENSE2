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
    public partial class Users : System.Web.UI.Page
    {
        register_bl regi;
        string path, fnm;
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;

        private CrystalDecisions.CrystalReports.Engine.ReportDocument cr = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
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
            regi = new register_bl();
            con = regi.getcon();
        }

        void imageUpload()
        {
            fnm = "";
            if (flpimg.HasFile)
            {
                path = Path.GetExtension(flpimg.FileName);
                if (path == ".png" || path == ".jpg")
                {
                    fnm = "image_upload/" + flpimg.FileName;
                    flpimg.SaveAs(Server.MapPath("~/" + fnm));
                }
                else
                {
                    Response.Write("Please select only png or jpg file");
                }
            }
        }

        void clear()
        {
            txtnm.Text = "";
            txteml.Text = "";
            txtmbl.Text = "";
            txtpass.Text = "";
            ViewState["img"] = null;
        }

        void fillGrid()
        {
            startcon();
            GridView1.DataSource = regi.select();
            GridView1.DataBind();
        }

        void fillText()
        {
            startcon();
            ds = regi.selectbyId(Convert.ToInt32(ViewState["id"]));
            txtnm.Text = ds.Tables[0].Rows[0]["Name"].ToString();
            txteml.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            txtmbl.Text = ds.Tables[0].Rows[0]["Phone"].ToString();
            txtpass.Text = ds.Tables[0].Rows[0]["Password"].ToString();
            ViewState["img"] = ds.Tables[0].Rows[0]["Image"].ToString();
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
                regi.delete(Convert.ToInt16(ViewState["id"]));
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Button1.Text == "Save" || Button1.Text == "Save User")
            {
                imageUpload();
                regi = new register_bl();
                regi.getcon();
                regi.insert(txtnm.Text, txteml.Text, txtmbl.Text, txtpass.Text, fnm);
                clear();
                fillGrid();
            }
            else
            {
                imageUpload();
                if (fnm == "" && ViewState["img"] != null)
                {
                    fnm = ViewState["img"].ToString();
                }
                regi.update(Convert.ToInt32(ViewState["id"]), txtnm.Text, txteml.Text, txtmbl.Text, txtpass.Text, fnm);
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
            con = regi.getcon();
            da = new SqlDataAdapter("select * from Register", con);
            ds = new DataSet();
            da.Fill(ds);
            string s = Server.MapPath("~/users_data.xml");
            ds.WriteXmlSchema(s);

            Crypath = Server.MapPath("~/UsersReport.rpt");
            cr.Load(Crypath);
            cr.SetDataSource(ds.Tables[0]);
            cr.Refresh();
            cr.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "Users_Report");
            cr.Close();
            cr.Dispose();
        }
    }
}
