using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Reviews : Page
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
                txtunm.Text = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] as string ?? "");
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
            txtunm.Text = Session["name"] != null ? Session["name"].ToString() : (Session["unm"] as string ?? "");
            if (drpbiz.Items.Count > 0) drpbiz.SelectedIndex = 0;
            drprt.SelectedIndex = 0;
            txtcmt.Text = "";
            ViewState["id"] = null;
            Button1.Text = "Submit Review";
        }

        void fillGrid()
        {
            string uEmail = Session["unm"] as string ?? "";
            int uid = getUserId();
            var emp = new review_bl();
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
            var emp = new review_bl();

            if (e.CommandName == "cmd_edt")
            {
                DataRow row = emp.selectByIdForUser(id, uid, uEmail);
                if (row == null)
                {
                    ShowMsg("You are not authorized to edit that review.", false);
                    return;
                }
                ViewState["id"] = id;
                string bnm = row["BusinessName"].ToString();
                if (drpbiz.Items.FindByValue(bnm) != null) drpbiz.SelectedValue = bnm;
                string rt = row["Rating"].ToString();
                if (drprt.Items.FindByValue(rt) != null) drprt.SelectedValue = rt;
                txtcmt.Text = row["Comment"].ToString();
                Button1.Text = "Update Review";
            }
            else if (e.CommandName == "cmd_dlt")
            {
                bool ok = emp.deleteForUser(id, uid, uEmail);
                ShowMsg(ok ? "Review deleted." : "You are not authorized to delete that review.", ok);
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

            string comment = (txtcmt.Text ?? "").Trim();
            if (drpbiz.SelectedValue == null || drpbiz.SelectedValue == "" || comment.Length < 3)
            {
                ShowMsg("Please select an active business and enter a review comment.", false);
                return;
            }

            string uEmail = Session["unm"] as string ?? "";
            string uName = Session["name"] != null ? Session["name"].ToString() : uEmail;
            int uid = getUserId();
            var emp = new review_bl();

            if (Button1.Text == "Submit Review")
            {
                emp.insertForUser(uid, uEmail, drpbiz.SelectedValue, uName, drprt.SelectedValue, comment);

                var notif = new notification_bl();
                notif.insert("business", drpbiz.SelectedValue, "New Customer Review", uName + " rated your business " + drprt.SelectedValue + " stars.", "info");

                ShowMsg("Review submitted successfully!", true);
                clear();
                fillGrid();
            }
            else if (ViewState["id"] != null)
            {
                int id = Convert.ToInt32(ViewState["id"]);
                bool ok = emp.updateForUser(id, uid, uEmail, drpbiz.SelectedValue, drprt.SelectedValue, comment);
                ShowMsg(ok ? "Review updated successfully!" : "You are not authorized to update that review.", ok);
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
