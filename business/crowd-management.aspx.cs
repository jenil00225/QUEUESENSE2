using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class CrowdManagement : System.Web.UI.Page
    {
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
            txtocc.Text = "";
            txtcap.Text = "";
        }

        void fillGrid()
        {
            startcon();
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            GridView1.DataSource = emp.selectCrowdByBusiness(bnm);
            GridView1.DataBind();
        }

        void fillText()
        {
            startcon();
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            ds = emp.selectCrowdById(Convert.ToInt32(ViewState["id"]), bnm);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                txtocc.Text = ds.Tables[0].Rows[0]["CurrentOccupancy"].ToString();
                txtcap.Text = ds.Tables[0].Rows[0]["MaxCapacity"].ToString();
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                DataSet dsCheck = emp.selectCrowdById(id, bnm);
                if (dsCheck.Tables.Count == 0 || dsCheck.Tables[0].Rows.Count == 0) return;
                ViewState["id"] = id;
                Button1.Text = "Update Crowd";
                fillText();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                emp.deleteCrowd(id, bnm);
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
            startcon();

            int occVal = 0, capVal = 0;
            int.TryParse(txtocc.Text.Trim(), out occVal);
            int.TryParse(txtcap.Text.Trim(), out capVal);
            string lvl = emp.calculateCrowdLevelFromSettings(occVal, capVal);

            if (Button1.Text == "Broadcast Crowd Status")
            {
                emp.insertCrowd(bnm, txtocc.Text.Trim(), txtcap.Text.Trim(), lvl);
                clear();
                fillGrid();
            }
            else
            {
                emp.updateCrowd(Convert.ToInt32(ViewState["id"]), bnm, txtocc.Text.Trim(), txtcap.Text.Trim(), lvl);
                clear();
                fillGrid();
                Button1.Text = "Broadcast Crowd Status";
            }
        }
    }
}
