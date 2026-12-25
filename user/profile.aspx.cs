using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense.User
{
    public partial class Profile : System.Web.UI.Page
    {
        register_bl regi;
        string path, fnm;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillText();
            }
        }

        void startcon()
        {
            regi = new register_bl();
            regi.getcon();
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

        void fillText()
        {
            startcon();
            if (Session["unm"] != null)
            {
                ds = regi.selectbyEmail(Session["unm"].ToString());
            }
            else
            {
                ds = regi.select();
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["id"] = ds.Tables[0].Rows[0]["Id"].ToString();
                txtnm.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                txteml.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                txtmbl.Text = ds.Tables[0].Rows[0]["Phone"].ToString();
                txtpass.Text = ds.Tables[0].Rows[0]["Password"].ToString();
                string imgPath = ds.Tables[0].Rows[0]["Image"].ToString();
                ViewState["img"] = imgPath;
                if (imgPath != "")
                {
                    imgProfile.ImageUrl = "~/" + imgPath;
                    imgProfile.Visible = true;
                }
                else
                {
                    imgProfile.Visible = false;
                }
                if (Session["unm"] != null)
                {
                    Session["name"] = txtnm.Text;
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (ViewState["id"] != null)
            {
                imageUpload();
                if (fnm == "" && ViewState["img"] != null)
                {
                    fnm = ViewState["img"].ToString();
                }
                regi.update(
                    Convert.ToInt32(ViewState["id"]),
                    txtnm.Text,
                    txteml.Text,
                    txtmbl.Text,
                    txtpass.Text,
                    fnm
                );
                if (Session["unm"] != null)
                {
                    Session["unm"] = txteml.Text;
                    Session["name"] = txtnm.Text;
                }
                lblMsg.Text = "Profile updated successfully in SQL database!";
                fillText();
            }
            else
            {
                lblMsg.Text = "No user record found. Please register or login first.";
            }
        }
    }
}
