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
    public partial class Reviews : System.Web.UI.Page
    {
        review_bl emp;
        business_bl biz;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillBusiness();
                if (Session["name"] != null)
                {
                    txtunm.Text = Session["name"].ToString();
                }
                else if (Session["unm"] != null)
                {
                    txtunm.Text = Session["unm"].ToString();
                }
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new review_bl();
            emp.getcon();

            biz = new business_bl();
            biz.getcon();
        }

        void fillBusiness()
        {
            ds = biz.selectActiveExplore();
            if (ds.Tables[0].Rows.Count == 0)
            {
                ds = biz.select();
            }
            if (ds.Tables[0].Rows.Count > 0)
            {
                drpbiz.DataSource = ds;
                drpbiz.DataTextField = "BusinessName";
                drpbiz.DataValueField = "BusinessName";
                drpbiz.DataBind();
            }
            else
            {
                drpbiz.Items.Clear();
            }
        }

        void clear()
        {
            txtunm.Text = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
            drpbiz.SelectedIndex = 0;
            drprt.SelectedIndex = 0;
            txtcmt.Text = "";
        }

        void fillGrid()
        {
            startcon();
            string uName = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
            if (uName != "")
            {
                GridView1.DataSource = emp.selectbyUser(uName);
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
            string bnm = ds.Tables[0].Rows[0]["BusinessName"].ToString();
            if (drpbiz.Items.FindByValue(bnm) != null)
            {
                drpbiz.SelectedValue = bnm;
            }
            txtunm.Text = ds.Tables[0].Rows[0]["UserName"].ToString();
            string rt = ds.Tables[0].Rows[0]["Rating"].ToString();
            if (drprt.Items.FindByValue(rt) != null)
            {
                drprt.SelectedValue = rt;
            }
            txtcmt.Text = ds.Tables[0].Rows[0]["Comment"].ToString();
            ViewState["rpl"] = ds.Tables[0].Rows[0]["Reply"].ToString();
        }

        bool isOwnedByCurrentUser(int id)
        {
            string uName = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
            if (uName == "") return false;
            DataSet dsCheck = emp.selectbyId(id);
            if (dsCheck.Tables.Count == 0 || dsCheck.Tables[0].Rows.Count == 0) return false;
            string owner = dsCheck.Tables[0].Rows[0]["UserName"].ToString().Trim();
            return owner.Equals(uName.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                if (!isOwnedByCurrentUser(id)) return;
                ViewState["id"] = id;
                Button1.Text = "Update Review";
                fillText();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                if (!isOwnedByCurrentUser(id)) return;
                ViewState["id"] = id;
                emp.delete(id);
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (txtunm.Text == "" || txtcmt.Text == "")
            {
                lblMsg.Text = "Please enter your name and review comment.";
                return;
            }

            if (Button1.Text == "Submit Review")
            {
                emp = new review_bl();
                emp.getcon();
                emp.insert(
                    drpbiz.SelectedValue,
                    txtunm.Text,
                    drprt.SelectedValue,
                    txtcmt.Text,
                    "Pending"
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                notif.insert("business", drpbiz.SelectedValue, "New Customer Review", txtunm.Text + " rated your business " + drprt.SelectedValue + " stars.", "info");

                lblMsg.Text = "Review submitted successfully!";
                clear();
                fillGrid();
            }
            else
            {
                string reply = ViewState["rpl"] != null ? ViewState["rpl"].ToString() : "Pending";
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    drpbiz.SelectedValue,
                    txtunm.Text,
                    drprt.SelectedValue,
                    txtcmt.Text,
                    reply
                );
                lblMsg.Text = "Review updated successfully!";
                clear();
                fillGrid();
                Button1.Text = "Submit Review";
            }
        }
    }
}
