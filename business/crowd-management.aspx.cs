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
    public partial class CrowdManagement : System.Web.UI.Page
    {
        crowd_bl emp;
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
            emp = new crowd_bl();
            emp.getcon();
        }

        void clear()
        {
            txtocc.Text = "";
            txtcap.Text = "";
        }

        string GetCrowdLevel(string occStr, string capStr)
        {
            int lowPct = 50;
            int highPct = 80;
            try
            {
                settings_bl st = new settings_bl();
                st.getcon();
                DataSet dsSt = st.select();
                if (dsSt.Tables.Count > 0 && dsSt.Tables[0].Rows.Count > 0)
                {
                    int.TryParse(dsSt.Tables[0].Rows[0]["LowCrowdMaxPct"].ToString(), out lowPct);
                    int.TryParse(dsSt.Tables[0].Rows[0]["ModerateCrowdMaxPct"].ToString(), out highPct);
                }
            }
            catch { }

            int occ = 0;
            int cap = 1;
            int.TryParse((occStr ?? "").Trim(), out occ);
            int.TryParse((capStr ?? "").Trim(), out cap);
            if (occ < 0) occ = 0;
            if (cap <= 0) cap = 1;
            double pct = (occ * 100.0) / cap;
            if (pct >= highPct) return "High";
            if (pct >= lowPct) return "Moderate";
            return "Low";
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
            txtocc.Text = ds.Tables[0].Rows[0]["CurrentOccupancy"].ToString();
            txtcap.Text = ds.Tables[0].Rows[0]["MaxCapacity"].ToString();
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
                Button1.Text = "Update Crowd";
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
            string autoLevel = GetCrowdLevel(txtocc.Text, txtcap.Text);
            if (Button1.Text == "Broadcast Crowd Status")
            {
                emp = new crowd_bl();
                emp.getcon();
                emp.insert(
                    bnm,
                    txtocc.Text,
                    txtcap.Text,
                    autoLevel,
                    DateTime.Now.ToString("hh:mm tt")
                );
                clear();
                fillGrid();
            }
            else
            {
                emp.update(
                    Convert.ToInt32(ViewState["id"]),
                    bnm,
                    txtocc.Text,
                    txtcap.Text,
                    autoLevel,
                    DateTime.Now.ToString("hh:mm tt")
                );
                clear();
                fillGrid();
                Button1.Text = "Broadcast Crowd Status";
            }
        }
    }
}
