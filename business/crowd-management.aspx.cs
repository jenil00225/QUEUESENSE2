using System;
using System.Data;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class CrowdManagement : System.Web.UI.Page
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
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new business_bl();
        }

        void clear()
        {
            txtocc.Text = "";
            txtcap.Text = "";
            ViewState["id"] = null;
        }

        void fillGrid()
        {
            startcon();
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            emp.SyncCrowdOccupancy(bid, bnm);
            GridView1.DataSource = emp.GetCrowdByBusiness(bid, bnm);
            GridView1.DataBind();

            if (!IsPostBack || ViewState["id"] == null)
            {
                txtocc.Text = emp.GetLiveOccupancyCount(bid, bnm).ToString();
                txtcap.Text = emp.GetBusinessMaxCapacity(bid, bnm).ToString();
            }
        }

        void fillText()
        {
            startcon();
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            DataRow r = emp.GetCrowdByIdOwned(Convert.ToInt32(ViewState["id"]), bid, bnm);
            if (r == null)
            {
                lblMsg.Text = "Unauthorized crowd log selection.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                clear();
                return;
            }
            txtocc.Text = r["CurrentOccupancy"].ToString();
            txtcap.Text = r["MaxCapacity"].ToString();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt")
            {
                ViewState["id"] = id;
                Button1.Text = "Update Crowd";
                fillText();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                if (!emp.DeleteCrowdOwned(id, bid, bnm))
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
            int occ, cap;
            if (!int.TryParse((txtocc.Text ?? "").Trim(), out occ) || occ < 0)
            {
                lblMsg.Text = "Please enter a valid occupancy (0 or greater).";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (!int.TryParse((txtcap.Text ?? "").Trim(), out cap) || cap <= 0)
            {
                lblMsg.Text = "Please enter a valid max capacity (greater than 0).";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            int? editId = (Button1.Text == "Update Crowd" && ViewState["id"] != null)
                ? (int?)Convert.ToInt32(ViewState["id"])
                : null;

            emp.SaveCrowdOwned(editId, bid, bnm, occ, cap);
            lblMsg.ForeColor = System.Drawing.Color.Teal;
            lblMsg.Text = editId.HasValue ? "Crowd occupancy updated." : "Crowd occupancy broadcasted.";
            Button1.Text = "Broadcast Crowd Status";
            clear();
            fillGrid();
        }
    }
}
