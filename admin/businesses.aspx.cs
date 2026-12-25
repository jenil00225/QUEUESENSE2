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
    public partial class Businesses : System.Web.UI.Page
    {
        business_bl emp;
        category_bl cat_Bl;
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;
        string path, fnm;

        private CrystalDecisions.CrystalReports.Engine.ReportDocument cr = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
        static string Crypath = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillcombo();
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new business_bl();
            emp.getcon();

            cat_Bl = new category_bl();
            cat_Bl.getcon();
        }

        void imageupload()
        {
            fnm = "";
            if (flpimg.HasFile)
            {
                path = Path.GetExtension(flpimg.FileName).ToLower();
                if (path == ".png" || path == ".jpg" || path == ".jpeg" || path == ".webp" || path == ".gif")
                {
                    string folder = Server.MapPath("~/image_upload/");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }
                    string fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + Path.GetFileName(flpimg.FileName).Replace(" ", "_");
                    fnm = "image_upload/" + fileName;
                    flpimg.SaveAs(Server.MapPath("~/" + fnm));
                }
                else
                {
                    Response.Write("<script>alert('Please select .PNG or .JPG file');</script>");
                }
            }
        }

        void fillcombo()
        {
            con = emp.getcon();
            da = new SqlDataAdapter("select * from Category", con);
            ds = new DataSet();
            da.Fill(ds);
            ddlcat.Items.Clear();
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                ddlcat.Items.Add(ds.Tables[0].Rows[i]["CategoryName"].ToString());
            }
        }

        void clear()
        {
            txtnm.Text = "";
            if (ddlcat.Items.Count > 0) ddlcat.SelectedIndex = 0;
            txtfnm.Text = "";
            txtphn.Text = "";
            txteml.Text = "";
            txtaddr.Text = "";
            txtcap.Text = "";
            txtopen.Text = "";
            txtclose.Text = "";
            drpst.SelectedIndex = 0;
            ViewState["pass"] = null;
            ViewState["img"] = null;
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
            txtfnm.Text = ds.Tables[0].Rows[0]["FullName"].ToString();
            txtphn.Text = ds.Tables[0].Rows[0]["Phone"].ToString();
            txteml.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            txtnm.Text = ds.Tables[0].Rows[0]["BusinessName"].ToString();

            string catVal = ds.Tables[0].Rows[0]["Category"].ToString();
            if (ddlcat.Items.FindByValue(catVal) != null)
            {
                ddlcat.SelectedValue = catVal;
            }
            else if (catVal != "")
            {
                ddlcat.Items.Add(new ListItem(catVal, catVal));
                ddlcat.SelectedValue = catVal;
            }

            txtaddr.Text = ds.Tables[0].Rows[0]["Address"].ToString();
            txtcap.Text = ds.Tables[0].Rows[0]["Capacity"].ToString();
            txtopen.Text = ds.Tables[0].Rows[0]["OpenTime"].ToString();
            txtclose.Text = ds.Tables[0].Rows[0]["CloseTime"].ToString();
            ViewState["pass"] = ds.Tables[0].Rows[0]["Password"].ToString();
            ViewState["img"] = ds.Tables[0].Rows[0]["Image"].ToString();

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
            con = emp.getcon();
            imageupload();
            int cid = 0;
            if (ddlcat.SelectedItem != null)
            {
                string safeCat = ddlcat.SelectedItem.Text.Replace("'", "''");
                da = new SqlDataAdapter("select Id from Category where CategoryName='" + safeCat + "'", con);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ViewState["cid"] = ds.Tables[0].Rows[0][0].ToString();
                    cid = Convert.ToInt32(ViewState["cid"]);
                }
            }

            if (Button1.Text == "Save" || Button1.Text == "Save Business")
            {
                emp.insert(
                    cid,
                    txtfnm.Text,
                    txtphn.Text,
                    txteml.Text,
                    txtnm.Text,
                    ddlcat.SelectedValue,
                    txtaddr.Text,
                    txtcap.Text,
                    txtopen.Text,
                    txtclose.Text,
                    "12345",
                    drpst.SelectedValue,
                    fnm
                );
                clear();
                fillGrid();
            }
            else
            {
                string pass = ViewState["pass"] != null ? ViewState["pass"].ToString() : "12345";
                string img = (fnm != "") ? fnm : (ViewState["img"] != null ? ViewState["img"].ToString() : "");
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    cid,
                    txtfnm.Text,
                    txtphn.Text,
                    txteml.Text,
                    txtnm.Text,
                    ddlcat.SelectedValue,
                    txtaddr.Text,
                    txtcap.Text,
                    txtopen.Text,
                    txtclose.Text,
                    pass,
                    drpst.SelectedValue,
                    img
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                notif.insert("business", txtnm.Text, "Account Status: " + drpst.SelectedValue, "Admin updated your business account status to " + drpst.SelectedValue + ".", drpst.SelectedValue == "Active" ? "success" : "warning");

                clear();
                fillGrid();
                Button1.Text = "Save Business";
            }
        }

        protected void btnDownloadReport_Click(object sender, EventArgs e)
        {
            generateCrystalReport();
        }

        void generateCrystalReport()
        {
            con = emp.getcon();
            da = new SqlDataAdapter("select * from Business", con);
            ds = new DataSet();
            da.Fill(ds);
            string s = Server.MapPath("~/business_data.xml");
            ds.WriteXmlSchema(s);

            Crypath = Server.MapPath("~/BusinessReport.rpt");
            cr.Load(Crypath);
            cr.SetDataSource(ds.Tables[0]);
            cr.Refresh();
            cr.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "Businesses_Report");
            cr.Close();
            cr.Dispose();
        }
    }
}
