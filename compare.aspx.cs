using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense
{
    public partial class Compare : Page
    {
        protected global::System.Web.UI.WebControls.HiddenField hfUserLat;
        protected global::System.Web.UI.WebControls.HiddenField hfUserLng;
        protected global::System.Web.UI.WebControls.HiddenField hfGeoStatus;
        protected global::System.Web.UI.WebControls.HiddenField hfCompareActive;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategory;
        protected global::System.Web.UI.WebControls.Button btnClearSelection;
        protected global::System.Web.UI.WebControls.Button btnCompareSelected;
        protected global::System.Web.UI.WebControls.Panel pnlServerMsg;
        protected global::System.Web.UI.WebControls.Label lblSelectionMsg;
        protected global::System.Web.UI.WebControls.Repeater rptBusinessCards;
        protected global::System.Web.UI.WebControls.Panel pnlNoBusinesses;
        protected global::System.Web.UI.WebControls.Panel pnlComparison;
        protected global::System.Web.UI.WebControls.Label lblRecBizName;
        protected global::System.Web.UI.WebControls.Label lblRecReason;
        protected global::System.Web.UI.WebControls.HyperLink lnkRecProfile;
        protected global::System.Web.UI.WebControls.HyperLink lnkRecToken;
        protected global::System.Web.UI.WebControls.Literal litComparisonTable;

        private readonly string connStr = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        private class BusinessCompareItem
        {
            public int Id { get; set; }
            public string BusinessName { get; set; }
            public string Category { get; set; }
            public string CatIcon { get; set; }
            public string Address { get; set; }
            public string CapacityText { get; set; }
            public int CapacityValue { get; set; }
            public string OpenTime { get; set; }
            public string CloseTime { get; set; }
            public double? Latitude { get; set; }
            public double? Longitude { get; set; }
            public double? DistanceKm { get; set; }
            public string DistanceDisplay { get; set; }
            public int WaitingCount { get; set; }
            public int ActiveCounters { get; set; }
            public double AvgServiceMinutes { get; set; }
            public int EstimatedWaitMinutes { get; set; }
            public string EstimatedWaitDisplay { get; set; }
            public string CrowdStatus { get; set; }
            public double AvgRating { get; set; }
            public int ReviewCount { get; set; }
            public string RatingDisplay { get; set; }
            public string RatingShort { get; set; }
            public double CompositeScore { get; set; }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var master = this.Master as SiteMaster;
            if (master != null) master.ActivePage = "compare";

            if (!IsPostBack)
            {
                fillCategories();
                LoadSelectionCards(new HashSet<int>());
            }
        }

        void fillCategories()
        {
            try
            {
                ddlCategory.Items.Clear();
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT DISTINCT LTRIM(RTRIM(Category)) AS CategoryName " +
                    "FROM dbo.Business " +
                    "WHERE Status = 'Active' AND LTRIM(RTRIM(ISNULL(Category, ''))) <> '' " +
                    "ORDER BY CategoryName", con))
                {
                    con.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string cnm = r["CategoryName"].ToString();
                            ddlCategory.Items.Add(new ListItem(cnm, cnm));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowServerError("Unable to load categories: " + ex.Message);
            }
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlServerMsg.Visible = false;
            LoadSelectionCards(new HashSet<int>());
            pnlComparison.Visible = false;
            hfCompareActive.Value = "0";
        }

        protected void btnClearSelection_Click(object sender, EventArgs e)
        {
            pnlServerMsg.Visible = false;
            pnlComparison.Visible = false;
            hfCompareActive.Value = "0";
            LoadSelectionCards(new HashSet<int>());
        }

        protected void btnCompareSelected_Click(object sender, EventArgs e)
        {
            pnlServerMsg.Visible = false;
            List<int> selectedList = new List<int>(GetSelectedIdsFromCards());

            if (selectedList.Count < 2)
            {
                pnlComparison.Visible = false;
                hfCompareActive.Value = "0";
                ShowServerError("Please select at least 2 businesses to compare.");
                return;
            }

            if (selectedList.Count > 3)
            {
                pnlComparison.Visible = false;
                hfCompareActive.Value = "0";
                ShowServerError("You can select a maximum of 3 businesses to compare.");
                return;
            }

            try
            {
                List<BusinessCompareItem> items = FetchSelectedBusinesses(selectedList);
                if (items.Count < 2)
                {
                    pnlComparison.Visible = false;
                    hfCompareActive.Value = "0";
                    ShowServerError("Could not load at least 2 active businesses from the database.");
                    return;
                }

                string firstCat = (items[0].Category ?? "").Trim();
                for (int i = 1; i < items.Count; i++)
                {
                    if (!string.Equals(firstCat, (items[i].Category ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        pnlComparison.Visible = false;
                        hfCompareActive.Value = "0";
                        ShowServerError("Please compare businesses within the same category only.");
                        return;
                    }
                }

                RenderComparisonAndRecommendation(items);
                LoadSelectionCards(new HashSet<int>(selectedList));
                pnlComparison.Visible = true;
                hfCompareActive.Value = "1";
            }
            catch (Exception ex)
            {
                pnlComparison.Visible = false;
                hfCompareActive.Value = "0";
                ShowServerError("Error while comparing businesses: " + ex.Message);
            }
        }

        HashSet<int> GetSelectedIdsFromCards()
        {
            HashSet<int> ids = new HashSet<int>();
            foreach (RepeaterItem item in rptBusinessCards.Items)
            {
                CheckBox chk = item.FindControl("chkSelect") as CheckBox;
                HiddenField hf = item.FindControl("hfCardBizId") as HiddenField;
                int bizId;
                if (chk != null && chk.Checked && hf != null && int.TryParse(hf.Value, out bizId))
                {
                    ids.Add(bizId);
                }
            }
            return ids;
        }

        void LoadSelectionCards(HashSet<int> selectedIds)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("BusinessName", typeof(string));
                dt.Columns.Add("Category", typeof(string));
                dt.Columns.Add("CatIcon", typeof(string));
                dt.Columns.Add("Address", typeof(string));
                dt.Columns.Add("Capacity", typeof(string));
                dt.Columns.Add("OpenTime", typeof(string));
                dt.Columns.Add("CloseTime", typeof(string));
                dt.Columns.Add("WaitingCount", typeof(int));
                dt.Columns.Add("CrowdStatus", typeof(string));
                dt.Columns.Add("RatingShort", typeof(string));
                dt.Columns.Add("IsSelected", typeof(bool));

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    int lowPct, modPct;
                    LoadCrowdThresholds(con, out lowPct, out modPct);

                    string catFilter = ddlCategory.SelectedValue;
                    string sql = @"
                        SELECT b.Id, b.BusinessName, b.Category, ISNULL(c.Icon, '') AS CatIcon,
                               ISNULL(b.Address, '') AS Address, ISNULL(b.Capacity, '0') AS Capacity,
                               ISNULL(b.OpenTime, '') AS OpenTime, ISNULL(b.CloseTime, '') AS CloseTime
                        FROM Business b
                        INNER JOIN Category c
                            ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName))))
                        WHERE b.Status = 'Active' AND c.Status = 'Active'";

                    if (!string.IsNullOrEmpty(catFilter) && catFilter != "all")
                    {
                        sql += " AND LTRIM(RTRIM(LOWER(c.CategoryName))) = LTRIM(RTRIM(LOWER(@Category)))";
                    }
                    sql += " ORDER BY b.BusinessName ASC";

                    DataTable rawBiz = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        if (!string.IsNullOrEmpty(catFilter) && catFilter != "all")
                        {
                            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 150).Value = catFilter;
                        }
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(rawBiz);
                        }
                    }

                    foreach (DataRow row in rawBiz.Rows)
                    {
                        int id = Convert.ToInt32(row["Id"]);
                        string bnm = row["BusinessName"].ToString();
                        string capStr = row["Capacity"].ToString();
                        int capVal = ParseCapacity(capStr);

                        int waiting = GetWaitingCount(con, bnm);
                        string crowd = GetCrowdStatus(con, bnm, waiting, capVal, lowPct, modPct);
                        double avgRating;
                        int revCount;
                        GetRatingStats(con, bnm, out avgRating, out revCount);

                        string ratingShort = revCount > 0 ? (avgRating.ToString("0.0") + " ★") : "No rating";

                        dt.Rows.Add(
                            id,
                            bnm,
                            row["Category"].ToString(),
                            row["CatIcon"].ToString(),
                            row["Address"].ToString(),
                            capStr,
                            row["OpenTime"].ToString(),
                            row["CloseTime"].ToString(),
                            waiting,
                            crowd,
                            ratingShort,
                            selectedIds.Contains(id)
                        );
                    }
                }

                rptBusinessCards.DataSource = dt;
                rptBusinessCards.DataBind();
                pnlNoBusinesses.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                ShowServerError("Failed to load businesses: " + ex.Message);
            }
        }

        List<BusinessCompareItem> FetchSelectedBusinesses(List<int> selectedIds)
        {
            List<BusinessCompareItem> list = new List<BusinessCompareItem>();
            double userLat, userLng;
            bool hasUserLoc = TryGetUserLocation(out userLat, out userLng);
            string geoStatus = (hfGeoStatus.Value ?? "").Trim();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                int lowPct, modPct;
                LoadCrowdThresholds(con, out lowPct, out modPct);

                List<string> paramNames = new List<string>();
                for (int i = 0; i < selectedIds.Count; i++)
                {
                    paramNames.Add("@Id" + i);
                }

                string sql = @"
                    SELECT b.Id, b.BusinessName, b.Category, ISNULL(c.Icon, '') AS CatIcon,
                           ISNULL(b.Address, '') AS Address, ISNULL(b.Capacity, '0') AS Capacity,
                           ISNULL(b.OpenTime, '') AS OpenTime, ISNULL(b.CloseTime, '') AS CloseTime,
                           b.Latitude, b.Longitude
                    FROM Business b
                    LEFT JOIN Category c
                        ON (b.CatId = c.Id OR LTRIM(RTRIM(LOWER(b.Category))) = LTRIM(RTRIM(LOWER(c.CategoryName))))
                    WHERE b.Status = 'Active' AND b.Id IN (" + string.Join(",", paramNames) + ")";

                DataTable dt = new DataTable();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    for (int i = 0; i < selectedIds.Count; i++)
                    {
                        cmd.Parameters.Add("@Id" + i, SqlDbType.Int).Value = selectedIds[i];
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                foreach (DataRow row in dt.Rows)
                {
                    BusinessCompareItem item = new BusinessCompareItem();
                    item.Id = Convert.ToInt32(row["Id"]);
                    item.BusinessName = row["BusinessName"].ToString();
                    item.Category = row["Category"].ToString();
                    item.CatIcon = row["CatIcon"].ToString();
                    item.Address = row["Address"].ToString();
                    item.CapacityText = row["Capacity"].ToString();
                    item.CapacityValue = ParseCapacity(item.CapacityText);
                    item.OpenTime = row["OpenTime"].ToString();
                    item.CloseTime = row["CloseTime"].ToString();

                    if (row["Latitude"] != DBNull.Value && row["Longitude"] != DBNull.Value)
                    {
                        double bLat, bLng;
                        if (double.TryParse(row["Latitude"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out bLat) &&
                            double.TryParse(row["Longitude"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out bLng))
                        {
                            item.Latitude = bLat;
                            item.Longitude = bLng;
                        }
                    }

                    // 1. Distance Calculation
                    if (!hasUserLoc)
                    {
                        item.DistanceKm = null;
                        item.DistanceDisplay = GetGeoUnavailableMessage(geoStatus);
                    }
                    else if (!item.Latitude.HasValue || !item.Longitude.HasValue)
                    {
                        item.DistanceKm = null;
                        item.DistanceDisplay = "Coordinates not set";
                    }
                    else
                    {
                        double km = CalculateHaversineKm(userLat, userLng, item.Latitude.Value, item.Longitude.Value);
                        item.DistanceKm = km;
                        item.DistanceDisplay = km.ToString("0.00", CultureInfo.InvariantCulture) + " km";
                    }

                    // 2. Waiting People & Estimated Waiting Time
                    item.WaitingCount = GetWaitingCount(con, item.BusinessName);

                    int activeCounters;
                    double avgServiceMins;
                    GetCounterServiceStats(con, item.BusinessName, out activeCounters, out avgServiceMins);
                    item.ActiveCounters = activeCounters;
                    item.AvgServiceMinutes = avgServiceMins;

                    if (item.WaitingCount == 0)
                    {
                        item.EstimatedWaitMinutes = 0;
                        item.EstimatedWaitDisplay = "0 mins";
                    }
                    else if (activeCounters > 0 && avgServiceMins > 0)
                    {
                        int est = (int)Math.Max(1, Math.Round((item.WaitingCount * avgServiceMins) / activeCounters));
                        item.EstimatedWaitMinutes = est;
                        item.EstimatedWaitDisplay = est + " mins";
                    }
                    else
                    {
                        item.EstimatedWaitMinutes = -1;
                        item.EstimatedWaitDisplay = "N/A (No counter service time)";
                    }

                    // 3. Crowd Status
                    item.CrowdStatus = GetCrowdStatus(con, item.BusinessName, item.WaitingCount, item.CapacityValue, lowPct, modPct);

                    // 4. Customer Rating
                    double avgRating;
                    int revCount;
                    GetRatingStats(con, item.BusinessName, out avgRating, out revCount);
                    item.AvgRating = avgRating;
                    item.ReviewCount = revCount;
                    item.RatingDisplay = revCount > 0
                        ? (avgRating.ToString("0.0", CultureInfo.InvariantCulture) + " ★ (" + revCount + " review" + (revCount > 1 ? "s" : "") + ")")
                        : "No reviews yet";
                    item.RatingShort = revCount > 0 ? (avgRating.ToString("0.0") + " ★") : "No rating";

                    list.Add(item);
                }
            }

            // Preserve selection order
            list.Sort((a, b) => selectedIds.IndexOf(a.Id).CompareTo(selectedIds.IndexOf(b.Id)));
            return list;
        }

        void RenderComparisonAndRecommendation(List<BusinessCompareItem> items)
        {
            BusinessCompareItem recommended = EvaluateBestBusiness(items);

            // Populate Recommendation Banner
            lblRecBizName.Text = HttpUtility.HtmlEncode(recommended.BusinessName);
            lblRecReason.Text = HttpUtility.HtmlEncode(BuildRecommendationReason(recommended, items));
            lnkRecProfile.NavigateUrl = "~/business-details.aspx?id=" + recommended.Id;
            lnkRecToken.NavigateUrl = Session["unm"] != null
                ? ("~/user/my-queue.aspx?biz=" + Server.UrlEncode(recommended.BusinessName))
                : "~/login.aspx";

            // Find Best Values per Comparable Row
            int minWaiting = int.MaxValue;
            int minEstWait = int.MaxValue;
            double minDist = double.MaxValue;
            double maxRating = -1;
            int maxCapacity = -1;
            bool anyValidWait = false;
            bool anyValidDist = false;
            bool anyReviews = false;

            foreach (BusinessCompareItem b in items)
            {
                if (b.WaitingCount < minWaiting) minWaiting = b.WaitingCount;
                if (b.EstimatedWaitMinutes >= 0)
                {
                    anyValidWait = true;
                    if (b.EstimatedWaitMinutes < minEstWait) minEstWait = b.EstimatedWaitMinutes;
                }
                if (b.DistanceKm.HasValue)
                {
                    anyValidDist = true;
                    if (b.DistanceKm.Value < minDist) minDist = b.DistanceKm.Value;
                }
                if (b.ReviewCount > 0)
                {
                    anyReviews = true;
                    if (b.AvgRating > maxRating) maxRating = b.AvgRating;
                }
                if (b.CapacityValue > maxCapacity) maxCapacity = b.CapacityValue;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("<table class='w-full text-left text-xs sm:text-sm border-collapse'>");

            // Table Header Row
            sb.Append("<thead><tr class='bg-slate-50 border-b border-slate-200'>");
            sb.Append("<th class='py-3.5 px-5 text-[11px] font-bold uppercase tracking-wider text-slate-500 w-48'>Criteria</th>");
            foreach (BusinessCompareItem b in items)
            {
                bool isRec = (b.Id == recommended.Id);
                sb.Append("<th class='py-3.5 px-5 font-bold text-slate-900 min-w-[180px] " + (isRec ? "bg-teal-50/70 border-l border-r border-teal-200" : "") + "'>");
                sb.Append("<div class='flex flex-wrap items-center gap-2'>");
                sb.Append("<span>" + HttpUtility.HtmlEncode(b.BusinessName) + "</span>");
                if (isRec)
                {
                    sb.Append("<span class='px-2 py-0.5 rounded-full text-[10px] font-bold bg-teal-600 text-white'>Recommended</span>");
                }
                sb.Append("</div>");
                sb.Append("</th>");
            }
            sb.Append("</tr></thead>");

            sb.Append("<tbody class='divide-y divide-slate-100'>");

            // 1. Business Name
            AppendCriteriaRow(sb, "Business Name", items, recommended.Id,
                b => "<span class='font-bold text-slate-900'>" + HttpUtility.HtmlEncode(b.BusinessName) + "</span>",
                b => false, "");

            // 2. Category
            AppendCriteriaRow(sb, "Category", items, recommended.Id,
                b => HttpUtility.HtmlEncode(b.Category),
                b => false, "");

            // 3. Distance
            AppendCriteriaRow(sb, "Distance", items, recommended.Id,
                b => b.DistanceKm.HasValue
                    ? "<span class='font-bold'>" + HttpUtility.HtmlEncode(b.DistanceDisplay) + "</span>"
                    : "<span class='text-slate-400 text-xs'>" + HttpUtility.HtmlEncode(b.DistanceDisplay) + "</span>",
                b => anyValidDist && b.DistanceKm.HasValue && Math.Abs(b.DistanceKm.Value - minDist) < 0.001,
                "Nearest");

            // 4. Waiting People
            AppendCriteriaRow(sb, "Waiting People", items, recommended.Id,
                b => "<span class='font-bold'>" + b.WaitingCount + (b.WaitingCount == 1 ? " person" : " people") + "</span>",
                b => b.WaitingCount == minWaiting,
                "Shortest Queue");

            // 5. Estimated Waiting Time
            AppendCriteriaRow(sb, "Estimated Waiting Time", items, recommended.Id,
                b => b.EstimatedWaitMinutes >= 0
                    ? "<span class='font-bold'>" + HttpUtility.HtmlEncode(b.EstimatedWaitDisplay) + "</span>"
                    : "<span class='text-slate-400 text-xs'>" + HttpUtility.HtmlEncode(b.EstimatedWaitDisplay) + "</span>",
                b => anyValidWait && b.EstimatedWaitMinutes == minEstWait,
                "Fastest");

            // 6. Crowd Status
            AppendCriteriaRow(sb, "Crowd Status", items, recommended.Id,
                b => "<span class='" + GetCrowdBadgeCss(b.CrowdStatus) + "'>" + HttpUtility.HtmlEncode(b.CrowdStatus) + "</span>",
                b => b.CrowdStatus.Equals("Low", StringComparison.OrdinalIgnoreCase),
                "");

            // 7. Rating
            AppendCriteriaRow(sb, "Rating", items, recommended.Id,
                b => b.ReviewCount > 0
                    ? "<span class='font-bold text-amber-600'>" + HttpUtility.HtmlEncode(b.RatingDisplay) + "</span>"
                    : "<span class='text-slate-400 text-xs'>No reviews yet</span>",
                b => anyReviews && b.ReviewCount > 0 && Math.Abs(b.AvgRating - maxRating) < 0.01,
                "Top Rated");

            // 8. Capacity
            AppendCriteriaRow(sb, "Capacity", items, recommended.Id,
                b => "<span class='font-semibold text-blue-700'>" + HttpUtility.HtmlEncode(b.CapacityText) + "</span>",
                b => maxCapacity > 0 && b.CapacityValue == maxCapacity,
                "Largest");

            // 9. Opening Time
            AppendCriteriaRow(sb, "Opening Time", items, recommended.Id,
                b => HttpUtility.HtmlEncode(b.OpenTime),
                b => false, "");

            // 10. Closing Time
            AppendCriteriaRow(sb, "Closing Time", items, recommended.Id,
                b => HttpUtility.HtmlEncode(b.CloseTime),
                b => false, "");

            // Action Row
            sb.Append("<tr class='bg-slate-50/70'>");
            sb.Append("<td class='py-4 px-5 font-bold text-slate-700'>Quick Action</td>");
            foreach (BusinessCompareItem b in items)
            {
                bool isRec = (b.Id == recommended.Id);
                string tokenUrl = Session["unm"] != null
                    ? ("user/my-queue.aspx?biz=" + Server.UrlEncode(b.BusinessName))
                    : "login.aspx";
                sb.Append("<td class='py-4 px-5 " + (isRec ? "bg-teal-50/40 border-l border-r border-teal-100" : "") + "'>");
                sb.Append("<div class='flex flex-wrap items-center gap-2'>");
                sb.Append("<a href='business-details.aspx?id=" + b.Id + "' class='qs-btn qs-btn-outline text-xs px-3 py-1.5 rounded-lg whitespace-nowrap'>View Profile</a>");
                sb.Append("<a href='" + HttpUtility.HtmlAttributeEncode(tokenUrl) + "' class='qs-btn qs-btn-primary text-xs px-3 py-1.5 rounded-lg whitespace-nowrap'>Get Digital Token</a>");
                sb.Append("</div></td>");
            }
            sb.Append("</tr>");

            sb.Append("</tbody></table>");
            litComparisonTable.Text = sb.ToString();
        }

        void AppendCriteriaRow(
            StringBuilder sb,
            string label,
            List<BusinessCompareItem> items,
            int recId,
            Func<BusinessCompareItem, string> valueFormatter,
            Func<BusinessCompareItem, bool> isBestChecker,
            string bestTag)
        {
            sb.Append("<tr class='hover:bg-slate-50/60 transition-colors'>");
            sb.Append("<td class='py-3.5 px-5 font-semibold text-slate-600 bg-slate-50/40'>" + HttpUtility.HtmlEncode(label) + "</td>");
            foreach (BusinessCompareItem b in items)
            {
                bool isRec = (b.Id == recId);
                bool isBest = isBestChecker(b);
                string cellClass = isBest
                    ? "bg-emerald-50/80 text-emerald-900"
                    : (isRec ? "bg-teal-50/30" : "");
                if (isRec) cellClass += " border-l border-r border-teal-100";

                sb.Append("<td class='py-3.5 px-5 " + cellClass + "'>");
                sb.Append("<div class='flex flex-wrap items-center gap-2'>");
                sb.Append(valueFormatter(b));
                if (isBest && !string.IsNullOrEmpty(bestTag))
                {
                    sb.Append("<span class='px-2 py-0.5 rounded-full text-[10px] font-bold bg-emerald-100 text-emerald-800 border border-emerald-200 whitespace-nowrap'>" + HttpUtility.HtmlEncode(bestTag) + "</span>");
                }
                sb.Append("</div></td>");
            }
            sb.Append("</tr>");
        }

        BusinessCompareItem EvaluateBestBusiness(List<BusinessCompareItem> items)
        {
            int minWait = int.MaxValue, maxWait = int.MinValue;
            int minQueue = int.MaxValue, maxQueue = int.MinValue;
            double minDist = double.MaxValue, maxDist = double.MinValue;
            int knownWaitCount = 0;
            int knownDistCount = 0;

            foreach (BusinessCompareItem b in items)
            {
                if (b.WaitingCount < minQueue) minQueue = b.WaitingCount;
                if (b.WaitingCount > maxQueue) maxQueue = b.WaitingCount;

                if (b.EstimatedWaitMinutes >= 0)
                {
                    knownWaitCount++;
                    if (b.EstimatedWaitMinutes < minWait) minWait = b.EstimatedWaitMinutes;
                    if (b.EstimatedWaitMinutes > maxWait) maxWait = b.EstimatedWaitMinutes;
                }
                if (b.DistanceKm.HasValue)
                {
                    knownDistCount++;
                    if (b.DistanceKm.Value < minDist) minDist = b.DistanceKm.Value;
                    if (b.DistanceKm.Value > maxDist) maxDist = b.DistanceKm.Value;
                }
            }

            bool useDistance = knownDistCount >= 2;
            double wWait = useDistance ? 0.45 : 0.60;
            double wRating = useDistance ? 0.30 : 0.40;
            double wDist = useDistance ? 0.25 : 0.0;

            BusinessCompareItem best = items[0];
            double bestScore = -1;

            foreach (BusinessCompareItem b in items)
            {
                // 1. Wait Score (0..1)
                double waitScore;
                if (knownWaitCount >= 2 && b.EstimatedWaitMinutes >= 0)
                {
                    waitScore = (maxWait == minWait)
                        ? 1.0
                        : 1.0 - ((b.EstimatedWaitMinutes - minWait) / (double)(maxWait - minWait));
                }
                else if (knownWaitCount == 1 && b.EstimatedWaitMinutes >= 0)
                {
                    waitScore = 0.90;
                }
                else
                {
                    waitScore = (maxQueue == minQueue)
                        ? 0.50
                        : 1.0 - ((b.WaitingCount - minQueue) / (double)(maxQueue - minQueue));
                }

                // 2. Rating Score (0..1)
                double ratingScore = b.ReviewCount > 0 ? (b.AvgRating / 5.0) : 0.35;

                // 3. Distance Score (0..1)
                double distScore = 0.0;
                if (useDistance)
                {
                    if (b.DistanceKm.HasValue)
                    {
                        distScore = (Math.Abs(maxDist - minDist) < 0.001)
                            ? 1.0
                            : 1.0 - ((b.DistanceKm.Value - minDist) / (maxDist - minDist));
                    }
                    else
                    {
                        distScore = 0.25;
                    }
                }

                double score = (wWait * waitScore) + (wRating * ratingScore) + (wDist * distScore);
                b.CompositeScore = score;

                if (score > bestScore)
                {
                    bestScore = score;
                    best = b;
                }
            }

            return best;
        }

        string BuildRecommendationReason(BusinessCompareItem rec, List<BusinessCompareItem> all)
        {
            List<string> strengths = new List<string>();
            strengths.Add("estimated wait of " + rec.EstimatedWaitDisplay);
            if (rec.DistanceKm.HasValue)
            {
                strengths.Add("distance of " + rec.DistanceDisplay);
            }
            if (rec.ReviewCount > 0)
            {
                strengths.Add("rating of " + rec.RatingDisplay);
            }
            else
            {
                strengths.Add(rec.WaitingCount + " waiting");
            }

            string reason = rec.BusinessName + " offers the best overall balance across the selected options (" + string.Join(", ", strengths) + ").";
            if (!rec.DistanceKm.HasValue)
            {
                reason += " Distance was excluded where GPS/SQL coordinates were unavailable.";
            }
            return reason;
        }

        void LoadCrowdThresholds(SqlConnection con, out int lowPct, out int modPct)
        {
            lowPct = 50;
            modPct = 80;
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 LowCrowdMaxPct, ModerateCrowdMaxPct FROM Settings ORDER BY Id ASC", con))
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        int.TryParse(rdr["LowCrowdMaxPct"].ToString(), out lowPct);
                        int.TryParse(rdr["ModerateCrowdMaxPct"].ToString(), out modPct);
                    }
                }
            }
            catch
            {
                lowPct = 50;
                modPct = 80;
            }
        }

        int GetWaitingCount(SqlConnection con, string businessName)
        {
            const string sql = @"
                SELECT COUNT(*) FROM Queue
                WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BusinessName)))
                  AND LTRIM(RTRIM(LOWER(Status))) = 'waiting'";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        void GetCounterServiceStats(SqlConnection con, string businessName, out int activeCounters, out double avgMinutes)
        {
            activeCounters = 0;
            avgMinutes = 0;
            double sumMinutes = 0;
            int validTimes = 0;

            const string sql = @"
                SELECT AvgTime, ISNULL(Status, 'Active') AS Status
                FROM Counter
                WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BusinessName)))";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string st = rdr["Status"].ToString().Trim();
                        if (!st.Equals("Active", StringComparison.OrdinalIgnoreCase)) continue;

                        activeCounters++;
                        double mins = ParseMinutes(rdr["AvgTime"].ToString());
                        if (mins > 0)
                        {
                            sumMinutes += mins;
                            validTimes++;
                        }
                    }
                }
            }

            if (validTimes > 0)
            {
                avgMinutes = sumMinutes / validTimes;
            }
        }

        string GetCrowdStatus(SqlConnection con, string businessName, int waitingCount, int capacity, int lowPct, int modPct)
        {
            const string sql = @"
                SELECT TOP 1 CrowdLevel FROM Crowd
                WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BusinessName)))
                ORDER BY Id DESC";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                object val = cmd.ExecuteScalar();
                if (val != null && val != DBNull.Value)
                {
                    string lvl = val.ToString().Trim();
                    if (lvl.Equals("Busy", StringComparison.OrdinalIgnoreCase) || lvl.Equals("High", StringComparison.OrdinalIgnoreCase))
                        return "High";
                    if (lvl.Equals("Moderate", StringComparison.OrdinalIgnoreCase) || lvl.Equals("Medium", StringComparison.OrdinalIgnoreCase))
                        return "Moderate";
                    if (lvl.Equals("Low", StringComparison.OrdinalIgnoreCase))
                        return "Low";
                }
            }

            if (capacity <= 0) return "Low";
            double pct = (waitingCount * 100.0) / capacity;
            if (pct >= modPct) return "High";
            if (pct >= lowPct) return "Moderate";
            return "Low";
        }

        void GetRatingStats(SqlConnection con, string businessName, out double avgRating, out int reviewCount)
        {
            avgRating = 0;
            reviewCount = 0;
            double sum = 0;

            const string sql = @"
                SELECT Rating FROM Review
                WHERE LTRIM(RTRIM(LOWER(BusinessName))) = LTRIM(RTRIM(LOWER(@BusinessName)))";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = businessName ?? "";
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        double rVal;
                        if (double.TryParse(rdr["Rating"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out rVal))
                        {
                            sum += rVal;
                            reviewCount++;
                        }
                    }
                }
            }

            if (reviewCount > 0)
            {
                avgRating = Math.Round(sum / reviewCount, 1);
            }
        }

        bool TryGetUserLocation(out double lat, out double lng)
        {
            lat = 0;
            lng = 0;
            return double.TryParse((hfUserLat.Value ?? "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out lat) &&
                   double.TryParse((hfUserLng.Value ?? "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out lng);
        }

        static double CalculateHaversineKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371.0;
            double dLat = (lat2 - lat1) * (Math.PI / 180.0);
            double dLon = (lon2 - lon1) * (Math.PI / 180.0);
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * (Math.PI / 180.0)) * Math.Cos(lat2 * (Math.PI / 180.0)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return Math.Round(R * c, 2);
        }

        static double ParseMinutes(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0;
            Match m = Regex.Match(raw, @"\d+(\.\d+)?");
            double val;
            if (m.Success && double.TryParse(m.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out val))
            {
                return val;
            }
            return 0;
        }

        static int ParseCapacity(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0;
            Match m = Regex.Match(raw, @"\d+");
            int val;
            if (m.Success && int.TryParse(m.Value, out val))
            {
                return val;
            }
            return 0;
        }

        static string GetGeoUnavailableMessage(string status)
        {
            if (status == "denied") return "Permission denied";
            if (status == "timeout") return "Location timed out";
            if (status == "unsupported") return "Not supported";
            if (status == "unavailable") return "Location unavailable";
            return "Location not shared";
        }

        protected string GetCrowdBadgeCss(string crowd)
        {
            if (crowd.Equals("High", StringComparison.OrdinalIgnoreCase))
                return "px-2 py-0.5 rounded-full text-[11px] font-bold bg-rose-50 text-rose-700 border border-rose-200 whitespace-nowrap inline-block";
            if (crowd.Equals("Moderate", StringComparison.OrdinalIgnoreCase))
                return "px-2 py-0.5 rounded-full text-[11px] font-bold bg-amber-50 text-amber-700 border border-amber-200 whitespace-nowrap inline-block";
            return "px-2 py-0.5 rounded-full text-[11px] font-bold bg-emerald-50 text-emerald-700 border border-emerald-200 whitespace-nowrap inline-block";
        }

        void ShowServerError(string message)
        {
            lblSelectionMsg.Text = HttpUtility.HtmlEncode(message);
            pnlServerMsg.Visible = true;
        }
    }
}
