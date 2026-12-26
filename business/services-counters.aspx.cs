using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class ServicesCounters : System.Web.UI.Page
    {
        business_bl emp;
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
                fillCategories();
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new business_bl();
        }

        void fillCategories()
        {
            ds = emp.GetActiveCategories();
            ddlCategory.Items.Clear();
            ddlFilterCat.Items.Clear();
            ddlFilterCat.Items.Add(new ListItem("All Categories", "All"));

            if (ds.Tables.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string name = ds.Tables[0].Rows[i]["CategoryName"].ToString();
                    ddlCategory.Items.Add(new ListItem(name, name));
                    ddlFilterCat.Items.Add(new ListItem(name, name));
                }
            }

            string bizCat = app_security.GetSessionString("cat");
            if (!string.IsNullOrEmpty(bizCat) && ddlCategory.Items.FindByValue(bizCat) != null)
            {
                ddlCategory.SelectedValue = bizCat;
            }
        }

        void clear()
        {
            txtcnm.Text = "";
            txtsrv.Text = "";
            txtstf.Text = "";
            txttm.Text = "";
            drpst.SelectedIndex = 0;
            ViewState["id"] = null;
        }

        void fillGrid()
        {
            startcon();
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            string catFilter = ddlFilterCat.SelectedValue ?? "All";
            GridView1.DataSource = emp.GetCountersByBusiness(bid, bnm, catFilter);
            GridView1.DataBind();
        }

        protected void ddlFilterCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillGrid();
        }

        void fillText()
        {
            startcon();
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            DataRow r = emp.GetCounterByIdOwned(Convert.ToInt32(ViewState["id"]), bid, bnm);
            if (r == null)
            {
                lblMsg.Text = "Unauthorized service/counter selection.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                clear();
                return;
            }

            txtcnm.Text = r["CounterName"].ToString();
            txtsrv.Text = r["ServiceName"].ToString();
            txtstf.Text = r["StaffName"].ToString();

            string dur = r["DurationMinutes"] != DBNull.Value ? r["DurationMinutes"].ToString() : Regex.Replace(r["AvgTime"].ToString(), @"[^0-9]", "");
            txttm.Text = string.IsNullOrEmpty(dur) ? "15" : dur;

            string cname = r["CategoryName"] != DBNull.Value ? r["CategoryName"].ToString() : "";
            if (!string.IsNullOrEmpty(cname) && ddlCategory.Items.FindByValue(cname) != null)
            {
                ddlCategory.SelectedValue = cname;
            }

            string st = r["Status"].ToString();
            if (drpst.Items.FindByValue(st) != null)
            {
                drpst.SelectedValue = st;
            }
            else
            {
                drpst.SelectedValue = "Inactive";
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
                Button1.Text = "Update";
                fillText();
            }
            else if (e.CommandName == "cmd_toggle")
            {
                if (!emp.ToggleCounterStatusOwned(id, bid, bnm))
                {
                    lblMsg.Text = "Unauthorized operation.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                }
                fillGrid();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                if (!emp.DeleteCounterOwned(id, bid, bnm))
                {
                    lblMsg.Text = "Unauthorized delete rejected.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                }
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");

            if (string.IsNullOrWhiteSpace(txtcnm.Text) || string.IsNullOrWhiteSpace(txtsrv.Text) || string.IsNullOrWhiteSpace(txtstf.Text))
            {
                lblMsg.Text = "Counter name, service name, and staff name are required.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int durationMin;
            string digits = Regex.Replace(txttm.Text ?? "", @"[^0-9]", "");
            if (!int.TryParse(digits, out durationMin) || durationMin <= 0 || durationMin > 480)
            {
                lblMsg.Text = "Please enter valid service duration in minutes (1 to 480).";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int? editId = (Button1.Text == "Update" && ViewState["id"] != null)
                ? (int?)Convert.ToInt32(ViewState["id"])
                : null;

            emp.SaveCounterOwned(
                editId,
                bid,
                bnm,
                ddlCategory.SelectedValue ?? "",
                txtcnm.Text.Trim(),
                txtsrv.Text.Trim(),
                txtstf.Text.Trim(),
                durationMin,
                drpst.SelectedValue);

            lblMsg.ForeColor = System.Drawing.Color.Teal;
            lblMsg.Text = editId.HasValue ? "Service counter updated." : "Service counter saved.";
            Button1.Text = "Save Counter";
            clear();
            fillGrid();
        }
    }
}
