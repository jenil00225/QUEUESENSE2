using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace QueueSense.Business
{
    public partial class Profile : System.Web.UI.Page
    {
        business_bl emp;
        category_bl cat_Bl;
        string path, fnm;
        DataSet ds;
        SqlConnection con;
        SqlDataAdapter da;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillCategory();
                fillText();
            }
        }

        void startcon()
        {
            emp = new business_bl();
            emp.getcon();

            cat_Bl = new category_bl();
            cat_Bl.getcon();
        }

        bool imageUpload()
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
                    return true;
                }
                else
                {
                    lblMsg.Text = "Please select only png, jpg, jpeg, webp or gif image file.";
                    return false;
                }
            }
            return true;
        }

        void fillCategory()
        {
            ds = cat_Bl.selectActive();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlcat.DataSource = ds;
                ddlcat.DataTextField = "CategoryName";
                ddlcat.DataValueField = "CategoryName";
                ddlcat.DataBind();
            }
        }

        void fillText()
        {
            startcon();
            if (Session["unm"] != null)
            {
                ds = emp.selectbyEmail(Session["unm"].ToString());
            }
            else
            {
                ds = emp.select();
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["id"] = ds.Tables[0].Rows[0]["Id"].ToString();
                txtfnm.Text = ds.Tables[0].Rows[0]["FullName"].ToString();
                txtphn.Text = ds.Tables[0].Rows[0]["Phone"].ToString();
                txteml.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                txtbnm.Text = ds.Tables[0].Rows[0]["BusinessName"].ToString();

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
                txtpass.Text = ds.Tables[0].Rows[0]["Password"].ToString();
                ViewState["st"] = ds.Tables[0].Rows[0]["Status"].ToString();

                string imgPath = ds.Tables[0].Rows[0]["Image"].ToString();
                ViewState["img"] = imgPath;
                if (imgPath != "")
                {
                    imgBusiness.ImageUrl = "~/" + imgPath;
                    imgBusiness.Visible = true;
                }
                else
                {
                    imgBusiness.Visible = false;
                }

                if (Session["unm"] != null)
                {
                    Session["name"] = txtbnm.Text;
                    Session["cat"] = catVal;
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (ViewState["id"] != null)
            {
                if (!imageUpload())
                {
                    return;
                }
                if (fnm == "" && ViewState["img"] != null)
                {
                    fnm = ViewState["img"].ToString();
                }

                con = emp.getcon();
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

                string st = ViewState["st"] != null && ViewState["st"].ToString() != "" ? ViewState["st"].ToString() : "Active";
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    cid,
                    txtfnm.Text,
                    txtphn.Text,
                    txteml.Text,
                    txtbnm.Text,
                    ddlcat.SelectedValue,
                    txtaddr.Text,
                    txtcap.Text,
                    txtopen.Text,
                    txtclose.Text,
                    txtpass.Text,
                    st,
                    fnm
                );
                if (Session["unm"] != null)
                {
                    Session["unm"] = txteml.Text;
                    Session["name"] = txtbnm.Text;
                    Session["cat"] = ddlcat.SelectedValue;
                }
                lblMsg.Text = "Business profile updated successfully in SQL database!";
                fillText();
            }
            else
            {
                lblMsg.Text = "No business record found. Please register or login as a Business first.";
            }
        }
    }
}
