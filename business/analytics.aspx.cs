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
        protected global::System.Web.UI.WebControls.Label lblFilterMsg;
        protected global::System.Web.UI.WebControls.Label lblTotalTokens;
        protected global::System.Web.UI.WebControls.Label lblTokenBreakdown;
        protected global::System.Web.UI.WebControls.Label lblServicesCounters;
        protected global::System.Web.UI.WebControls.Label lblOnlineWalkin;
        protected global::System.Web.UI.WebControls.Label lblAvgWait;
        protected global::System.Web.UI.WebControls.Label lblCompletionRate;
        protected global::System.Web.UI.WebControls.Label lblSkippedCount;
        protected global::System.Web.UI.WebControls.Label lblAvgRating;
        protected global::System.Web.UI.WebControls.Label lblReviewCount;
        protected global::System.Web.UI.WebControls.Label lblCrowdLevel;
        protected global::System.Web.UI.WebControls.Label lblOccupancy;
        protected global::System.Web.UI.WebControls.Label lblBizTitle;
        protected global::System.Web.UI.WebControls.Label lblTopService;
        protected global::System.Web.UI.WebControls.Label lblTopServiceSub;
        protected global::System.Web.UI.WebControls.Label lblPeakHour;
        protected global::System.Web.UI.WebControls.Label lblQueueAdviceSub;
        protected global::System.Web.UI.WebControls.Label lblFeedbackInsight;
        protected global::System.Web.UI.WebControls.Label lblFeedbackInsightSub;
        protected global::System.Web.UI.WebControls.GridView GridViewServices;
        protected global::System.Web.UI.WebControls.GridView GridViewRecentActivity;
        protected global::System.Web.UI.WebControls.GridView GridViewCategoryCompare;

        protected string StatusChartJson = "[0, 0, 0, 0, 0]";
        protected string ServiceLabelsJson = "[]";
        protected string ServiceCountsJson = "[]";
        protected string DailyLabelsJson = "[]";
        protected string DailyTotalsJson = "[]";
        protected string DailyCompletedJson = "[]";
        protected string HourlyLabelsJson = "[]";
        protected string HourlyCountsJson = "[]";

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

        protected void btnWeekPreset_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = DateTime.Today.AddDays(-6).ToString("yyyy-MM-dd");
            txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            loadAnalytics();
        }

        protected void btnMonthPreset_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            loadAnalytics();
        }

        protected void btnThisMonthPreset_Click(object sender, EventArgs e)
        {
            DateTime first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            txtFromDate.Text = first.ToString("yyyy-MM-dd");
            txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            loadAnalytics();
        }

        void loadAnalytics()
        {
            lblFilterMsg.Text = "";
            int bid = app_security.GetSessionId("bid");
            string bnm = app_security.GetSessionString("name");
            string cat = app_security.GetSessionString("cat");

            if (bid <= 0)
            {
                Response.Redirect("~/login.aspx", true);
                return;
            }

            DateTime parsedFrom, parsedTo;
            DateTime? fromDate = DateTime.TryParse(txtFromDate.Text, out parsedFrom) ? (DateTime?)parsedFrom.Date : null;
            DateTime? toDate = DateTime.TryParse(txtToDate.Text, out parsedTo) ? (DateTime?)parsedTo.Date : null;

            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                lblFilterMsg.Text = "From Date cannot be later than To Date.";
                return;
            }

            lblBizTitle.Text = Server.HtmlEncode(string.IsNullOrEmpty(bnm) ? "Business" : bnm);

            DataSet bundle;
            try
            {
                bundle = biz.GetAnalyticsBundle(bid, bnm, cat, fromDate, toDate);
            }
            catch (Exception)
            {
                lblFilterMsg.Text = "Unable to load analytics right now. Please try refreshing.";
                return;
            }

            DataTable dtQ = bundle.Tables["Tokens"];
            DataTable dtCnt = bundle.Tables["Counters"];
            DataTable dtRev = bundle.Tables["Reviews"];
            DataTable dtCrd = bundle.Tables["Crowd"];
            DataTable dtDaily = bundle.Tables["DailyStats"];
            DataTable dtHourly = bundle.Tables["HourlyStats"];

            int total = 0, waiting = 0, serving = 0, completed = 0, skipped = 0, cancelled = 0;
            int onlineCount = 0, walkinCount = 0;
            double waitMinutesSum = 0;
            int waitSamples = 0;
            Dictionary<string, int[]> svcMap = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> uniqueServices = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (dtCnt != null)
            {
                for (int i = 0; i < dtCnt.Rows.Count; i++)
                {
                    string svc = dtCnt.Rows[i]["ServiceName"].ToString().Trim();
                    if (!string.IsNullOrEmpty(svc)) uniqueServices.Add(svc);
                }
            }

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
                    uniqueServices.Add(srv);

                    if (qType.Equals("Walk-in", StringComparison.OrdinalIgnoreCase)) walkinCount++;
                    else onlineCount++;

                    if (!svcMap.ContainsKey(srv)) svcMap[srv] = new int[5];
                    svcMap[srv][0]++;

                    if (st.Equals("Waiting", StringComparison.OrdinalIgnoreCase)) { waiting++; svcMap[srv][1]++; }
                    else if (st.Equals("Serving", StringComparison.OrdinalIgnoreCase)) { serving++; svcMap[srv][2]++; }
                    else if (st.Equals("Completed", StringComparison.OrdinalIgnoreCase)) { completed++; svcMap[srv][3]++; }
                    else if (st.Equals("Skipped", StringComparison.OrdinalIgnoreCase)) { skipped++; }
                    else if (st.Equals("Cancelled", StringComparison.OrdinalIgnoreCase)) { cancelled++; svcMap[srv][4]++; }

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

            int activeTokens = waiting + serving;
            int counterCount = dtCnt != null ? dtCnt.Rows.Count : 0;

            lblTotalTokens.Text = total.ToString();
            lblTokenBreakdown.Text = activeTokens + " Active • " + completed + " Completed • " + cancelled + " Cancelled";
            lblServicesCounters.Text = uniqueServices.Count + " Services / " + counterCount + " Counters";
            lblOnlineWalkin.Text = onlineCount + " Online / " + walkinCount + " Walk-in";
            lblSkippedCount.Text = skipped.ToString();

            // Distinguish actual zero wait from unavailable wait-time samples
            lblAvgWait.Text = waitSamples > 0
                ? ((int)Math.Round(waitMinutesSum / waitSamples)) + " min"
                : "N/A";
            lblCompletionRate.Text = total > 0
                ? ((int)Math.Round((completed * 100.0) / total)) + "%"
                : "N/A";

            // Service-wise table & chart
            DataTable dtSvc = new DataTable();
            dtSvc.Columns.Add("ServiceName", typeof(string));
            dtSvc.Columns.Add("TotalCount", typeof(int));
            dtSvc.Columns.Add("WaitingCount", typeof(int));
            dtSvc.Columns.Add("ServingCount", typeof(int));
            dtSvc.Columns.Add("CompletedCount", typeof(int));
            dtSvc.Columns.Add("CancelledCount", typeof(int));

            string topSvcName = "No Data Yet";
            int topSvcCount = 0;
            List<string> svcLabels = new List<string>();
            List<int> svcCounts = new List<int>();

            foreach (KeyValuePair<string, int[]> kv in svcMap)
            {
                dtSvc.Rows.Add(kv.Key, kv.Value[0], kv.Value[1], kv.Value[2], kv.Value[3], kv.Value[4]);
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

            // Recent customer activity (up to 25 rows from real Tokens dataset)
            DataTable dtRecent = new DataTable();
            dtRecent.Columns.Add("TokenNumber", typeof(string));
            dtRecent.Columns.Add("CustomerName", typeof(string));
            dtRecent.Columns.Add("ServiceName", typeof(string));
            dtRecent.Columns.Add("QueueType", typeof(string));
            dtRecent.Columns.Add("Status", typeof(string));
            dtRecent.Columns.Add("CreatedAt", typeof(DateTime));
            if (dtQ != null)
            {
                int limit = Math.Min(25, dtQ.Rows.Count);
                for (int i = 0; i < limit; i++)
                {
                    DataRow r = dtQ.Rows[i];
                    dtRecent.Rows.Add(
                        r["TokenNumber"].ToString(),
                        r["CustomerName"].ToString(),
                        r["ServiceName"].ToString(),
                        r["QueueType"].ToString(),
                        r["Status"].ToString(),
                        r["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(r["CreatedAt"]) : DateTime.MinValue);
                }
            }
            GridViewRecentActivity.DataSource = dtRecent;
            GridViewRecentActivity.DataBind();

            lblTopService.Text = Server.HtmlEncode(topSvcName);
            lblTopServiceSub.Text = topSvcCount > 0
                ? (topSvcCount + " token(s) requested for this service.")
                : "No queue tokens recorded in this range.";

            // Daily trend chart JSON (fill real calendar dates in range with actual 0 counts for empty days)
            Dictionary<DateTime, int[]> dailyMap = new Dictionary<DateTime, int[]>();
            if (dtDaily != null)
            {
                for (int i = 0; i < dtDaily.Rows.Count; i++)
                {
                    DateTime d = Convert.ToDateTime(dtDaily.Rows[i]["StatDate"]).Date;
                    dailyMap[d] = new int[] {
                        Convert.ToInt32(dtDaily.Rows[i]["TotalCount"]),
                        Convert.ToInt32(dtDaily.Rows[i]["CompletedCount"])
                    };
                }
            }
            List<string> dailyLabels = new List<string>();
            List<int> dailyTotals = new List<int>();
            List<int> dailyCompleted = new List<int>();
            if (dailyMap.Count > 0)
            {
                DateTime rangeEnd = toDate.HasValue ? toDate.Value.Date : DateTime.Today;
                DateTime rangeStart = fromDate.HasValue ? fromDate.Value.Date : rangeEnd.AddDays(-13);
                // Keep chart crisp and readable across long ranges by showing up to the last 14 days ending at rangeEnd
                if ((rangeEnd - rangeStart).TotalDays > 13) rangeStart = rangeEnd.AddDays(-13);
                for (DateTime d = rangeStart; d <= rangeEnd; d = d.AddDays(1))
                {
                    dailyLabels.Add(d.ToString("dd MMM"));
                    if (dailyMap.ContainsKey(d))
                    {
                        dailyTotals.Add(dailyMap[d][0]);
                        dailyCompleted.Add(dailyMap[d][1]);
                    }
                    else
                    {
                        dailyTotals.Add(0);
                        dailyCompleted.Add(0);
                    }
                }
            }
            DailyLabelsJson = ToJsonStringArray(dailyLabels);
            DailyTotalsJson = "[" + string.Join(", ", dailyTotals) + "]";
            DailyCompletedJson = "[" + string.Join(", ", dailyCompleted) + "]";

            // Peak hours chart JSON (real 24-hour distribution with 0 for quiet hours so bars never stretch awkwardly)
            Dictionary<int, int> hourlyMap = new Dictionary<int, int>();
            int peakHour = -1;
            int peakHourCount = 0;
            if (dtHourly != null)
            {
                for (int i = 0; i < dtHourly.Rows.Count; i++)
                {
                    int hr = Convert.ToInt32(dtHourly.Rows[i]["HourOfDay"]);
                    int cnt = Convert.ToInt32(dtHourly.Rows[i]["TokenCount"]);
                    hourlyMap[hr] = cnt;
                    if (cnt > peakHourCount)
                    {
                        peakHourCount = cnt;
                        peakHour = hr;
                    }
                }
            }
            List<string> hourlyLabels = new List<string>();
            List<int> hourlyCounts = new List<int>();
            if (hourlyMap.Count > 0)
            {
                for (int hr = 0; hr < 24; hr++)
                {
                    hourlyLabels.Add(hr.ToString("00") + ":00");
                    hourlyCounts.Add(hourlyMap.ContainsKey(hr) ? hourlyMap[hr] : 0);
                }
            }
            HourlyLabelsJson = ToJsonStringArray(hourlyLabels);
            HourlyCountsJson = "[" + string.Join(", ", hourlyCounts) + "]";

            if (peakHour >= 0 && peakHourCount > 0)
            {
                lblPeakHour.Text = peakHour.ToString("00") + ":00 – " + ((peakHour + 1) % 24).ToString("00") + ":00 (" + peakHourCount + " tokens)";
                lblQueueAdviceSub.Text = waiting > 0
                    ? (waiting + " token(s) currently waiting in queue.")
                    : "No waiting tokens currently pending.";
            }
            else
            {
                lblPeakHour.Text = "N/A";
                lblQueueAdviceSub.Text = "No queue activity recorded in this range.";
            }

            StatusChartJson = "[" + waiting + ", " + serving + ", " + completed + ", " + skipped + ", " + cancelled + "]";
            ServiceLabelsJson = ToJsonStringArray(svcLabels);
            ServiceCountsJson = "[" + string.Join(", ", svcCounts) + "]";

            // Reviews (distinguish zero reviews from 0.0 rating)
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
            if (revCount > 0)
            {
                double avg = Math.Round(sumRating / revCount, 1);
                lblAvgRating.Text = avg.ToString("0.0") + " ★";
                lblReviewCount.Text = revCount + " Review(s)";
                lblFeedbackInsight.Text = avg.ToString("0.0") + " ★ Average";
                lblFeedbackInsightSub.Text = "Based on " + revCount + " customer review(s).";
            }
            else
            {
                lblAvgRating.Text = "N/A";
                lblReviewCount.Text = "0 Reviews";
                lblFeedbackInsight.Text = "No Reviews Yet";
                lblFeedbackInsightSub.Text = "Ratings update as visitors leave feedback.";
            }

            // Crowd (distinguish unavailable from recorded 0/capacity)
            if (dtCrd != null && dtCrd.Rows.Count > 0)
            {
                lblCrowdLevel.Text = Server.HtmlEncode(dtCrd.Rows[0]["CrowdLevel"].ToString());
                lblOccupancy.Text = Server.HtmlEncode(dtCrd.Rows[0]["CurrentOccupancy"] + " / " + dtCrd.Rows[0]["MaxCapacity"]);
            }
            else
            {
                lblCrowdLevel.Text = "Unavailable";
                lblOccupancy.Text = "No record";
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
