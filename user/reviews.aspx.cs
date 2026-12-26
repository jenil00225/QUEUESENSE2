using System;
using System.Data;
using System.Web.UI.WebControls;

namespace QueueSense.User
{
    public partial class Reviews : System.Web.UI.Page
    {
        review_bl emp;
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
                txtunm.Text = app_security.GetSessionString("name");
                txtunm.ReadOnly = true;
                fillGrid();
            }
        }

        void startcon()
        {
            emp = new review_bl();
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
            txtunm.Text = app_security.GetSessionString("name");
            if (drpbiz.Items.Count > 0) drpbiz.SelectedIndex = 0;
            drprt.SelectedIndex = 0;
            txtcmt.Text = "";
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
                lblMsg.Text = "Unauthorized review access blocked.";
                clear();
                return;
            }

            string bnm = row["BusinessName"].ToString();
            if (drpbiz.Items.FindByValue(bnm) != null) drpbiz.SelectedValue = bnm;
            txtunm.Text = uName;
            string rt = row["Rating"].ToString();
            if (drprt.Items.FindByValue(rt) != null) drprt.SelectedValue = rt;
            txtcmt.Text = row["Comment"].ToString();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int uid = app_security.GetSessionId("uid");
            string uName = app_security.GetSessionString("name");
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt")
            {
                ViewState["id"] = id;
                Button1.Text = "Update Review";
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
            string comment = (txtcmt.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(comment))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Please enter your review comment.";
                return;
            }

            if (Button1.Text == "Submit Review")
            {
                emp.insert(drpbiz.SelectedValue, uName, drprt.SelectedValue, comment, "Pending", uid > 0 ? (int?)uid : null);

                notification_bl notif = new notification_bl();
                notif.insert("business", drpbiz.SelectedValue, "New Customer Review", uName + " rated your business " + drprt.SelectedValue + " stars.", "info");

                lblMsg.ForeColor = System.Drawing.Color.Green;
                lblMsg.Text = "Review submitted successfully!";
                clear();
                fillGrid();
            }
            else if (ViewState["id"] != null)
            {
                if (emp.updateOwned(Convert.ToInt32(ViewState["id"]), uid, uName, drpbiz.SelectedValue, drprt.SelectedValue, comment))
                {
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Review updated successfully!";
                    Button1.Text = "Submit Review";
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
