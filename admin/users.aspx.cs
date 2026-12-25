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

        protected global::System.Web.UI.WebControls.Label lblImportMsg;

        protected void BtnImportDemo_Click(object sender, EventArgs e)
        {
            int imported = 0, skipped = 0;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                string json;
                using (var wc = new System.Net.WebClient())
                {
                    wc.Encoding = System.Text.Encoding.UTF8;
                    json = wc.DownloadString("https://dummyjson.com/users?limit=50");
                }

                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                var root = serializer.Deserialize<Dictionary<string, object>>(json);
                var users = root["users"] as System.Collections.ArrayList;
                if (users == null)
                {
                    if (lblImportMsg != null) lblImportMsg.Text = "No users returned from DummyJSON.";
                    return;
                }

                startcon();
                foreach (Dictionary<string, object> u in users)
                {
                    string email = u.ContainsKey("email") && u["email"] != null ? u["email"].ToString().Trim() : "";
                    if (email == "") { skipped++; continue; }

                    DataSet dsDup = regi.selectbyEmail(email);
                    if (dsDup.Tables.Count > 0 && dsDup.Tables[0].Rows.Count > 0) { skipped++; continue; }

                    string first = u.ContainsKey("firstName") && u["firstName"] != null ? u["firstName"].ToString() : "";
                    string last = u.ContainsKey("lastName") && u["lastName"] != null ? u["lastName"].ToString() : "";
                    string name = (first + " " + last).Trim();
                    string phone = u.ContainsKey("phone") && u["phone"] != null ? u["phone"].ToString() : "";
                    if (phone.Length > 15) phone = phone.Substring(0, 15);
                    string img = u.ContainsKey("image") && u["image"] != null ? u["image"].ToString() : "";

                    string demoHash = business_bl.HashPassword(Guid.NewGuid().ToString("N"));
                    SqlCommand cmdDemo = new SqlCommand(
                        "INSERT INTO Register(Name, Email, Phone, Password, PasswordHash, Image, IsDemoUser) VALUES(@nm, @em, @pn, '', @ph, @img, 1)", con);
                    cmdDemo.Parameters.AddWithValue("@nm", name);
                    cmdDemo.Parameters.AddWithValue("@em", email);
                    cmdDemo.Parameters.AddWithValue("@pn", phone);
                    cmdDemo.Parameters.AddWithValue("@ph", demoHash);
                    cmdDemo.Parameters.AddWithValue("@img", img);
                    cmdDemo.ExecuteNonQuery();
                    imported++;
                }

                fillGrid();
                if (lblImportMsg != null)
                {
                    lblImportMsg.Text = "DummyJSON import complete: " + imported + " demo user(s) imported, " + skipped + " duplicate/skipped.";
                }
            }
            catch (Exception ex)
            {
                if (lblImportMsg != null) lblImportMsg.Text = "DummyJSON import error: " + Server.HtmlEncode(ex.Message);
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
