using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Business
{
    public partial class Analytics : Page
    {
        protected global::System.Web.UI.WebControls.Label lblTotalTokens;
        protected global::System.Web.UI.WebControls.Label lblTokenBreakdown;
        protected global::System.Web.UI.WebControls.Label lblCompletionRate;
        protected global::System.Web.UI.WebControls.Label lblCountersCount;
        protected global::System.Web.UI.WebControls.Label lblAvgRating;
        protected global::System.Web.UI.WebControls.Label lblReviewCount;
        protected global::System.Web.UI.WebControls.Label lblCrowdLevel;
        protected global::System.Web.UI.WebControls.Label lblOccupancy;
        protected global::System.Web.UI.WebControls.Label lblBizTitle;
        protected global::System.Web.UI.WebControls.Label lblTopService;
        protected global::System.Web.UI.WebControls.Label lblTopServiceSub;
        protected global::System.Web.UI.WebControls.Label lblQueueAdvice;
        protected global::System.Web.UI.WebControls.Label lblQueueAdviceSub;
        protected global::System.Web.UI.WebControls.Label lblFeedbackInsight;
        protected global::System.Web.UI.WebControls.Label lblFeedbackInsightSub;
        protected global::System.Web.UI.WebControls.GridView GridViewServices;

        protected string StatusChartJson = "[0, 0, 0, 0]";
        protected string ServiceLabelsJson = "[]";
        protected string ServiceCountsJson = "[]";

        business_bl biz;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["role"] == null || Session["role"].ToString() != "business")
            {
                Response.Redirect("~/login.aspx");
                return;
            }
            if (Session["unm"] != null)
            {
                biz = new business_bl();
                biz.getcon();
                ds = biz.selectbyEmail(Session["unm"].ToString());
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Session["name"] = ds.Tables[0].Rows[0]["BusinessName"].ToString();
                }
            }

            if (!IsPostBack)
            {
                loadAnalytics();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            loadAnalytics();
        }

        void loadAnalytics()
        {
            string bnm = Session["name"] != null ? Session["name"].ToString() : "";
            lblBizTitle.Text = bnm != "" ? bnm : "Business";

            biz = new business_bl();
            biz.getcon();

            // 1. Queue Metrics & Service Breakdown via business_bl
            DataSet dsQ = biz.selectQueueByBusiness(bnm);

            int total = 0, waiting = 0, serving = 0, completed = 0, cancelled = 0, online = 0, walkin = 0;
            Dictionary<string, int[]> svcMap = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);

            if (dsQ.Tables.Count > 0)
            {
                DataTable dtQ = dsQ.Tables[0];
                total = dtQ.Rows.Count;
                for (int i = 0; i < dtQ.Rows.Count; i++)
                {
                    string st = dtQ.Rows[i]["Status"].ToString().Trim();
                    string srv = dtQ.Rows[i]["ServiceName"].ToString().Trim();
                    string src = dtQ.Columns.Contains("TokenSource") && dtQ.Rows[i]["TokenSource"] != DBNull.Value
                        ? dtQ.Rows[i]["TokenSource"].ToString().Trim() : "Online";
                    if (src.Equals("Walk-In", StringComparison.OrdinalIgnoreCase)) walkin++; else online++;
                    if (srv == "") srv = "General";

                    if (!svcMap.ContainsKey(srv))
                    {
                        svcMap[srv] = new int[4];
                    }
                    svcMap[srv][0]++;

                    if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase))
                    {
                        waiting++;
                        svcMap[srv][1]++;
                    }
                    else if (st.Equals("Serving", StringComparison.OrdinalIgnoreCase))
                    {
                        serving++;
                        svcMap[srv][2]++;
                    }
                    else if (st.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        completed++;
                        svcMap[srv][3]++;
                    }
                    else if (st.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) || st.Equals("Skipped", StringComparison.OrdinalIgnoreCase))
                    {
                        cancelled++;
                    }
                }
            }

            lblTotalTokens.Text = total.ToString();
            lblTokenBreakdown.Text = completed + " Completed • " + waiting + " Waiting • " + serving + " Serving • " + online + " Online / " + walkin + " Walk-In";
            int compRate = total > 0 ? (int)Math.Round((completed * 100.0) / total) : 0;
            lblCompletionRate.Text = compRate + "%";

            // Build Service-wise DataTable + Chart Arrays
            DataTable dtSvc = new DataTable();
            dtSvc.Columns.Add("ServiceName", typeof(string));
            dtSvc.Columns.Add("TotalCount", typeof(int));
            dtSvc.Columns.Add("WaitingCount", typeof(int));
            dtSvc.Columns.Add("ServingCount", typeof(int));
            dtSvc.Columns.Add("CompletedCount", typeof(int));

            string topSvcName = "No Data Yet";
            int topSvcCount = 0;
            List<string> svcLabels = new List<string>();
            List<int> svcCounts = new List<int>();

            foreach (KeyValuePair<string, int[]> kv in svcMap)
            {
                dtSvc.Rows.Add(kv.Key, kv.Value[0], kv.Value[1], kv.Value[2], kv.Value[3]);
                svcLabels.Add(kv.Key);
                svcCounts.Add(kv.Value[0]);
                if (kv.Value[0] > topSvcCount)
                {
                    topSvcCount = kv.Value[0];
                    topSvcName = kv.Key;
                }
            }

            GridViewServices.DataSource = dtSvc;
            GridViewServices.DataBind();

            lblTopService.Text = topSvcName;
            lblTopServiceSub.Text = topSvcCount > 0
                ? (topSvcCount + " token(s) requested for this service.")
                : "No queue tokens recorded yet for this business.";

            if (waiting > 5)
            {
                lblQueueAdvice.Text = "High Queue Load (" + waiting + " Waiting)";
                lblQueueAdviceSub.Text = "Consider opening an additional counter to speed up service.";
            }
            else if (waiting > 0)
            {
                lblQueueAdvice.Text = waiting + " Token(s) Waiting";
                lblQueueAdviceSub.Text = "Queue flow is healthy and manageable.";
            }
            else
            {
                lblQueueAdvice.Text = "All Caught Up";
                lblQueueAdviceSub.Text = "No waiting customers right now.";
            }

            StatusChartJson = "[" + waiting + ", " + serving + ", " + completed + ", " + cancelled + "]";
            ServiceLabelsJson = ToJsonStringArray(svcLabels);
            ServiceCountsJson = "[" + string.Join(", ", svcCounts) + "]";

            // 2. Counters Count via business_bl
            DataSet dsCnt = biz.selectCountersByBusiness(bnm);
            int counterCount = dsCnt.Tables.Count > 0 ? dsCnt.Tables[0].Rows.Count : 0;
            lblCountersCount.Text = counterCount + " Configured Service/Counter(s)";

            // 3. Reviews / Average Rating via business_bl
            DataSet dsRev = biz.selectReviewsByBusiness(bnm);
            double sumRating = 0;
            int revCount = 0;
            if (dsRev.Tables.Count > 0)
            {
                for (int i = 0; i < dsRev.Tables[0].Rows.Count; i++)
                {
                    double rVal;
                    if (double.TryParse(dsRev.Tables[0].Rows[i]["Rating"].ToString(), out rVal))
                    {
                        sumRating += rVal;
                        revCount++;
                    }
                }
            }
            double avg = revCount > 0 ? Math.Round(sumRating / revCount, 1) : 0.0;
            lblAvgRating.Text = avg.ToString("0.0") + " ★";
            lblReviewCount.Text = revCount + " Customer Review(s)";
            lblFeedbackInsight.Text = revCount > 0 ? (avg.ToString("0.0") + " ★ Average") : "No Reviews Yet";
            lblFeedbackInsightSub.Text = revCount > 0
                ? ("Based on " + revCount + " verified customer review(s).")
                : "Encourage customers to rate their queue experience.";

            // 4. Crowd & Occupancy via business_bl
            DataSet dsCrd = biz.selectCrowdByBusiness(bnm);
            if (dsCrd.Tables.Count > 0 && dsCrd.Tables[0].Rows.Count > 0)
            {
                string lvl = dsCrd.Tables[0].Rows[0]["CrowdLevel"].ToString();
                string occ = dsCrd.Tables[0].Rows[0]["CurrentOccupancy"].ToString();
                string cap = dsCrd.Tables[0].Rows[0]["MaxCapacity"].ToString();
                lblCrowdLevel.Text = lvl;
                lblOccupancy.Text = occ + " / " + cap + " Occupancy";
            }
            else
            {
                lblCrowdLevel.Text = "Normal";
                lblOccupancy.Text = "No crowd log updated yet";
            }
        }

        string ToJsonStringArray(List<string> items)
        {
            StringBuilder sb = new StringBuilder("[");
            for (int i = 0; i < items.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append("\"").Append(HttpUtility.JavaScriptStringEncode(items[i])).Append("\"");
            }
            sb.Append("]");
            return sb.ToString();
        }
    }
}
