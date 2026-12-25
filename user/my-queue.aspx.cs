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
    public partial class MyQueue : System.Web.UI.Page
    {
        queue_bl emp;
        business_bl biz;
        counter_bl cnt;
        crowd_bl crd;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillBusiness();
                if (Request.QueryString["biz"] != null && drpbiz.Items.FindByValue(Request.QueryString["biz"]) != null)
                {
                    drpbiz.SelectedValue = Request.QueryString["biz"];
                }
                fillServices();
                if (Session["name"] != null)
                {
                    txtcnm.Text = Session["name"].ToString();
                }
                else if (Session["unm"] != null)
                {
                    txtcnm.Text = Session["unm"].ToString();
                }
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new queue_bl();
            emp.getcon();

            biz = new business_bl();
            biz.getcon();

            cnt = new counter_bl();
            cnt.getcon();

            crd = new crowd_bl();
            crd.getcon();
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

        void addServiceUnique(string serviceName)
        {
            string val = (serviceName ?? "").Trim();
            if (val == "") return;

            foreach (ListItem item in drpsrv.Items)
            {
                if (item.Value.Equals(val, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
            drpsrv.Items.Add(val);
        }

        void fillServices()
        {
            drpsrv.Items.Clear();

            string selectedBiz = drpbiz.SelectedValue;
            if (!string.IsNullOrEmpty(selectedBiz))
            {
                ds = cnt.selectbyBusiness(selectedBiz);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string st = ds.Tables[0].Rows[i]["Status"].ToString();
                    if (st.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                        addServiceUnique(ds.Tables[0].Rows[i]["ServiceName"].ToString());
                    }
                }
            }

            // Common counters/services available for every business
            string[] commonServices = {
                "Cashier",
                "Billing & Insurance Desk",
                "General Inquiry & Help Desk",
                "Document Verification"
            };
            foreach (string csrv in commonServices)
            {
                addServiceUnique(csrv);
            }
        }

        protected void drpbiz_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillServices();
        }

        void clear()
        {
            txtcnm.Text = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
            if (drpbiz.Items.Count > 0) drpbiz.SelectedIndex = 0;
            fillServices();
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

            GridViewCrowd.DataSource = crd.select();
            GridViewCrowd.DataBind();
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
            fillServices();
            string srv = ds.Tables[0].Rows[0]["ServiceName"].ToString();
            addServiceUnique(srv);
            if (drpsrv.Items.FindByValue(srv) != null)
            {
                drpsrv.SelectedValue = srv;
            }
            txtcnm.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            ViewState["tkn"] = ds.Tables[0].Rows[0]["TokenNumber"].ToString();
            ViewState["st"] = ds.Tables[0].Rows[0]["Status"].ToString();
            ViewState["tm"] = ds.Tables[0].Rows[0]["JoinedTime"].ToString();
        }

        bool isOwnedByCurrentUser(int id)
        {
            string uName = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "");
            if (uName == "") return false;
            DataSet dsCheck = emp.selectbyId(id);
            if (dsCheck.Tables.Count == 0 || dsCheck.Tables[0].Rows.Count == 0) return false;
            string owner = dsCheck.Tables[0].Rows[0]["CustomerName"].ToString().Trim();
            return owner.Equals(uName.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                if (!isOwnedByCurrentUser(id)) return;
                ViewState["id"] = id;
                Button1.Text = "Update Token";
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
            if (Button1.Text == "Book Queue Token")
            {
                emp = new queue_bl();
                emp.getcon();
                ds = emp.select();
                int nextNo = 101;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    nextNo = 101 + Convert.ToInt32(ds.Tables[0].Rows[0]["Id"]);
                }
                string prefix = "T-";
                try
                {
                    settings_bl st = new settings_bl();
                    st.getcon();
                    DataSet dsSt = st.select();
                    if (dsSt.Tables.Count > 0 && dsSt.Tables[0].Rows.Count > 0)
                    {
                        string dbPrefix = dsSt.Tables[0].Rows[0]["TokenPrefix"].ToString().Trim();
                        if (dbPrefix != "") prefix = dbPrefix;
                    }
                }
                catch { }
                string tokenNo = prefix + nextNo.ToString();
                string joinedTime = DateTime.Now.ToString("hh:mm tt");

                emp.insert(
                    tokenNo,
                    txtcnm.Text,
                    drpbiz.SelectedValue,
                    drpsrv.SelectedValue,
                    "Waiting",
                    joinedTime
                );

                notification_bl notif = new notification_bl();
                notif.getcon();
                notif.insert("user", txtcnm.Text, "Queue Token Generated", "Token " + tokenNo + " booked at " + drpbiz.SelectedValue + " (" + drpsrv.SelectedValue + ").", "success");
                notif.insert("business", drpbiz.SelectedValue, "New Customer in Queue", txtcnm.Text + " joined queue with Token " + tokenNo + " for " + drpsrv.SelectedValue + ".", "info");

                lblMsg.Text = "Token " + tokenNo + " booked successfully!";
                clear();
                fillGrid();
            }
            else
            {
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    ViewState["tkn"].ToString(),
                    txtcnm.Text,
                    drpbiz.SelectedValue,
                    drpsrv.SelectedValue,
                    ViewState["st"].ToString(),
                    ViewState["tm"].ToString()
                );
                lblMsg.Text = "Token updated successfully!";
                clear();
                fillGrid();
                Button1.Text = "Book Queue Token";
            }
        }
    }
}
