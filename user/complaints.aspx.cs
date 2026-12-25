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
    public partial class Complaints : System.Web.UI.Page
    {
        complaint_bl emp;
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
                    txtcmp.Text = Session["name"].ToString();
                }
                else if (Session["unm"] != null)
                {
                    txtcmp.Text = Session["unm"].ToString();
                }
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new complaint_bl();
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
            if (drpbiz.Items.Count > 0)
            {
                drpbiz.SelectedIndex = 0;
            }
            txtcmp.Text = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
            txtiss.Text = "";
            drppri.SelectedIndex = 0;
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
            string vn = ds.Tables[0].Rows[0]["Venue"].ToString();
            if (drpbiz.Items.FindByValue(vn) != null)
            {
                drpbiz.SelectedValue = vn;
            }
            txtcmp.Text = ds.Tables[0].Rows[0]["Complainant"].ToString();
            txtiss.Text = ds.Tables[0].Rows[0]["Issue"].ToString();
            drppri.SelectedValue = ds.Tables[0].Rows[0]["Priority"].ToString();
        }

        bool isOwnedByCurrentUser(int id)
        {
            string uName = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
            if (uName == "") return false;
            DataSet dsCheck = emp.selectbyId(id);
            if (dsCheck.Tables.Count == 0 || dsCheck.Tables[0].Rows.Count == 0) return false;
            string owner = dsCheck.Tables[0].Rows[0]["Complainant"].ToString().Trim();
            return owner.Equals(uName.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                if (!isOwnedByCurrentUser(id)) return;
                ViewState["id"] = id;
                Button1.Text = "Update Complaint";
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
            if (Button1.Text == "Submit Complaint")
            {
                emp = new complaint_bl();
                emp.getcon();
                emp.insert(
                    drpbiz.SelectedValue,
                    txtcmp.Text,
                    txtiss.Text,
                    drppri.SelectedValue,
                    "Pending"
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                notif.insert("business", drpbiz.SelectedValue, "New Complaint Filed", txtcmp.Text + " raised a " + drppri.SelectedValue + " priority complaint.", "warning");
                notif.insert("admin", "Superadmin", "New User Complaint", txtcmp.Text + " filed a complaint against " + drpbiz.SelectedValue + ".", "warning");

                lblMsg.Text = "Complaint submitted successfully! Admin will review it shortly.";
                clear();
                fillGrid();
            }
            else
            {
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    drpbiz.SelectedValue,
                    txtcmp.Text,
                    txtiss.Text,
                    drppri.SelectedValue,
                    "Pending"
                );
                lblMsg.Text = "Complaint updated successfully!";
                clear();
                fillGrid();
                Button1.Text = "Submit Complaint";
            }
        }
    }
}
