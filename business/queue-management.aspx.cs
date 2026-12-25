using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class QueueManagement : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Label lblMsg;
        protected global::System.Web.UI.WebControls.Label lblQueueState;
        protected global::System.Web.UI.WebControls.Button btnCallNext;
        protected global::System.Web.UI.WebControls.Button btnToggleQueue;
        protected global::System.Web.UI.WebControls.DropDownList ddlStatusFilter;

        business_bl emp;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["role"] == null || Session["role"].ToString() != "business")
            {
                Response.Redirect("~/login.aspx");
                return;
            }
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
            emp = new business_bl();
            emp.getcon();
        }

        void clear()
        {
            txttkn.Text = "";
            txtcnm.Text = "";
            txtbnm.Text = Session["name"] != null ? Session["name"].ToString() : "";
            txtsrv.Text = "";
            drpst.SelectedIndex = 0;
            ViewState["id"] = null;
        }

        void fillGrid()
        {
            startcon();
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            string stFilter = ddlStatusFilter != null ? ddlStatusFilter.SelectedValue : "ALL";
            GridView1.DataSource = emp.selectQueueByBusiness(bnm, stFilter);
            GridView1.DataBind();

            bool paused = emp.isQueuePaused(bnm);
            if (btnToggleQueue != null) btnToggleQueue.Text = paused ? "Resume Queue" : "Pause Queue";
            if (lblQueueState != null) lblQueueState.Text = paused ? "Queue Paused" : "Queue Active";
        }

        void fillText()
        {
            startcon();
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            ds = emp.selectQueueById(Convert.ToInt32(ViewState["id"]), bnm);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                txttkn.Text = r["TokenNumber"].ToString();
                txtcnm.Text = r["CustomerName"].ToString();
                txtbnm.Text = r["BusinessName"].ToString();
                txtsrv.Text = r["ServiceName"].ToString();
                string st = r["Status"].ToString();
                if (drpst.Items.FindByValue(st) != null) drpst.SelectedValue = st;
                ViewState["tm"] = r["JoinedTime"].ToString();
            }
        }

        protected void BtnCallNext_Click(object sender, EventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            string actor = Session["unm"] != null ? Session["unm"].ToString() : "";
            startcon();
            string nextTkn = emp.callNextToken(bnm, actor);
            if (nextTkn == "")
            {
                lblMsg.Text = "Queue is currently paused. Resume the queue before calling the next customer.";
            }
            else if (nextTkn == null)
            {
                lblMsg.Text = "No waiting customers in the queue.";
            }
            else
            {
                lblMsg.Text = "Now serving token " + Server.HtmlEncode(nextTkn) + ".";
            }
            fillGrid();
        }

        protected void BtnToggleQueue_Click(object sender, EventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            string actor = Session["unm"] != null ? Session["unm"].ToString() : "";
            startcon();
            bool paused = emp.isQueuePaused(bnm);
            emp.setQueuePauseState(bnm, !paused, actor);
            lblMsg.Text = !paused ? "Queue paused." : "Queue resumed.";
            fillGrid();
        }

        protected void DdlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillGrid();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            string actor = Session["unm"] != null ? Session["unm"].ToString() : "";
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt")
            {
                DataSet dsCheck = emp.selectQueueById(id, bnm);
                if (dsCheck.Tables.Count == 0 || dsCheck.Tables[0].Rows.Count == 0) return;
                ViewState["id"] = id;
                Button1.Text = "Update";
                fillText();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                emp.deleteQueueToken(id, bnm);
                lblMsg.Text = "Token deleted.";
                fillGrid();
            }
            else if (e.CommandName == "cmd_serve")
            {
                emp.updateTokenStatus(id, bnm, "Serving", actor);
                lblMsg.Text = "Token marked Serving.";
                fillGrid();
            }
            else if (e.CommandName == "cmd_complete")
            {
                emp.updateTokenStatus(id, bnm, "Completed", actor);
                lblMsg.Text = "Token completed.";
                fillGrid();
            }
            else if (e.CommandName == "cmd_skip")
            {
                emp.updateTokenStatus(id, bnm, "Skipped", actor);
                lblMsg.Text = "Token skipped.";
                fillGrid();
            }
            else if (e.CommandName == "cmd_recall")
            {
                emp.updateTokenStatus(id, bnm, "Recalled", actor);
                lblMsg.Text = "Token recalled to counter.";
                fillGrid();
            }
            else if (e.CommandName == "cmd_cancel")
            {
                emp.updateTokenStatus(id, bnm, "Cancelled", actor);
                lblMsg.Text = "Token cancelled.";
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            string actor = Session["unm"] != null ? Session["unm"].ToString() : "";
            if (string.IsNullOrWhiteSpace(txtcnm.Text) || string.IsNullOrWhiteSpace(txtsrv.Text))
            {
                lblMsg.Text = "Customer Name and Service are required.";
                return;
            }

            startcon();
            if (Button1.Text == "Issue Walk-In Token" || Button1.Text == "Save Token")
            {
                string tkn = emp.insertTokenAtomic(txtcnm.Text.Trim(), bnm, txtsrv.Text.Trim(), "Walk-In", actor);
                lblMsg.Text = "Walk-In token " + Server.HtmlEncode(tkn) + " issued.";
            }
            else
            {
                string joinedTime = ViewState["tm"] != null ? ViewState["tm"].ToString() : DateTime.Now.ToString("hh:mm tt");
                emp.updateQueueToken(Convert.ToInt32(ViewState["id"]), bnm, txttkn.Text.Trim(), txtcnm.Text.Trim(), txtsrv.Text.Trim(), drpst.SelectedValue, joinedTime);
                lblMsg.Text = "Token updated.";
                Button1.Text = "Issue Walk-In Token";
            }
            clear();
            fillGrid();
        }
    }
}
