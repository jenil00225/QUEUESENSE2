using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class Reviews : System.Web.UI.Page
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
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            GridView1.DataSource = emp.selectReviewsByBusiness(bnm);
            GridView1.DataBind();
        }

        void fillText()
        {
            startcon();
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            ds = emp.selectReviewById(Convert.ToInt32(ViewState["id"]), bnm);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                txtbnm.Text = ds.Tables[0].Rows[0]["BusinessName"].ToString();
                txtunm.Text = ds.Tables[0].Rows[0]["UserName"].ToString();
                txtrt.Text = ds.Tables[0].Rows[0]["Rating"].ToString();
                txtcmt.Text = ds.Tables[0].Rows[0]["Comment"].ToString();
                string rpl = ds.Tables[0].Rows[0]["Reply"].ToString();
                if (drprpl.Items.FindByValue(rpl) != null)
                {
                    drprpl.SelectedValue = rpl;
                }
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                DataSet dsCheck = emp.selectReviewById(id, bnm);
                if (dsCheck.Tables.Count == 0 || dsCheck.Tables[0].Rows.Count == 0) return;
                ViewState["id"] = id;
                fillText();
                lblMsg.Text = "";
            }
            else if (e.CommandName == "cmd_dlt")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                emp.deleteReview(id, bnm);
                clear();
                fillGrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            if (ViewState["id"] != null)
            {
                emp.replyToReview(Convert.ToInt32(ViewState["id"]), bnm, drprpl.SelectedValue);
                lblMsg.Text = "Reply updated as '" + Server.HtmlEncode(drprpl.SelectedValue) + "'!";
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
