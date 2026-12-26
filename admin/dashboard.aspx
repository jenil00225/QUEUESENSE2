<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="QueueSense.Admin.Dashboard" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Platform Admin — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="adminSidebarContainer"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Platform Overview</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Monitor registered users, business approvals, and live queue volume</p>
        </div>

        <div class="flex items-center gap-2 shrink-0">
          <a href="queue-monitoring.aspx" class="qs-btn qs-btn-indigo py-1.5 px-3.5 text-xs">Queue Monitor</a>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <!-- KPI Summary -->
        <div class="grid grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Registered Users</span>
            <div class="flex items-baseline justify-between">
              <asp:Label ID="lblTotalUsers" runat="server" Text="0" CssClass="text-2xl font-bold text-slate-900 tabular-nums"></asp:Label>
              <a href="users.aspx" class="text-xs font-semibold text-indigo-600 hover:underline">Manage &rarr;</a>
            </div>
            <p class="text-xs text-slate-500">
              <asp:Label ID="lblDemoNote" runat="server" Text="Genuine accounts (demo excluded)"></asp:Label>
            </p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Businesses</span>
            <div class="flex items-baseline justify-between gap-2">
              <asp:Label ID="lblTotalBiz" runat="server" Text="0" CssClass="text-2xl font-bold text-teal-700 tabular-nums"></asp:Label>
              <a href="businesses.aspx" class="text-xs font-semibold text-amber-700 hover:underline">
                <asp:Label ID="lblPendingBiz" runat="server" Text="0 Pending"></asp:Label> &rarr;
              </a>
            </div>
            <p class="text-xs text-slate-500">Registered facilities</p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Active Categories</span>
            <div class="flex items-baseline justify-between">
              <asp:Label ID="lblTotalCats" runat="server" Text="0" CssClass="text-2xl font-bold text-indigo-600 tabular-nums"></asp:Label>
              <a href="categories.aspx" class="text-xs font-semibold text-indigo-600 hover:underline">Manage &rarr;</a>
            </div>
            <p class="text-xs text-slate-500">Published sectors</p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Queue Tokens</span>
            <div class="flex items-baseline justify-between">
              <asp:Label ID="lblTotalTokens" runat="server" Text="0" CssClass="text-2xl font-bold text-blue-600 tabular-nums"></asp:Label>
              <a href="queue-monitoring.aspx" class="text-xs font-semibold text-blue-600 hover:underline">Monitor &rarr;</a>
            </div>
            <p class="text-xs text-slate-500">Total tokens issued</p>
          </div>
        </div>

        <!-- Category-Wise Performance & Queue Summary -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between">
            <div>
              <h3 class="font-bold text-sm text-slate-900">Category-Wise Bookings &amp; Performance</h3>
              <p class="text-xs text-slate-500">Aggregated live metrics across all registered venues</p>
            </div>
            <a href="categories.aspx" class="text-xs font-semibold text-indigo-600 hover:underline">Manage Categories &rarr;</a>
          </div>
          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewCategoryPerf" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:BoundField DataField="CategoryName" HeaderText="Category" ItemStyle-CssClass="font-semibold text-slate-900" />
                <asp:BoundField DataField="BusinessCount" HeaderText="Businesses" ItemStyle-CssClass="tabular-nums font-medium" />
                <asp:BoundField DataField="TotalBookings" HeaderText="Total Bookings" ItemStyle-CssClass="tabular-nums font-bold text-blue-600" />
                <asp:BoundField DataField="CompletedBookings" HeaderText="Completed" ItemStyle-CssClass="tabular-nums text-emerald-700 font-semibold" />
                <asp:BoundField DataField="AvgWaitMinutes" HeaderText="Avg Wait (min)" DataFormatString="{0:0.0} min" ItemStyle-CssClass="tabular-nums text-slate-600" />
              </Columns>
              <EmptyDataTemplate>
                <div class="py-8 text-center text-slate-500 text-xs">No category booking metrics recorded yet.</div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

        <!-- Recent Queues & Businesses -->
        <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div class="qs-panel overflow-hidden">
            <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between">
              <h3 class="font-bold text-sm text-slate-900">Recent Queue Activity</h3>
              <a href="queue-monitoring.aspx" class="text-xs font-semibold text-indigo-600 hover:underline">View all &rarr;</a>
            </div>

            <div class="overflow-x-auto">
              <asp:GridView ID="GridViewQueues" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
                <Columns>
                  <asp:BoundField DataField="TokenNumber" HeaderText="Token" ItemStyle-CssClass="font-bold text-blue-600 qs-mono" />
                  <asp:BoundField DataField="BusinessName" HeaderText="Business" ItemStyle-CssClass="font-semibold text-slate-900" />
                  <asp:BoundField DataField="CustomerName" HeaderText="Customer" ItemStyle-CssClass="text-slate-600" />
                  <asp:BoundField DataField="Status" HeaderText="Status" ItemStyle-CssClass="font-semibold text-amber-700" />
                </Columns>
                <EmptyDataTemplate>
                  <div class="py-8 text-center text-slate-500 text-xs">No queue tokens yet.</div>
                </EmptyDataTemplate>
              </asp:GridView>
            </div>
          </div>

          <div class="qs-panel overflow-hidden">
            <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between">
              <h3 class="font-bold text-sm text-slate-900">Registered Businesses</h3>
              <a href="businesses.aspx" class="text-xs font-semibold text-teal-700 hover:underline">Approvals &rarr;</a>
            </div>

            <div class="overflow-x-auto">
              <asp:GridView ID="GridViewBusinesses" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
                <Columns>
                  <asp:BoundField DataField="BusinessName" HeaderText="Business" ItemStyle-CssClass="font-semibold text-slate-900" />
                  <asp:BoundField DataField="Category" HeaderText="Category" ItemStyle-CssClass="text-slate-600" />
                  <asp:BoundField DataField="Capacity" HeaderText="Capacity" ItemStyle-CssClass="tabular-nums text-slate-700" />
                  <asp:BoundField DataField="Status" HeaderText="Status" ItemStyle-CssClass="font-semibold text-emerald-700" />
                </Columns>
                <EmptyDataTemplate>
                  <div class="py-8 text-center text-slate-500 text-xs">No businesses registered yet.</div>
                </EmptyDataTemplate>
              </asp:GridView>
            </div>
          </div>
        </div>

        <!-- Platform Notifications -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between gap-3">
            <div class="flex items-center gap-2.5">
              <h3 class="font-bold text-sm text-slate-900">Platform Alerts &amp; Notifications</h3>
              <asp:Label ID="lblUnreadNotifs" runat="server" Text="0 Unread" CssClass="px-2 py-0.5 rounded-md text-[11px] font-semibold bg-indigo-50 text-indigo-700 border border-indigo-200 tabular-nums"></asp:Label>
            </div>
            <asp:LinkButton ID="btnMarkAllNotifs" runat="server" OnClick="btnMarkAllNotifs_Click" CssClass="qs-btn qs-btn-outline py-1 px-3 text-xs">Mark All Read</asp:LinkButton>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewNotifs" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:BoundField DataField="Title" HeaderText="Alert" ItemStyle-CssClass="font-semibold text-slate-900" />
                <asp:BoundField DataField="Message" HeaderText="Details" ItemStyle-CssClass="text-slate-600" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Time" DataFormatString="{0:dd MMM, hh:mm tt}" ItemStyle-CssClass="text-slate-500 tabular-nums whitespace-nowrap" />
                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Convert.ToBoolean(Eval("IsRead")) ? "text-xs text-slate-400 font-medium" : "qs-badge bg-amber-50 text-amber-800 border border-amber-200" %>'>
                      <%# Convert.ToBoolean(Eval("IsRead")) ? "Read" : "Unread" %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-8 text-center text-slate-500 text-xs">No platform notifications yet.</div>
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
      if (typeof UI !== 'undefined' && UI.renderAdminSidebar) {
        document.getElementById('adminSidebarContainer').innerHTML = UI.renderAdminSidebar('overview', '../');
      }
    });
  </script>
</body>
</html>
