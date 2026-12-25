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
    public partial class Reviews : System.Web.UI.Page
    {
        review_bl emp;
        DataSet ds;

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
            emp = new review_bl();
            emp.getcon();
        }

        void clear()
        {
            txtbnm.Text = "";
            txtunm.Text = "";
            txtrt.Text = "";
            txtcmt.Text = "";
            drprpl.SelectedIndex = 0;
            ViewState["id"] = null;
        }

        void fillGrid()
        {
            startcon();
            if (Session["name"] != null && Session["name"].ToString() != "")
            {
                GridView1.DataSource = emp.selectbyBusiness(Session["name"].ToString());
            }
            else
            {
                GridView1.DataSource = emp.select();
            }
            GridView1.DataBind();
        }

        void fillText()
        {
            startcon();
            ds = emp.selectbyId(Convert.ToInt32(ViewState["id"]));
            txtbnm.Text = ds.Tables[0].Rows[0]["BusinessName"].ToString();
            txtunm.Text = ds.Tables[0].Rows[0]["UserName"].ToString();
            txtrt.Text = ds.Tables[0].Rows[0]["Rating"].ToString();
            txtcmt.Text = ds.Tables[0].Rows[0]["Comment"].ToString();
            string rpl = ds.Tables[0].Rows[0]["Reply"].ToString();
            if (drprpl.Items.FindByValue(rpl) != null)
            {
                drprpl.SelectedValue = rpl;
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                ViewState["id"] = e.CommandArgument;
                fillText();
                lblMsg.Text = "";
            }
            else
            {
                int id = Convert.ToInt32(e.CommandArgument);
                ViewState["id"] = id;
                emp.delete(Convert.ToInt16(ViewState["id"]));
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (ViewState["id"] != null)
            {
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    txtbnm.Text,
                    txtunm.Text,
                    txtrt.Text,
                    txtcmt.Text,
                    drprpl.SelectedValue
                );
                lblMsg.Text = "Reply updated as '" + drprpl.SelectedValue + "'!";
                clear();
                fillGrid();
            }
            else
            {
                lblMsg.Text = "Please click 'Reply' on a customer review below first.";
            }
        }
    }
}
