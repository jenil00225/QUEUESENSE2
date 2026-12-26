using System;
using System.Data;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class Reviews : System.Web.UI.Page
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
            txtbnm.Text = "";
            txtunm.Text = "";
            txtrt.Text = "";
            txtcmt.Text = "";
            drprpl.SelectedIndex = 0;
            ViewState["id"] = null;
        }

        void fillGrid()
        {
            startcon();
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            GridView1.DataSource = emp.GetReviewsByBusiness(bid, bnm);
            GridView1.DataBind();
        }

        void fillText()
        {
            startcon();
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            int revId = Convert.ToInt32(ViewState["id"]);
            DataRow row = emp.GetReviewByIdOwned(revId, bid, bnm);
            if (row == null)
            {
                lblMsg.Text = "Unauthorized review selection.";
                clear();
                return;
            }

            txtbnm.Text = row["BusinessName"].ToString();
            txtunm.Text = row["UserName"].ToString();
            txtrt.Text = row["Rating"].ToString();
            txtcmt.Text = row["Comment"].ToString();
            string rpl = row["Reply"].ToString();
            if (drprpl.Items.FindByValue(rpl) != null)
            {
                drprpl.SelectedValue = rpl;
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
                lblMsg.Text = "";
                fillText();
            }
            else if (e.CommandName == "cmd_dlt")
            {
                if (!emp.DeleteReviewOwned(id, bid, bnm))
                {
                    lblMsg.Text = "Unauthorized review action.";
                }
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (ViewState["id"] != null)
            {
                int bid = app_security.GetSessionId("bid");
                string bnm = app_security.GetSessionString("name");
                int revId = Convert.ToInt32(ViewState["id"]);

                if (emp.ReplyToReviewOwned(revId, bid, bnm, drprpl.SelectedValue))
                {
                    lblMsg.Text = "Reply updated as '" + Server.HtmlEncode(drprpl.SelectedValue) + "'!";
                }
                else
                {
                    lblMsg.Text = "Unauthorized review update rejected.";
                }
                clear();
                fillGrid();
            }
            else
            {
                lblMsg.Text = "Please click 'Reply' on a customer review below first.";
            }
        }
    }
}
