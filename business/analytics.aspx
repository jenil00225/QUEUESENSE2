<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="analytics.aspx.cs" Inherits="QueueSense.Business.Analytics" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Analytics — <%= HttpUtility.HtmlEncode(Session["name"] != null ? Session["name"].ToString() : "Business") %> | QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
  <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="bizSidebarContainer" class="shrink-0" data-user="<%= HttpUtility.HtmlAttributeEncode(Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "")) %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">

      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Operations Analytics &amp; Reports</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Daily/monthly throughput, Online vs Walk-in mix, wait time, and category benchmarks</p>
        </div>

        <asp:LinkButton ID="btnRefresh" runat="server" OnClick="btnRefresh_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0">
          Refresh
        </asp:LinkButton>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <!-- Date Range Filter Bar -->
        <div class="qs-panel p-4 flex flex-wrap items-end justify-between gap-4">
          <div class="flex flex-wrap items-end gap-3">
            <div>
              <label class="qs-label">From Date</label>
              <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="qs-input py-1.5 text-xs"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">To Date</label>
              <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="qs-input py-1.5 text-xs"></asp:TextBox>
            </div>
            <asp:Button ID="btnApplyRange" runat="server" Text="Apply Range" OnClick="btnApplyRange_Click" CssClass="qs-btn qs-btn-secondary py-2 px-4 text-xs" />
          </div>
          <div class="flex flex-wrap items-center gap-2">
            <asp:Button ID="btnTodayPreset" runat="server" Text="Today" OnClick="btnTodayPreset_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
            <asp:Button ID="btnMonthPreset" runat="server" Text="Last 30 Days" OnClick="btnMonthPreset_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
          </div>
        </div>

        <!-- KPI Summary -->
        <div class="grid grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Total Tokens</span>
            <div class="text-2xl font-bold text-slate-900 tabular-nums">
              <asp:Label ID="lblTotalTokens" runat="server" Text="0"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">
              <asp:Label ID="lblTokenBreakdown" runat="server" Text="0 Completed • 0 Waiting • 0 Serving"></asp:Label>
            </p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Online vs Walk-In</span>
            <div class="text-lg sm:text-xl font-bold text-blue-700 tabular-nums">
              <asp:Label ID="lblOnlineWalkin" runat="server" Text="0 / 0"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">
              Skipped / Cancelled: <asp:Label ID="lblSkippedCancelled" runat="server" Text="0 / 0"></asp:Label>
            </p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Avg Wait &amp; Completion</span>
            <div class="text-2xl font-bold text-emerald-700 tabular-nums">
              <asp:Label ID="lblAvgWait" runat="server" Text="0 min"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">
              Completion: <asp:Label ID="lblCompletionRate" runat="server" Text="0%"></asp:Label> &bull; <asp:Label ID="lblCountersCount" runat="server" Text="0 Counters"></asp:Label>
            </p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Rating &amp; Crowd</span>
            <div class="text-2xl font-bold text-amber-600 tabular-nums">
              <asp:Label ID="lblAvgRating" runat="server" Text="0.0 ★"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">
              <asp:Label ID="lblReviewCount" runat="server" Text="0 Reviews"></asp:Label> &bull; <asp:Label ID="lblCrowdLevel" runat="server" Text="-"></asp:Label> (<asp:Label ID="lblOccupancy" runat="server" Text="0 / 0"></asp:Label>)
            </p>
          </div>
        </div>

        <!-- Operational Insights -->
        <div class="bg-slate-900 text-white p-5 sm:p-6 rounded-xl border border-slate-800 space-y-4">
          <div class="text-xs font-semibold uppercase tracking-wider text-teal-400">
            Operational Summary &mdash; <asp:Label ID="lblBizTitle" runat="server" Text="Business"></asp:Label>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div class="p-4 rounded-lg bg-slate-800/70 border border-slate-700/80 space-y-1">
              <span class="text-amber-300 text-[11px] font-semibold uppercase tracking-wider">Top Requested Service</span>
              <h4 class="text-base font-bold text-white">
                <asp:Label ID="lblTopService" runat="server" Text="No Data Yet"></asp:Label>
              </h4>
              <p class="text-xs text-slate-300">
                <asp:Label ID="lblTopServiceSub" runat="server" Text="Book or manage queue tokens to see demand."></asp:Label>
              </p>
            </div>

            <div class="p-4 rounded-lg bg-slate-800/70 border border-slate-700/80 space-y-1">
              <span class="text-teal-300 text-[11px] font-semibold uppercase tracking-wider">Queue Throughput</span>
              <h4 class="text-base font-bold text-white">
                <asp:Label ID="lblQueueAdvice" runat="server" Text="Queue Balanced"></asp:Label>
              </h4>
              <p class="text-xs text-slate-300">
                <asp:Label ID="lblQueueAdviceSub" runat="server" Text="Waiting tokens are within normal counter capacity."></asp:Label>
              </p>
            </div>

            <div class="p-4 rounded-lg bg-slate-800/70 border border-slate-700/80 space-y-1">
              <span class="text-emerald-300 text-[11px] font-semibold uppercase tracking-wider">Customer Feedback</span>
              <h4 class="text-base font-bold text-white">
                <asp:Label ID="lblFeedbackInsight" runat="server" Text="No Reviews Yet"></asp:Label>
              </h4>
              <p class="text-xs text-slate-300">
                <asp:Label ID="lblFeedbackInsightSub" runat="server" Text="Ratings update as visitors leave feedback."></asp:Label>
              </p>
            </div>
          </div>
        </div>

        <!-- Charts -->
        <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div class="qs-panel p-5 sm:p-6 space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="font-bold text-sm text-slate-900">Token Status Breakdown</h3>
              <span class="text-xs text-slate-500">Selected range</span>
            </div>
            <div class="h-64 w-full">
              <canvas id="analyticsStatusChart"></canvas>
            </div>
          </div>

          <div class="qs-panel p-5 sm:p-6 space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="font-bold text-sm text-slate-900">Service-Wise Token Volume</h3>
              <span class="text-xs text-slate-500">By service desk</span>
            </div>
            <div class="h-64 w-full">
              <canvas id="analyticsServicesChart"></canvas>
            </div>
          </div>
        </div>

        <!-- Service-Wise Breakdown Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between">
            <h3 class="font-bold text-sm text-slate-900">Service-Wise Queue Breakdown</h3>
            <a href="queue-management.aspx" class="text-xs font-semibold text-teal-700 hover:underline">Manage Queues &rarr;</a>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewServices" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:BoundField DataField="ServiceName" HeaderText="Service Name" ItemStyle-CssClass="font-semibold text-slate-900" />
                <asp:BoundField DataField="TotalCount" HeaderText="Total Tokens" ItemStyle-CssClass="font-bold text-blue-600 tabular-nums" />
                <asp:BoundField DataField="WaitingCount" HeaderText="Waiting" ItemStyle-CssClass="font-semibold text-amber-700 tabular-nums" />
                <asp:BoundField DataField="ServingCount" HeaderText="Serving" ItemStyle-CssClass="font-semibold text-teal-700 tabular-nums" />
                <asp:BoundField DataField="CompletedCount" HeaderText="Completed" ItemStyle-CssClass="font-semibold text-emerald-700 tabular-nums" />
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">
                  No queue token history found for the selected date range.
                </div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

        <!-- Category-Wise Comparison Benchmark -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="font-bold text-sm text-slate-900">Category-Wise Venue Comparison</h3>
            <p class="text-xs text-slate-500 mt-0.5">Benchmark against active businesses in your category</p>
          </div>
          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewCategoryCompare" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:BoundField DataField="BusinessName" HeaderText="Business" ItemStyle-CssClass="font-semibold text-slate-900" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="Capacity" HeaderText="Capacity" ItemStyle-CssClass="tabular-nums" />
                <asp:BoundField DataField="TotalTokens" HeaderText="Total Tokens" ItemStyle-CssClass="font-bold text-blue-600 tabular-nums" />
                <asp:BoundField DataField="WaitingTokens" HeaderText="Currently Waiting" ItemStyle-CssClass="tabular-nums text-amber-700 font-semibold" />
                <asp:BoundField DataField="AvgRating" HeaderText="Avg Rating" DataFormatString="{0:0.0} ★" ItemStyle-CssClass="tabular-nums text-amber-600 font-semibold" />
              </Columns>
              <EmptyDataTemplate>
                <div class="py-8 text-center text-slate-500 text-xs">No active category peer records found.</div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      if (typeof UI !== 'undefined' && UI.renderBusinessSidebar) {
        document.getElementById('bizSidebarContainer').innerHTML = UI.renderBusinessSidebar('analytics', '../');
      }

      const statusData = <%= StatusChartJson %>;
      const serviceLabels = <%= ServiceLabelsJson %>;
      const serviceCounts = <%= ServiceCountsJson %>;

      const ctxStatus = document.getElementById('analyticsStatusChart');
      if (ctxStatus && typeof Chart !== 'undefined') {
        new Chart(ctxStatus, {
          type: 'doughnut',
          data: {
            labels: ['Waiting', 'Serving', 'Completed', 'Skipped', 'Cancelled'],
            datasets: [{
              data: statusData,
              backgroundColor: ['#D97706', '#0D9488', '#16A34A', '#64748B', '#DC2626'],
              borderColor: '#FFFFFF',
              borderWidth: 2
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { position: 'bottom', labels: { color: '#334155', boxWidth: 12 } } }
          }
        });
      }

      const ctxSvc = document.getElementById('analyticsServicesChart');
      if (ctxSvc && typeof Chart !== 'undefined') {
        new Chart(ctxSvc, {
          type: 'bar',
          data: {
            labels: serviceLabels.length ? serviceLabels : ['No Services'],
            datasets: [{
              label: 'Tokens',
              data: serviceCounts.length ? serviceCounts : [0],
              backgroundColor: '#2563EB',
              borderRadius: 6
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
              x: { ticks: { color: '#64748B' }, grid: { display: false } },
              y: { beginAtZero: true, ticks: { color: '#64748B', stepSize: 1 }, grid: { color: '#F1F5F9' } }
            },
            plugins: { legend: { display: false } }
          }
        });
      }
    });
  </script>
</body>
</html>
