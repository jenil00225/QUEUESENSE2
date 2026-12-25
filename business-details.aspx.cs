using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class BusinessDetails : Page
    {
        protected global::System.Web.UI.WebControls.DataList DataList1;
        protected global::System.Web.UI.WebControls.Panel pnlNotFound;
        protected global::System.Web.UI.WebControls.Panel pnlServices;
        protected global::System.Web.UI.WebControls.GridView gvServices;
        protected global::System.Web.UI.WebControls.Panel pnlReviews;
        protected global::System.Web.UI.WebControls.Repeater rptReviews;

        private int currentBizId = 0;

        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var master = this.Master as SiteMaster;
            if (master != null) master.ActivePage = "explore";

            int.TryParse(Request.QueryString["id"], out currentBizId);

            if (!IsPostBack)
            {
                loadBusinessDetails();
            }
        }

        void loadBusinessDetails()
        {
            if (currentBizId <= 0)
            {
                pnlNotFound.Visible = true;
                pnlServices.Visible = false;
                pnlReviews.Visible = false;
                return;
            }

            var biz = new business_bl();
            DataSet ds = biz.selectActiveById(currentBizId);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                DataList1.DataSource = null;
                DataList1.DataBind();
                pnlNotFound.Visible = true;
                pnlServices.Visible = false;
                pnlReviews.Visible = false;
                return;
            }

            DataTable dt = ds.Tables[0];
            if (!dt.Columns.Contains("IsQueuePaused")) dt.Columns.Add("IsQueuePaused", typeof(bool));
            if (!dt.Columns.Contains("QueuePausedReason")) dt.Columns.Add("QueuePausedReason", typeof(string));
            dt.Columns.Add("IsFav", typeof(bool));
            dt.Columns.Add("NowServingToken", typeof(string));
            dt.Columns.Add("WaitingCount", typeof(int));
            dt.Columns.Add("EstimatedWaitDisplay", typeof(string));
            dt.Columns.Add("ActiveCounters", typeof(int));

            string uEmail = Session["unm"] as string ?? "";
            bool isUserLoggedIn = uEmail != "" && string.Equals(Session["role"] as string, "user", StringComparison.OrdinalIgnoreCase);
            var fav = isUserLoggedIn ? new favorite_bl() : null;

            DataRow row = dt.Rows[0];
            string bizName = row["BusinessName"].ToString();
            bool isPaused = row["IsQueuePaused"] != DBNull.Value && Convert.ToBoolean(row["IsQueuePaused"]);
            row["IsQueuePaused"] = isPaused;
            row["QueuePausedReason"] = row["QueuePausedReason"] != DBNull.Value ? row["QueuePausedReason"].ToString() : "";
            row["IsFav"] = isUserLoggedIn && fav.isFavorite(uEmail, currentBizId);

            DataRow state = biz.getQueueOperationalState(currentBizId);
            if (state != null)
            {
                row["NowServingToken"] = state["NowServingToken"].ToString();
                row["WaitingCount"] = Convert.ToInt32(state["WaitingCount"]);
                row["EstimatedWaitDisplay"] = state["EstimatedWaitDisplay"].ToString();
                row["ActiveCounters"] = Convert.ToInt32(state["ActiveCounters"]);
            }
            else
            {
                row["NowServingToken"] = "None";
                row["WaitingCount"] = 0;
                row["EstimatedWaitDisplay"] = "N/A";
                row["ActiveCounters"] = 0;
            }

            DataList1.DataSource = dt;
            DataList1.DataBind();
            pnlNotFound.Visible = false;

            // Load active services for this business
            DataTable services = biz.getBusinessActiveServices(currentBizId, bizName);
            gvServices.DataSource = services;
            gvServices.DataBind();
            pnlServices.Visible = true;

            // Load reviews
            var rev = new review_bl();
            DataSet dsRev = rev.selectbyBusiness(bizName);
            if (dsRev.Tables.Count > 0 && dsRev.Tables[0].Rows.Count > 0)
            {
                rptReviews.DataSource = dsRev;
                rptReviews.DataBind();
                pnlReviews.Visible = true;
            }
            else
            {
                pnlReviews.Visible = false;
            }
        }

        protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
                return;

            if (e.CommandName == "cmd_fav")
            {
                if (Session["unm"] == null || !string.Equals(Session["role"] as string, "user", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("login.aspx");
                    return;
                }

                int bizId;
                if (int.TryParse(e.CommandArgument.ToString(), out bizId) && bizId > 0)
                {
                    var fav = new favorite_bl();
                    fav.toggle(Session["unm"].ToString(), bizId);
                }
                loadBusinessDetails();
            }
        }

        protected string BuildServiceBookingUrl(string serviceName)
        {
            if (Session["unm"] != null && string.Equals(Session["role"] as string, "user", StringComparison.OrdinalIgnoreCase))
            {
                return "user/my-queue.aspx?bizId=" + currentBizId + "&srv=" + Server.UrlEncode(serviceName ?? "");
            }
            return "login.aspx";
        }

        protected string RenderHeroImage(object imageObj, object nameObj, object iconObj)
        {
            string img = imageObj != null && imageObj != DBNull.Value ? imageObj.ToString().Trim() : "";
            string name = HttpUtility.HtmlAttributeEncode(nameObj != null ? nameObj.ToString() : "Business");
            string icon = HttpUtility.HtmlEncode(iconObj != null ? iconObj.ToString() : "");
            if (security_email_helper.IsSafeRelativeImagePath(img))
            {
                return "<img src='" + HttpUtility.HtmlAttributeEncode(img) + "' alt='" + name + "' class='w-full h-full object-cover' />";
            }
            return "<span class='text-5xl text-white'>" + icon + "</span>";
        }
    }
}
