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
    public partial class ServicesCounters : System.Web.UI.Page
    {
        counter_bl emp;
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
            emp = new counter_bl();
            emp.getcon();
        }

        void clear()
        {
            txtcnm.Text = "";
            txtsrv.Text = "";
            txtstf.Text = "";
            txttm.Text = "";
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
            txtcnm.Text = ds.Tables[0].Rows[0]["CounterName"].ToString();
            txtsrv.Text = ds.Tables[0].Rows[0]["ServiceName"].ToString();
            txtstf.Text = ds.Tables[0].Rows[0]["StaffName"].ToString();
            txttm.Text = ds.Tables[0].Rows[0]["AvgTime"].ToString();
            string st = ds.Tables[0].Rows[0]["Status"].ToString();
            if (drpst.Items.FindByValue(st) != null)
            {
                drpst.SelectedValue = st;
            }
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
            string bnm = Session["name"] != null ? Session["name"].ToString() : "City Care Hospital";
            if (Button1.Text == "Save Counter")
            {
                emp = new counter_bl();
                emp.getcon();
                emp.insert(
                    bnm,
                    txtcnm.Text,
                    txtsrv.Text,
                    txtstf.Text,
                    txttm.Text,
                    drpst.SelectedValue
                );
                clear();
                fillGrid();
            }
            else
            {
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    bnm,
                    txtcnm.Text,
                    txtsrv.Text,
                    txtstf.Text,
                    txttm.Text,
                    drpst.SelectedValue
                );
                clear();
                fillGrid();
                Button1.Text = "Save Counter";
            }
        }
    }
}
