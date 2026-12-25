<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="QueueSense.Business.Dashboard" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Operations Dashboard — <%= Session["name"] != null ? Session["name"].ToString() : "Business Portal" %> | QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="bizSidebarContainer" class="shrink-0" data-user="<%= Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "") %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="flex items-center gap-2.5 min-w-0">
          <div class="min-w-0">
            <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate"><%= HttpUtility.HtmlEncode(Session["name"] != null ? Session["name"].ToString() : "Business Operations") %></h1>
            <% if (Session["cat"] != null && Session["cat"].ToString() != "") { %>
            <p class="text-xs text-slate-500 hidden sm:block truncate"><%= HttpUtility.HtmlEncode(Session["cat"].ToString()) %></p>
            <% } %>
          </div>
        </div>

        <div class="flex items-center gap-2 shrink-0">
          <a href="analytics.aspx" class="qs-btn qs-btn-outline py-1.5 px-3 text-xs hidden sm:inline-flex">Analytics</a>
          <a href="queue-management.aspx" class="qs-btn qs-btn-secondary py-1.5 px-3.5 text-xs">
            Queue Desk &rarr;
          </a>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 space-y-6 max-w-7xl w-full mx-auto">

        <!-- KPI Cards -->
        <div class="grid grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Waiting Tokens</span>
            <div class="flex items-baseline justify-between gap-2">
              <asp:Label ID="lblWaiting" runat="server" Text="0" CssClass="text-2xl font-bold text-slate-900 tabular-nums"></asp:Label>
              <asp:Label ID="lblCrowdLevel" runat="server" Text="-" CssClass="text-xs font-semibold px-2 py-0.5 rounded-md bg-teal-50 text-teal-700 border border-teal-200"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">Currently in line</p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Now Serving</span>
            <div class="flex items-baseline justify-between">
              <asp:Label ID="lblServing" runat="server" Text="0" CssClass="text-2xl font-bold text-teal-700 tabular-nums"></asp:Label>
              <span class="text-xs text-emerald-700 font-medium">At counters</span>
            </div>
            <p class="text-xs text-slate-500">Active desk sessions</p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Completed</span>
            <div class="flex items-baseline justify-between">
              <asp:Label ID="lblCompleted" runat="server" Text="0" CssClass="text-2xl font-bold text-blue-600 tabular-nums"></asp:Label>
              <span class="text-xs text-slate-500 font-medium">Served</span>
            </div>
            <p class="text-xs text-slate-500">Finished visits</p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Service Counters</span>
            <div class="flex items-baseline justify-between">
              <asp:Label ID="lblCounters" runat="server" Text="0" CssClass="text-2xl font-bold text-slate-900 tabular-nums"></asp:Label>
              <a href="services-counters.aspx" class="text-xs text-teal-700 font-semibold hover:underline">Manage &rarr;</a>
            </div>
            <p class="text-xs text-slate-500">Configured desks</p>
          </div>
        </div>

        <!-- Active Desk Callout -->
        <div class="bg-slate-900 text-white p-5 sm:p-6 rounded-xl border border-slate-800 flex flex-col md:flex-row md:items-center justify-between gap-4">
          <div class="space-y-1">
            <div class="flex items-center gap-2 text-teal-400 font-semibold text-xs uppercase tracking-wider">
              <span class="pulse-dot pulse-dot-low"></span> Desk Status
            </div>
            <h2 class="text-lg sm:text-xl font-bold text-white">
              <asp:Label ID="lblNowServing" runat="server" Text="No Active Tokens Yet"></asp:Label>
            </h2>
            <p class="text-xs sm:text-sm text-slate-300">
              <asp:Label ID="lblNowServingSub" runat="server" Text="Tokens booked for your venue appear automatically in Queue Desk."></asp:Label>
            </p>
          </div>

          <div class="flex items-center gap-2.5 shrink-0">
            <a href="crowd-management.aspx" class="qs-btn qs-btn-outline py-2 px-3.5 text-xs">Update Crowd</a>
            <a href="queue-management.aspx" class="qs-btn qs-btn-secondary py-2 px-4 text-xs">
              Open Queue Desk
            </a>
          </div>
        </div>

        <!-- Live Queue Tokens Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between gap-3">
            <div>
              <h3 class="text-sm font-bold text-slate-900">Recent Queue Tokens</h3>
              <p class="text-xs text-slate-500">Latest bookings and walk-in tokens for your venue</p>
            </div>
            <a href="queue-management.aspx" class="text-xs font-semibold text-teal-700 hover:underline shrink-0">Manage Queue &rarr;</a>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:BoundField DataField="TokenNumber" HeaderText="Token #" ItemStyle-CssClass="font-bold text-teal-700 qs-mono" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" ItemStyle-CssClass="font-semibold text-slate-900" />
                <asp:BoundField DataField="ServiceName" HeaderText="Service" ItemStyle-CssClass="text-slate-600" />
                <asp:BoundField DataField="JoinedTime" HeaderText="Time" ItemStyle-CssClass="text-slate-500 tabular-nums" />
                <asp:BoundField DataField="Status" HeaderText="Status" ItemStyle-CssClass="font-semibold text-slate-800" />
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">
                  No queue tokens booked for your business yet.
                </div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

        <!-- Business Notifications -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between gap-3">
            <div class="flex items-center gap-2.5">
              <h3 class="font-bold text-sm text-slate-900">Recent Alerts &amp; Notifications</h3>
              <asp:Label ID="lblUnreadNotifs" runat="server" Text="0 Unread" CssClass="px-2 py-0.5 rounded-md text-[11px] font-semibold bg-teal-50 text-teal-700 border border-teal-200 tabular-nums"></asp:Label>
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
                <div class="py-8 text-center text-slate-500 text-xs">No notifications yet for your business.</div>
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
        document.getElementById('bizSidebarContainer').innerHTML = UI.renderBusinessSidebar('overview', '../');
      }
    });
  </script>
</body>
</html>
