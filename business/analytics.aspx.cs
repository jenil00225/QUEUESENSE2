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
        protected global::System.Web.UI.WebControls.TextBox txtFromDate;
        protected global::System.Web.UI.WebControls.TextBox txtToDate;
        protected global::System.Web.UI.WebControls.Label lblTotalTokens;
        protected global::System.Web.UI.WebControls.Label lblTokenBreakdown;
        protected global::System.Web.UI.WebControls.Label lblOnlineWalkin;
        protected global::System.Web.UI.WebControls.Label lblSkippedCancelled;
        protected global::System.Web.UI.WebControls.Label lblAvgWait;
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
        protected global::System.Web.UI.WebControls.GridView GridViewCategoryCompare;

        protected string StatusChartJson = "[0, 0, 0, 0, 0]";
        protected string ServiceLabelsJson = "[]";
        protected string ServiceCountsJson = "[]";

        business_bl biz;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            biz = new business_bl();
            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                loadAnalytics();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            loadAnalytics();
        }

        protected void btnApplyRange_Click(object sender, EventArgs e)
        {
            loadAnalytics();
        }

        protected void btnTodayPreset_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            loadAnalytics();
        }

        protected void btnMonthPreset_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            loadAnalytics();
        }

        void loadAnalytics()
        {
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            string cat = app_security.GetSessionString("cat");

            DateTime parsedFrom, parsedTo;
            DateTime? fromDate = DateTime.TryParse(txtFromDate.Text, out parsedFrom) ? (DateTime?)parsedFrom : null;
            DateTime? toDate = DateTime.TryParse(txtToDate.Text, out parsedTo) ? (DateTime?)parsedTo : null;

            lblBizTitle.Text = Server.HtmlEncode(string.IsNullOrEmpty(bnm) ? "Business" : bnm);

            DataSet bundle = biz.GetAnalyticsBundle(bid, bnm, cat, fromDate, toDate);
            DataTable dtQ = bundle.Tables["Tokens"];

            int total = 0, waiting = 0, serving = 0, completed = 0, skipped = 0, cancelled = 0;
            int onlineCount = 0, walkinCount = 0;
            double waitMinutesSum = 0;
            int waitSamples = 0;
            Dictionary<string, int[]> svcMap = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);

            if (dtQ != null)
            {
                total = dtQ.Rows.Count;
                for (int i = 0; i < dtQ.Rows.Count; i++)
                {
                    DataRow r = dtQ.Rows[i];
                    string st = r["Status"].ToString().Trim();
                    string srv = r["ServiceName"].ToString().Trim();
                    string qType = r["QueueType"].ToString().Trim();
                    if (srv == "") srv = "General";

                    if (qType.Equals("Walk-in", StringComparison.OrdinalIgnoreCase)) walkinCount++;
                    else onlineCount++;

                    if (!svcMap.ContainsKey(srv)) svcMap[srv] = new int[4];
                    svcMap[srv][0]++;

                    if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase)) { waiting++; svcMap[srv][1]++; }
                    else if (st.Equals("Serving", StringComparison.OrdinalIgnoreCase)) { serving++; svcMap[srv][2]++; }
                    else if (st.Equals("Completed", StringComparison.OrdinalIgnoreCase)) { completed++; svcMap[srv][3]++; }
                    else if (st.Equals("Skipped", StringComparison.OrdinalIgnoreCase)) { skipped++; }
                    else if (st.Equals("Cancelled", StringComparison.OrdinalIgnoreCase)) { cancelled++; }

                    if (r["ServingStartedAt"] != DBNull.Value && r["CreatedAt"] != DBNull.Value)
                    {
                        DateTime createdAt = Convert.ToDateTime(r["CreatedAt"]);
                        DateTime startedAt = Convert.ToDateTime(r["ServingStartedAt"]);
                        double diff = (startedAt - createdAt).TotalMinutes;
                        if (diff >= 0 && diff <= 1440)
                        {
                            waitMinutesSum += diff;
                            waitSamples++;
                        }
                    }
                }
            }

            lblTotalTokens.Text = total.ToString();
            lblTokenBreakdown.Text = completed + " Completed • " + waiting + " Waiting • " + serving + " Serving";
            lblOnlineWalkin.Text = onlineCount + " Online / " + walkinCount + " Walk-in";
            lblSkippedCancelled.Text = skipped + " / " + cancelled;

            int avgWaitMin = waitSamples > 0 ? (int)Math.Round(waitMinutesSum / waitSamples) : 0;
            lblAvgWait.Text = avgWaitMin + " min";
            int compRate = total > 0 ? (int)Math.Round((completed * 100.0) / total) : 0;
            lblCompletionRate.Text = compRate + "%";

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

            lblTopService.Text = Server.HtmlEncode(topSvcName);
            lblTopServiceSub.Text = topSvcCount > 0
                ? (topSvcCount + " token(s) requested for this service.")
                : "No queue tokens recorded in this range.";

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

            StatusChartJson = "[" + waiting + ", " + serving + ", " + completed + ", " + skipped + ", " + cancelled + "]";
            ServiceLabelsJson = ToJsonStringArray(svcLabels);
            ServiceCountsJson = "[" + string.Join(", ", svcCounts) + "]";

            DataTable dtCnt = bundle.Tables["Counters"];
            lblCountersCount.Text = (dtCnt != null ? dtCnt.Rows.Count : 0) + " Counter(s)";

            DataTable dtRev = bundle.Tables["Reviews"];
            double sumRating = 0;
            int revCount = 0;
            if (dtRev != null)
            {
                for (int i = 0; i < dtRev.Rows.Count; i++)
                {
                    double rVal;
                    if (double.TryParse(dtRev.Rows[i]["Rating"].ToString(), out rVal))
                    {
                        sumRating += rVal;
                        revCount++;
                    }
                }
            }
            double avg = revCount > 0 ? Math.Round(sumRating / revCount, 1) : 0.0;
            lblAvgRating.Text = avg.ToString("0.0") + " ★";
            lblReviewCount.Text = revCount + " Review(s)";
            lblFeedbackInsight.Text = revCount > 0 ? (avg.ToString("0.0") + " ★ Average") : "No Reviews Yet";
            lblFeedbackInsightSub.Text = revCount > 0
                ? ("Based on " + revCount + " customer review(s).")
                : "Encourage visitors to rate their queue experience.";

            DataTable dtCrd = bundle.Tables["Crowd"];
            if (dtCrd != null && dtCrd.Rows.Count > 0)
            {
                lblCrowdLevel.Text = Server.HtmlEncode(dtCrd.Rows[0]["CrowdLevel"].ToString());
                lblOccupancy.Text = Server.HtmlEncode(dtCrd.Rows[0]["CurrentOccupancy"] + " / " + dtCrd.Rows[0]["MaxCapacity"]);
            }
            else
            {
                lblCrowdLevel.Text = "Normal";
                lblOccupancy.Text = "0 / 0";
            }

            GridViewCategoryCompare.DataSource = bundle.Tables["CategoryCompare"];
            GridViewCategoryCompare.DataBind();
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
