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
          <p class="text-xs text-slate-500 hidden sm:block">Live SQL Server metrics: throughput, daily trends, peak hours, wait time, and category benchmarks</p>
        </div>

        <asp:LinkButton ID="btnRefresh" runat="server" OnClick="btnRefresh_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0">
          Refresh
        </asp:LinkButton>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <!-- Date Range Filter Bar -->
        <div class="qs-panel p-4 space-y-3">
          <div class="flex flex-wrap items-end justify-between gap-4">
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
              <asp:Button ID="btnWeekPreset" runat="server" Text="Last 7 Days" OnClick="btnWeekPreset_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
              <asp:Button ID="btnMonthPreset" runat="server" Text="Last 30 Days" OnClick="btnMonthPreset_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
              <asp:Button ID="btnThisMonthPreset" runat="server" Text="This Month" OnClick="btnThisMonthPreset_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
            </div>
          </div>
          <asp:Label ID="lblFilterMsg" runat="server" CssClass="text-xs font-semibold text-red-600 block"></asp:Label>
        </div>

        <!-- KPI Summary -->
        <div class="grid grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Total Queue Tokens</span>
            <div class="text-2xl font-bold text-slate-900 tabular-nums">
              <asp:Label ID="lblTotalTokens" runat="server" Text="0"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">
              <asp:Label ID="lblTokenBreakdown" runat="server" Text="0 Active • 0 Completed • 0 Cancelled"></asp:Label>
            </p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Services &amp; Counters</span>
            <div class="text-lg sm:text-xl font-bold text-blue-700 tabular-nums">
              <asp:Label ID="lblServicesCounters" runat="server" Text="0 / 0"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">
              <asp:Label ID="lblOnlineWalkin" runat="server" Text="0 Online / 0 Walk-in"></asp:Label>
            </p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Avg Wait &amp; Completion</span>
            <div class="text-2xl font-bold text-emerald-700 tabular-nums">
              <asp:Label ID="lblAvgWait" runat="server" Text="N/A"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">
              Completion: <asp:Label ID="lblCompletionRate" runat="server" Text="N/A"></asp:Label> &bull; Skipped: <asp:Label ID="lblSkippedCount" runat="server" Text="0"></asp:Label>
            </p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Rating &amp; Crowd</span>
            <div class="text-2xl font-bold text-amber-600 tabular-nums">
              <asp:Label ID="lblAvgRating" runat="server" Text="N/A"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">
              <asp:Label ID="lblReviewCount" runat="server" Text="0 Reviews"></asp:Label> &bull; <asp:Label ID="lblCrowdLevel" runat="server" Text="Unavailable"></asp:Label> (<asp:Label ID="lblOccupancy" runat="server" Text="-"></asp:Label>)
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
                <asp:Label ID="lblTopServiceSub" runat="server" Text="No queue tokens recorded in this range."></asp:Label>
              </p>
            </div>

            <div class="p-4 rounded-lg bg-slate-800/70 border border-slate-700/80 space-y-1">
              <span class="text-teal-300 text-[11px] font-semibold uppercase tracking-wider">Peak Queue Hour</span>
              <h4 class="text-base font-bold text-white">
                <asp:Label ID="lblPeakHour" runat="server" Text="N/A"></asp:Label>
              </h4>
              <p class="text-xs text-slate-300">
                <asp:Label ID="lblQueueAdviceSub" runat="server" Text="No active waiting tokens in this range."></asp:Label>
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

        <!-- Daily Trend & Peak Hours Charts -->
        <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div class="qs-panel p-5 sm:p-6 space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="font-bold text-sm text-slate-900">Daily Queue &amp; Completion Trend</h3>
              <span class="text-xs text-slate-500">Total vs Completed</span>
            </div>
            <div class="h-64 w-full relative">
              <canvas id="analyticsDailyChart"></canvas>
              <div id="emptyDailyMsg" class="hidden absolute inset-0 flex items-center justify-center text-xs text-slate-500 bg-slate-50/70 rounded-lg">
                No daily queue records found for the selected date range.
              </div>
            </div>
          </div>

          <div class="qs-panel p-5 sm:p-6 space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="font-bold text-sm text-slate-900">Peak Queue Hours</h3>
              <span class="text-xs text-slate-500">By hour of day</span>
            </div>
            <div class="h-64 w-full relative">
              <canvas id="analyticsHourlyChart"></canvas>
              <div id="emptyHourlyMsg" class="hidden absolute inset-0 flex items-center justify-center text-xs text-slate-500 bg-slate-50/70 rounded-lg">
                No hourly activity recorded for the selected date range.
              </div>
            </div>
          </div>
        </div>

        <!-- Status & Service Charts -->
        <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div class="qs-panel p-5 sm:p-6 space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="font-bold text-sm text-slate-900">Token Status Breakdown</h3>
              <span class="text-xs text-slate-500">Selected range</span>
            </div>
            <div class="h-64 w-full relative">
              <canvas id="analyticsStatusChart"></canvas>
              <div id="emptyStatusMsg" class="hidden absolute inset-0 flex items-center justify-center text-xs text-slate-500 bg-slate-50/70 rounded-lg">
                No token records found for the selected date range.
              </div>
            </div>
          </div>

          <div class="qs-panel p-5 sm:p-6 space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="font-bold text-sm text-slate-900">Service-Wise Token Volume</h3>
              <span class="text-xs text-slate-500">By service desk</span>
            </div>
            <div class="h-64 w-full relative">
              <canvas id="analyticsServicesChart"></canvas>
              <div id="emptyServiceMsg" class="hidden absolute inset-0 flex items-center justify-center text-xs text-slate-500 bg-slate-50/70 rounded-lg">
                No service token volume found for the selected date range.
              </div>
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
                <asp:BoundField DataField="CancelledCount" HeaderText="Cancelled" ItemStyle-CssClass="font-semibold text-red-600 tabular-nums" />
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">
                  No queue token history found for the selected date range.
                </div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

        <!-- Recent Customer Activity Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="font-bold text-sm text-slate-900">Recent Customer Activity</h3>
            <p class="text-xs text-slate-500 mt-0.5">Latest queue tokens recorded in the selected date range (up to 25 rows)</p>
          </div>
          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewRecentActivity" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:BoundField DataField="TokenNumber" HeaderText="Token #" ItemStyle-CssClass="font-mono font-semibold text-slate-900" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" ItemStyle-CssClass="font-medium text-slate-800" />
                <asp:BoundField DataField="ServiceName" HeaderText="Service" />
                <asp:BoundField DataField="QueueType" HeaderText="Type" />
                <asp:BoundField DataField="Status" HeaderText="Status" ItemStyle-CssClass="font-semibold" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Created" DataFormatString="{0:dd MMM yyyy HH:mm}" ItemStyle-CssClass="tabular-nums text-slate-600" />
              </Columns>
              <EmptyDataTemplate>
                <div class="py-8 text-center text-slate-500 text-xs">No customer token activity found in the selected date range.</div>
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
                <asp:TemplateField HeaderText="Avg Rating">
                  <ItemTemplate>
                    <%# (Eval("ReviewCount") != DBNull.Value && Convert.ToInt32(Eval("ReviewCount")) > 0 && Eval("AvgRating") != DBNull.Value)
                        ? string.Format("{0:0.0} ★ ({1})", Eval("AvgRating"), Eval("ReviewCount"))
                        : "N/A" %>
                  </ItemTemplate>
                  <ItemStyle CssClass="tabular-nums text-amber-600 font-semibold" />
                </asp:TemplateField>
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
      const statusTotal = statusData.reduce((a, b) => a + b, 0);
      const serviceLabels = <%= ServiceLabelsJson %>;
      const serviceCounts = <%= ServiceCountsJson %>;
      const dailyLabels = <%= DailyLabelsJson %>;
      const dailyTotals = <%= DailyTotalsJson %>;
      const dailyCompleted = <%= DailyCompletedJson %>;
      const hourlyLabels = <%= HourlyLabelsJson %>;
      const hourlyCounts = <%= HourlyCountsJson %>;

      const showEmpty = (canvasId, msgId) => {
        const c = document.getElementById(canvasId);
        const m = document.getElementById(msgId);
        if (c) c.classList.add('hidden');
        if (m) m.classList.remove('hidden');
      };

      const makeGradient = (canvas, topColor, bottomColor) => {
        const ctx = canvas.getContext('2d');
        const g = ctx.createLinearGradient(0, 0, 0, 240);
        g.addColorStop(0, topColor);
        g.addColorStop(1, bottomColor);
        return g;
      };

      const makeHGradient = (canvas, leftColor, rightColor) => {
        const ctx = canvas.getContext('2d');
        const g = ctx.createLinearGradient(0, 0, 420, 0);
        g.addColorStop(0, leftColor);
        g.addColorStop(1, rightColor);
        return g;
      };

      if (dailyLabels.length === 0) {
        showEmpty('analyticsDailyChart', 'emptyDailyMsg');
      } else if (typeof Chart !== 'undefined') {
        const dailyCanvas = document.getElementById('analyticsDailyChart');
        new Chart(dailyCanvas, {
          type: 'line',
          data: {
            labels: dailyLabels,
            datasets: [
              {
                label: 'Total Tokens',
                data: dailyTotals,
                borderColor: '#2563EB',
                backgroundColor: makeGradient(dailyCanvas, 'rgba(37, 99, 235, 0.22)', 'rgba(37, 99, 235, 0.01)'),
                borderWidth: 2.5,
                pointRadius: 3.5,
                pointHoverRadius: 6,
                pointBackgroundColor: '#FFFFFF',
                pointBorderColor: '#2563EB',
                pointBorderWidth: 2,
                fill: true,
                tension: 0.35
              },
              {
                label: 'Completed',
                data: dailyCompleted,
                borderColor: '#10B981',
                backgroundColor: makeGradient(dailyCanvas, 'rgba(16, 185, 129, 0.16)', 'rgba(16, 185, 129, 0.01)'),
                borderWidth: 2.25,
                pointRadius: 3,
                pointHoverRadius: 5.5,
                pointBackgroundColor: '#FFFFFF',
                pointBorderColor: '#10B981',
                pointBorderWidth: 2,
                fill: true,
                tension: 0.35
              }
            ]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            interaction: { mode: 'index', intersect: false },
            scales: {
              x: { ticks: { color: '#64748B', font: { size: 11 }, maxRotation: 0, autoSkip: true }, grid: { display: false } },
              y: { beginAtZero: true, suggestedMax: Math.max(4, ...dailyTotals) + 1, ticks: { color: '#64748B', precision: 0, font: { size: 11 } }, grid: { color: '#F1F5F9', borderDash: [4, 4] } }
            },
            plugins: {
              legend: { position: 'bottom', labels: { color: '#334155', usePointStyle: true, pointStyle: 'circle', boxWidth: 8, padding: 14, font: { size: 11, weight: '600' } } },
              tooltip: { backgroundColor: '#0F172A', padding: 10, cornerRadius: 8 }
            }
          }
        });
      }

      if (hourlyLabels.length === 0) {
        showEmpty('analyticsHourlyChart', 'emptyHourlyMsg');
      } else if (typeof Chart !== 'undefined') {
        const hourlyCanvas = document.getElementById('analyticsHourlyChart');
        const peakVal = Math.max(...hourlyCounts);
        new Chart(hourlyCanvas, {
          type: 'bar',
          data: {
            labels: hourlyLabels,
            datasets: [{
              label: 'Tokens',
              data: hourlyCounts,
              backgroundColor: hourlyCounts.map(v => v > 0 && v === peakVal ? '#0D9488' : (v > 0 ? '#5EEAD4' : '#E2E8F0')),
              borderRadius: 6,
              borderSkipped: false,
              maxBarThickness: 18
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
              x: { ticks: { color: '#64748B', font: { size: 10 }, maxTicksLimit: 8 }, grid: { display: false } },
              y: { beginAtZero: true, suggestedMax: Math.max(4, peakVal) + 1, ticks: { color: '#64748B', precision: 0, font: { size: 11 } }, grid: { color: '#F1F5F9', borderDash: [4, 4] } }
            },
            plugins: {
              legend: { display: false },
              tooltip: { backgroundColor: '#0F172A', padding: 10, cornerRadius: 8 }
            }
          }
        });
      }

      if (statusTotal === 0) {
        showEmpty('analyticsStatusChart', 'emptyStatusMsg');
      } else if (typeof Chart !== 'undefined') {
        const centerTextPlugin = {
          id: 'centerTotal',
          afterDraw(chart) {
            const { ctx, chartArea } = chart;
            if (!chartArea) return;
            const cx = (chartArea.left + chartArea.right) / 2;
            const cy = (chartArea.top + chartArea.bottom) / 2;
            ctx.save();
            ctx.textAlign = 'center';
            ctx.textBaseline = 'middle';
            ctx.fillStyle = '#0F172A';
            ctx.font = '700 22px Inter, system-ui, sans-serif';
            ctx.fillText(String(statusTotal), cx, cy - 8);
            ctx.fillStyle = '#64748B';
            ctx.font = '600 10px Inter, system-ui, sans-serif';
            ctx.fillText('TOTAL TOKENS', cx, cy + 12);
            ctx.restore();
          }
        };
        new Chart(document.getElementById('analyticsStatusChart'), {
          type: 'doughnut',
          data: {
            labels: ['Waiting', 'Serving', 'Completed', 'Skipped', 'Cancelled'],
            datasets: [{
              data: statusData,
              backgroundColor: ['#F59E0B', '#0D9488', '#10B981', '#94A3B8', '#EF4444'],
              borderColor: '#FFFFFF',
              borderWidth: 3,
              hoverOffset: 6
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: '68%',
            plugins: {
              legend: { position: 'bottom', labels: { color: '#334155', usePointStyle: true, pointStyle: 'circle', boxWidth: 8, padding: 12, font: { size: 11, weight: '600' } } },
              tooltip: {
                backgroundColor: '#0F172A',
                padding: 10,
                cornerRadius: 8,
                callbacks: {
                  label: (ctx) => {
                    const pct = statusTotal > 0 ? Math.round((ctx.raw / statusTotal) * 100) : 0;
                    return ` ${ctx.label}: ${ctx.raw} (${pct}%)`;
                  }
                }
              }
            }
          },
          plugins: [centerTextPlugin]
        });
      }

      if (serviceLabels.length === 0) {
        showEmpty('analyticsServicesChart', 'emptyServiceMsg');
      } else if (typeof Chart !== 'undefined') {
        const svcCanvas = document.getElementById('analyticsServicesChart');
        new Chart(svcCanvas, {
          type: 'bar',
          data: {
            labels: serviceLabels,
            datasets: [{
              label: 'Tokens',
              data: serviceCounts,
              backgroundColor: makeHGradient(svcCanvas, '#3B82F6', '#0D9488'),
              borderRadius: 8,
              borderSkipped: false,
              maxBarThickness: 28
            }]
          },
          options: {
            indexAxis: 'y',
            responsive: true,
            maintainAspectRatio: false,
            scales: {
              x: { beginAtZero: true, suggestedMax: Math.max(4, ...serviceCounts) + 1, ticks: { color: '#64748B', precision: 0, font: { size: 11 } }, grid: { color: '#F1F5F9', borderDash: [4, 4] } },
              y: { ticks: { color: '#334155', font: { size: 11, weight: '600' } }, grid: { display: false } }
            },
            plugins: {
              legend: { display: false },
              tooltip: { backgroundColor: '#0F172A', padding: 10, cornerRadius: 8 }
            }
          }
        });
      }
    });
  </script>
</body>
</html>
