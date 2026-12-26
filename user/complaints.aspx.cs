using System;
using System.Data;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Complaints : System.Web.UI.Page
    {
        complaint_bl emp;
        business_bl biz;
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
                txtcmp.Text = app_security.GetSessionString("name");
                txtcmp.ReadOnly = true;
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new complaint_bl();
            biz = new business_bl();
        }

        void fillBusiness()
        {
            ds = biz.selectActiveExplore();
            drpbiz.Items.Clear();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                drpbiz.DataSource = ds;
                drpbiz.DataTextField = "BusinessName";
                drpbiz.DataValueField = "BusinessName";
                drpbiz.DataBind();
            }
        }

        void clear()
        {
            if (drpbiz.Items.Count > 0) drpbiz.SelectedIndex = 0;
            txtcmp.Text = app_security.GetSessionString("name");
            txtiss.Text = "";
            drppri.SelectedIndex = 0;
            ViewState["id"] = null;
        }

        void fillGrid()
        {
            startcon();
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            GridView1.DataSource = emp.selectbyUserOwned(uid, uName);
            GridView1.DataBind();
        }

        void fillText()
        {
            startcon();
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            DataRow row = emp.selectByIdOwned(Convert.ToInt32(ViewState["id"]), uid, uName);
            if (row == null)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Unauthorized complaint access blocked.";
                clear();
                return;
            }

            string vn = row["Venue"].ToString();
            if (drpbiz.Items.FindByValue(vn) != null) drpbiz.SelectedValue = vn;
            txtcmp.Text = uName;
            txtiss.Text = row["Issue"].ToString();
            if (drppri.Items.FindByValue(row["Priority"].ToString()) != null) drppri.SelectedValue = row["Priority"].ToString();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt")
            {
                ViewState["id"] = id;
                Button1.Text = "Update Complaint";
                fillText();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                if (!emp.deleteOwned(id, uid, uName))
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Unauthorized delete rejected.";
                }
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            string issueText = (txtiss.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(issueText))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Please describe the issue before submitting.";
                return;
            }

            if (Button1.Text == "Submit Complaint")
            {
                emp.insert(drpbiz.SelectedValue, uName, issueText, drppri.SelectedValue, "Pending", uid > 0 ? (int?)uid : null);

                notification_bl notif = new notification_bl();
                notif.insert("business", drpbiz.SelectedValue, "New Complaint Filed", uName + " raised a " + drppri.SelectedValue + " priority complaint.", "warning");
                notif.insert("admin", "Superadmin", "New User Complaint", uName + " filed a complaint against " + drpbiz.SelectedValue + ".", "warning");

                lblMsg.ForeColor = System.Drawing.Color.Green;
                lblMsg.Text = "Complaint submitted successfully! Admin will review it shortly.";
                clear();
                fillGrid();
            }
            else if (ViewState["id"] != null)
            {
                if (emp.updateOwned(Convert.ToInt32(ViewState["id"]), uid, uName, drpbiz.SelectedValue, issueText, drppri.SelectedValue))
                {
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Complaint updated successfully!";
                    Button1.Text = "Submit Complaint";
                    clear();
                }
                else
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Unauthorized update rejected.";
                }
                fillGrid();
            }
        }
    }
}
