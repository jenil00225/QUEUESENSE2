using System;
using System.Data;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class QueueManagement : System.Web.UI.Page
    {
        business_bl emp;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (!IsPostBack)
            {
                txtbnm.Text = app_security.GetSessionString("name");
                txtbnm.ReadOnly = true;
                fillServices();
                refreshPauseState();
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new business_bl();
        }

        void fillServices()
        {
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            DataSet dsCnt = emp.GetCountersByBusiness(bid, bnm);
            ddlService.Items.Clear();

            if (dsCnt.Tables.Count > 0)
            {
                for (int i = 0; i < dsCnt.Tables[0].Rows.Count; i++)
                {
                    string srv = dsCnt.Tables[0].Rows[i]["ServiceName"].ToString().Trim();
                    string st = dsCnt.Tables[0].Rows[i]["Status"].ToString().Trim();
                    if (st.Equals("Active", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(srv) && ddlService.Items.FindByValue(srv) == null)
                    {
                        ddlService.Items.Add(new ListItem(srv, srv));
                    }
                }
            }

            if (ddlService.Items.FindByValue("General Consultation") == null)
            {
                ddlService.Items.Add(new ListItem("General Inquiry & Help Desk", "General Inquiry & Help Desk"));
            }
        }

        void refreshPauseState()
        {
            int bid = app_security.GetSessionId("bid");
            bool paused = emp.IsQueuePaused(bid);
            btnTogglePause.Text = paused ? "Resume Queue" : "Pause Queue";
            lblQueueState.Text = paused ? "Queue Paused" : "Queue Accepting";
            lblQueueState.CssClass = paused ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-low";
        }

        void clear()
        {
            txttkn.Text = "";
            txtcnm.Text = "";
            txtbnm.Text = app_security.GetSessionString("name");
            if (ddlService.Items.Count > 0) ddlService.SelectedIndex = 0;
            drpst.SelectedIndex = 0;
            ViewState["id"] = null;
            Button1.Text = "Issue Walk-In Token";
            btnCancelEdit.Visible = false;
        }

        void fillGrid()
        {
            startcon();
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            GridView1.DataSource = emp.GetQueuesByBusiness(bid, bnm, ddlFilterStatus.SelectedValue, ddlFilterType.SelectedValue);
            GridView1.DataBind();
        }

        protected void Filters_Changed(object sender, EventArgs e)
        {
            fillGrid();
        }

        protected void btnTogglePause_Click(object sender, EventArgs e)
        {
            int bid = app_security.GetSessionId("bid");
            bool currentlyPaused = emp.IsQueuePaused(bid);
            emp.SetQueuePaused(bid, !currentlyPaused);
            refreshPauseState();
            ShowStatus(!currentlyPaused ? "Queue bookings paused." : "Queue resumed and accepting visitors.", false);
        }

        protected void btnCallNext_Click(object sender, EventArgs e)
        {
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            string calledToken, err;
            if (emp.CallNextToken(bid, bnm, out calledToken, out err))
            {
                ShowStatus("Now serving token " + Server.HtmlEncode(calledToken) + ".", false);
            }
            else
            {
                ShowStatus(Server.HtmlEncode(err), true);
            }
            fillGrid();
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            clear();
        }

        void fillText()
        {
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            DataRow r = emp.GetQueueByIdOwned(Convert.ToInt32(ViewState["id"]), bid, bnm);
            if (r == null)
            {
                ShowStatus("Unauthorized queue record selected.", true);
                clear();
                return;
            }

            txttkn.Text = r["TokenNumber"].ToString();
            txtcnm.Text = r["CustomerName"].ToString();
            txtbnm.Text = r["BusinessName"].ToString();

            string srv = r["ServiceName"].ToString();
            if (ddlService.Items.FindByValue(srv) == null && !string.IsNullOrEmpty(srv))
            {
                ddlService.Items.Add(new ListItem(srv, srv));
            }
            if (ddlService.Items.FindByValue(srv) != null)
            {
                ddlService.SelectedValue = srv;
            }

            string st = r["Status"].ToString();
            if (drpst.Items.FindByValue(st) != null)
            {
                drpst.SelectedValue = st;
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt")
            {
                ViewState["id"] = id;
                Button1.Text = "Update Token";
                btnCancelEdit.Visible = true;
                fillText();
                return;
            }
            if (e.CommandName == "cmd_dlt")
            {
                if (!emp.DeleteQueueOwned(id, bid, bnm))
                {
                    ShowStatus("Unauthorized delete rejected.", true);
                }
                else
                {
                    ShowStatus("Queue record removed.", false);
                }
                clear();
                fillGrid();
                return;
            }

            string nextStatus = null;
            if (e.CommandName == "cmd_serve" || e.CommandName == "cmd_recall") nextStatus = "Serving";
            else if (e.CommandName == "cmd_complete") nextStatus = "Completed";
            else if (e.CommandName == "cmd_skip") nextStatus = "Skipped";
            else if (e.CommandName == "cmd_cancel") nextStatus = "Cancelled";

            if (nextStatus != null)
            {
                string err;
                if (emp.UpdateQueueStatusOwned(id, bid, bnm, nextStatus, null, null, out err))
                {
                    ShowStatus("Token status updated to " + nextStatus + ".", false);
                }
                else
                {
                    ShowStatus(Server.HtmlEncode(err), true);
                }
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            string customerName = (txtcnm.Text ?? "").Trim();
            string serviceName = ddlService.SelectedValue ?? "General";

            if (Button1.Text == "Issue Walk-In Token")
            {
                string newToken, err;
                if (emp.GenerateWalkInToken(bid, bnm, customerName, serviceName, out newToken, out err))
                {
                    ShowStatus("Walk-in token " + Server.HtmlEncode(newToken) + " issued for " + Server.HtmlEncode(customerName) + ".", false);
                    clear();
                }
                else
                {
                    ShowStatus(Server.HtmlEncode(err), true);
                }
                fillGrid();
            }
            else if (ViewState["id"] != null)
            {
                if (string.IsNullOrWhiteSpace(customerName))
                {
                    ShowStatus("Customer name is required.", true);
                    return;
                }

                string err;
                if (emp.UpdateQueueStatusOwned(Convert.ToInt32(ViewState["id"]), bid, bnm, drpst.SelectedValue, serviceName, customerName, out err))
                {
                    ShowStatus("Token updated successfully.", false);
                    clear();
                }
                else
                {
                    ShowStatus(Server.HtmlEncode(err), true);
                }
                fillGrid();
            }
        }

        void ShowStatus(string message, bool isError)
        {
            lblMsg.Text = message;
            lblMsg.Visible = true;
            lblMsg.CssClass = isError
                ? "block p-3 rounded-lg text-xs font-medium border bg-rose-50 border-rose-200 text-rose-800"
                : "block p-3 rounded-lg text-xs font-medium border bg-emerald-50 border-emerald-200 text-emerald-800";
        }
    }
}
