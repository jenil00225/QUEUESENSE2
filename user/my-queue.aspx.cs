using System;
using System.Data;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class MyQueue : System.Web.UI.Page
    {
        user_bl emp;
        DataSet ds;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                fillBusiness();
                if (!string.IsNullOrWhiteSpace(Request.QueryString["biz"]))
                {
                    if (drpbiz.Items.FindByValue(Request.QueryString["biz"]) != null)
                    {
                        drpbiz.SelectedValue = Request.QueryString["biz"];
                    }
                    pnlBookToken.Visible = true;
                }
                else
                {
                    pnlBookToken.Visible = false;
                }
                fillServices();
                txtcnm.Text = app_security.GetSessionString("name");
                txtcnm.ReadOnly = true;
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new user_bl();
        }

        void fillBusiness()
        {
            ds = emp.GetActiveBusinesses();
            drpbiz.Items.Clear();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                drpbiz.DataSource = ds;
                drpbiz.DataTextField = "BusinessName";
                drpbiz.DataValueField = "BusinessName";
                drpbiz.DataBind();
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
                ds = emp.GetBusinessCounters(selectedBiz);
                if (ds.Tables.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        string st = ds.Tables[0].Rows[i]["Status"].ToString();
                        bool isActive = ds.Tables[0].Rows[i]["IsActive"] == DBNull.Value || Convert.ToBoolean(ds.Tables[0].Rows[i]["IsActive"]);
                        if (st.Equals("Active", StringComparison.OrdinalIgnoreCase) && isActive)
                        {
                            addServiceUnique(ds.Tables[0].Rows[i]["ServiceName"].ToString());
                        }
                    }
                }
            }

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
            txtcnm.Text = app_security.GetSessionString("name");
            if (drpbiz.Items.Count > 0) drpbiz.SelectedIndex = 0;
            fillServices();
            ViewState["id"] = null;
            Button1.Text = "Book Queue Token";
        }

        void fillGrid()
        {
            startcon();
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            GridView1.DataSource = emp.GetUserQueues(uid, uName);
            GridView1.DataBind();

            GridViewCrowd.DataSource = emp.GetAllCrowdRecords();
            GridViewCrowd.DataBind();
        }

        void fillText()
        {
            startcon();
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            DataRow row = emp.GetUserQueueByIdOwned(Convert.ToInt32(ViewState["id"]), uid, uName);
            if (row == null)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Unauthorized token access blocked.";
                clear();
                return;
            }

            string bnm = row["BusinessName"].ToString();
            if (drpbiz.Items.FindByValue(bnm) != null)
            {
                drpbiz.SelectedValue = bnm;
            }
            fillServices();
            string srv = row["ServiceName"].ToString();
            addServiceUnique(srv);
            if (drpsrv.Items.FindByValue(srv) != null)
            {
                drpsrv.SelectedValue = srv;
            }
            txtcnm.Text = uName;
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt")
            {
                ViewState["id"] = id;
                Button1.Text = "Update Token";
                pnlBookToken.Visible = true;
                fillText();
            }
            else if (e.CommandName == "cmd_cancel" || e.CommandName == "cmd_dlt")
            {
                string errMsg;
                if (emp.CancelTokenOwned(id, uid, uName, out errMsg))
                {
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Queue token cancelled.";
                }
                else
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = Server.HtmlEncode(errMsg);
                }
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");

            if (drpbiz.SelectedValue == null || string.IsNullOrWhiteSpace(drpbiz.SelectedValue))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "No active business available for booking.";
                return;
            }

            if (Button1.Text == "Book Queue Token")
            {
                string tokenNo, errMsg;
                if (emp.BookOnlineToken(uid, uName, drpbiz.SelectedValue, drpsrv.SelectedValue, out tokenNo, out errMsg))
                {
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Token " + Server.HtmlEncode(tokenNo) + " booked successfully!";
                    clear();
                }
                else
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = Server.HtmlEncode(errMsg);
                }
                fillGrid();
            }
            else if (ViewState["id"] != null)
            {
                string errMsg;
                if (emp.UpdateOwnedService(Convert.ToInt32(ViewState["id"]), uid, uName, drpbiz.SelectedValue, drpsrv.SelectedValue, out errMsg))
                {
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Token updated successfully!";
                    clear();
                }
                else
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = Server.HtmlEncode(errMsg);
                }
                fillGrid();
            }
        }
    }
}
