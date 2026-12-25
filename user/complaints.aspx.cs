using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Complaints : Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillBusiness();
                txtcmp.Text = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] as string ?? "");
                fillGrid();
            }
        }

        int getUserId()
        {
            if (Session["uid"] != null)
            {
                int uid;
                if (int.TryParse(Session["uid"].ToString(), out uid) && uid > 0) return uid;
            }
            string email = Session["unm"] as string ?? "";
            if (!string.IsNullOrEmpty(email))
            {
                var reg = new register_bl();
                DataSet ds = reg.selectbyEmail(email);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int uid = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"]);
                    Session["uid"] = uid;
                    return uid;
                }
            }
            return 0;
        }

        void fillBusiness()
        {
            var biz = new business_bl();
            DataSet ds = biz.selectActiveExplore();
            drpbiz.Items.Clear();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                drpbiz.DataSource = ds;
                drpbiz.DataTextField = "BusinessName";
                drpbiz.DataValueField = "BusinessName";
                drpbiz.DataBind();
            }
            else
            {
                Button1.Enabled = false;
            }
        }

        void clear()
        {
            if (drpbiz.Items.Count > 0) drpbiz.SelectedIndex = 0;
            txtcmp.Text = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] as string ?? "");
            txtiss.Text = "";
            drppri.SelectedIndex = 1;
            ViewState["id"] = null;
            Button1.Text = "Submit Complaint";
        }

        void fillGrid()
        {
            string uEmail = Session["unm"] as string ?? "";
            int uid = getUserId();
            var emp = new complaint_bl();
            GridView1.DataSource = emp.selectByUserAccount(uid, uEmail);
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowMsg("Security verification failed. Please refresh.", false);
                return;
            }

            int id;
            if (!int.TryParse(e.CommandArgument.ToString(), out id) || id <= 0)
                return;

            string uEmail = Session["unm"] as string ?? "";
            int uid = getUserId();
            var emp = new complaint_bl();

            if (e.CommandName == "cmd_edt")
            {
                DataRow row = emp.selectByIdForUser(id, uid, uEmail);
                if (row == null || !row["Status"].ToString().Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    ShowMsg("You can only edit your own pending complaints.", false);
                    return;
                }
                ViewState["id"] = id;
                string vn = row["Venue"].ToString();
                if (drpbiz.Items.FindByValue(vn) != null) drpbiz.SelectedValue = vn;
                txtiss.Text = row["Issue"].ToString();
                string pri = row["Priority"].ToString();
                if (drppri.Items.FindByValue(pri) != null) drppri.SelectedValue = pri;
                Button1.Text = "Update Complaint";
            }
            else if (e.CommandName == "cmd_dlt")
            {
                bool ok = emp.deleteForUser(id, uid, uEmail);
                ShowMsg(ok ? "Complaint deleted." : "You are not authorized to delete that complaint.", ok);
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowMsg("Security verification failed. Please refresh.", false);
                return;
            }

            string issue = (txtiss.Text ?? "").Trim();
            if (drpbiz.SelectedValue == null || drpbiz.SelectedValue == "" || issue.Length < 5)
            {
                ShowMsg("Please select an active business and describe your issue (minimum 5 characters).", false);
                return;
            }

            string uEmail = Session["unm"] as string ?? "";
            string uName = Session["name"] != null ? Session["name"].ToString() : uEmail;
            int uid = getUserId();
            var emp = new complaint_bl();

            if (Button1.Text == "Submit Complaint")
            {
                emp.insertForUser(uid, uEmail, drpbiz.SelectedValue, uName, issue, drppri.SelectedValue);

                var notif = new notification_bl();
                notif.insert("business", drpbiz.SelectedValue, "New Complaint Filed", uName + " raised a " + drppri.SelectedValue + " priority complaint.", "warning");
                notif.insert("admin", "Superadmin", "New User Complaint", uName + " filed a complaint against " + drpbiz.SelectedValue + ".", "warning");

                ShowMsg("Complaint submitted successfully! Admin will review it shortly.", true);
                clear();
                fillGrid();
            }
            else if (ViewState["id"] != null)
            {
                int id = Convert.ToInt32(ViewState["id"]);
                bool ok = emp.updateForUser(id, uid, uEmail, drpbiz.SelectedValue, issue, drppri.SelectedValue);
                ShowMsg(ok ? "Complaint updated successfully!" : "Unable to update complaint (may already be processed or unauthorized).", ok);
                clear();
                fillGrid();
            }
        }

        private void ShowMsg(string message, bool ok)
        {
            lblMsg.Text = HttpUtility.HtmlEncode(message);
            lblMsg.ForeColor = ok ? Color.FromArgb(4, 120, 87) : Color.FromArgb(185, 28, 28);
        }
    }
}
