using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class ServicesCounters : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Label lblMsg;
        protected global::System.Web.UI.WebControls.DropDownList ddlCat;
        protected global::System.Web.UI.WebControls.CheckBox chkAvail;
        protected global::System.Web.UI.WebControls.TextBox txtdesc;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlFilterCat;
        protected global::System.Web.UI.WebControls.GridView GridViewComparison;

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
                fillCategories();
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new business_bl();
            emp.getcon();
        }

        void fillCategories()
        {
            ds = emp.selectActiveCategories();
            ddlCat.Items.Clear();
            ddlFilterCat.Items.Clear();
            ddlCat.Items.Add(new ListItem("-- General / Select Category --", "0"));
            ddlFilterCat.Items.Add(new ListItem("All Categories", "0"));
            if (ds.Tables.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    ddlCat.Items.Add(new ListItem(r["CategoryName"].ToString(), r["Id"].ToString()));
                    ddlFilterCat.Items.Add(new ListItem(r["CategoryName"].ToString(), r["Id"].ToString()));
                }
            }
        }

        void clear()
        {
            txtcnm.Text = "";
            txtsrv.Text = "";
            txtstf.Text = "";
            txttm.Text = "";
            if (txtdesc != null) txtdesc.Text = "";
            drpst.SelectedIndex = 0;
            if (ddlCat.Items.Count > 0) ddlCat.SelectedIndex = 0;
            if (chkAvail != null) chkAvail.Checked = true;
            ViewState["id"] = null;
        }

        void fillGrid()
        {
            startcon();
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            int catFilter = 0;
            if (ddlFilterCat != null) int.TryParse(ddlFilterCat.SelectedValue, out catFilter);
            string q = txtSearch != null ? txtSearch.Text.Trim() : "";

            GridView1.DataSource = emp.selectCountersByBusiness(bnm, catFilter, q);
            GridView1.DataBind();

            if (GridViewComparison != null)
            {
                GridViewComparison.DataSource = emp.getCategoryWiseServiceComparison(bnm);
                GridViewComparison.DataBind();
            }
        }

        void fillText()
        {
            startcon();
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            ds = emp.selectCounterById(Convert.ToInt32(ViewState["id"]), bnm);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                txtcnm.Text = r["CounterName"].ToString();
                txtsrv.Text = r["ServiceName"].ToString();
                txtstf.Text = r["StaffName"].ToString();
                txttm.Text = r["AvgTime"].ToString();
                if (txtdesc != null && r.Table.Columns.Contains("Description"))
                {
                    txtdesc.Text = r["Description"] != DBNull.Value ? r["Description"].ToString() : "";
                }
                string st = r["Status"].ToString();
                if (drpst.Items.FindByValue(st) != null) drpst.SelectedValue = st;

                string cid = r.Table.Columns.Contains("CategoryId") && r["CategoryId"] != DBNull.Value ? r["CategoryId"].ToString() : "0";
                if (ddlCat.Items.FindByValue(cid) != null) ddlCat.SelectedValue = cid;

                if (chkAvail != null && r.Table.Columns.Contains("IsAvailable") && r["IsAvailable"] != DBNull.Value)
                {
                    chkAvail.Checked = Convert.ToBoolean(r["IsAvailable"]);
                }
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            fillGrid();
        }

        protected void BtnResetFilter_Click(object sender, EventArgs e)
        {
            if (txtSearch != null) txtSearch.Text = "";
            if (ddlFilterCat != null) ddlFilterCat.SelectedIndex = 0;
            fillGrid();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt")
            {
                DataSet dsCheck = emp.selectCounterById(id, bnm);
                if (dsCheck.Tables.Count == 0 || dsCheck.Tables[0].Rows.Count == 0) return;
                ViewState["id"] = id;
                Button1.Text = "Update";
                fillText();
            }
            else if (e.CommandName == "cmd_toggle")
            {
                emp.toggleCounterStatus(id, bnm);
                lblMsg.Text = "Service status updated.";
                fillGrid();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                if (!emp.deleteCounterSafe(id, bnm))
                {
                    lblMsg.Text = "Cannot delete: active waiting/serving tokens exist for this service.";
                    return;
                }
                lblMsg.Text = "Service counter deleted.";
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            if (bnm == "")
            {
                Response.Redirect("~/login.aspx");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtcnm.Text) || string.IsNullOrWhiteSpace(txtsrv.Text))
            {
                lblMsg.Text = "Counter Name and Service Name are required.";
                return;
            }

            int catId = 0;
            if (ddlCat != null) int.TryParse(ddlCat.SelectedValue, out catId);
            bool avail = chkAvail != null && chkAvail.Checked;
            string desc = txtdesc != null ? txtdesc.Text.Trim() : "";

            startcon();
            if (Button1.Text == "Save Counter")
            {
                emp.insertCounter(bnm, txtcnm.Text.Trim(), txtsrv.Text.Trim(), txtstf.Text.Trim(), txttm.Text.Trim(), drpst.SelectedValue, catId, avail, desc);
                lblMsg.Text = "Service counter added.";
            }
            else
            {
                emp.updateCounter(Convert.ToInt32(ViewState["id"]), bnm, txtcnm.Text.Trim(), txtsrv.Text.Trim(), txtstf.Text.Trim(), txttm.Text.Trim(), drpst.SelectedValue, catId, avail, desc);
                lblMsg.Text = "Service counter updated.";
                Button1.Text = "Save Counter";
            }
            clear();
            fillGrid();
        }
    }
}
