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
    public partial class QueueManagement : System.Web.UI.Page
    {
        queue_bl emp;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                if (Session["name"] != null && Session["name"].ToString() != "")
                {
                    txtbnm.Text = Session["name"].ToString();
                    txtbnm.ReadOnly = true;
                }
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new queue_bl();
            emp.getcon();
        }

        void clear()
        {
            txttkn.Text = "";
            txtcnm.Text = "";
            txtbnm.Text = (Session["name"] != null && Session["name"].ToString() != "") ? Session["name"].ToString() : "";
            txtsrv.Text = "";
            drpst.SelectedIndex = 0;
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
            txttkn.Text = ds.Tables[0].Rows[0]["TokenNumber"].ToString();
            txtcnm.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtbnm.Text = ds.Tables[0].Rows[0]["BusinessName"].ToString();
            txtsrv.Text = ds.Tables[0].Rows[0]["ServiceName"].ToString();
            string st = ds.Tables[0].Rows[0]["Status"].ToString();
            if (drpst.Items.FindByValue(st) != null)
            {
                drpst.SelectedValue = st;
            }
            ViewState["tm"] = ds.Tables[0].Rows[0]["JoinedTime"].ToString();
        }

        bool isOwnedByCurrentBusiness(int id)
        {
            string bName = Session["name"] != null ? Session["name"].ToString().Trim() : "";
            if (bName == "") return false;
            DataSet dsCheck = emp.selectbyId(id);
            if (dsCheck.Tables.Count == 0 || dsCheck.Tables[0].Rows.Count == 0) return false;
            string owner = dsCheck.Tables[0].Rows[0]["BusinessName"].ToString().Trim();
            return owner.Equals(bName, StringComparison.OrdinalIgnoreCase);
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                if (!isOwnedByCurrentBusiness(id)) return;
                ViewState["id"] = id;
                Button1.Text = "Update";
                fillText();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                if (!isOwnedByCurrentBusiness(id)) return;
                ViewState["id"] = id;
                emp.delete(id);
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Button1.Text == "Save Token")
            {
                emp = new queue_bl();
                emp.getcon();
                emp.insert(
                    txttkn.Text,
                    txtcnm.Text,
                    txtbnm.Text,
                    txtsrv.Text,
                    drpst.SelectedValue,
                    DateTime.Now.ToString("hh:mm tt")
                );
                clear();
                fillGrid();
            }
            else
            {
                string joinedTime = ViewState["tm"] != null ? ViewState["tm"].ToString() : DateTime.Now.ToString("hh:mm tt");
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    txttkn.Text,
                    txtcnm.Text,
                    txtbnm.Text,
                    txtsrv.Text,
                    drpst.SelectedValue,
                    joinedTime
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                string tp = drpst.SelectedValue == "Serving" || drpst.SelectedValue == "Completed" ? "success" : "info";
                notif.insert("user", txtcnm.Text, "Queue Status: " + drpst.SelectedValue, "Your Token " + txttkn.Text + " at " + txtbnm.Text + " (" + txtsrv.Text + ") is now " + drpst.SelectedValue + ".", tp);

                clear();
                fillGrid();
                Button1.Text = "Save Token";
            }
        }
    }
}
