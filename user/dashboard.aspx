<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="QueueSense.User.Dashboard" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Dashboard — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" data-user="<%= HttpUtility.HtmlAttributeEncode(Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "")) %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Welcome, <%= HttpUtility.HtmlEncode(Session["name"] != null ? Session["name"].ToString() : "Member") %></h1>
          <p class="text-xs text-slate-500 hidden sm:block">Overview of your active queue tokens, position, and account activity</p>
        </div>

        <div class="flex items-center gap-2 shrink-0">
          <a href="my-queue.aspx" class="hidden sm:inline-flex items-center gap-2 bg-emerald-50 text-emerald-800 border border-emerald-200 px-3 py-1.5 rounded-lg text-xs font-semibold hover:bg-emerald-100 transition-colors">
            <span class="pulse-dot pulse-dot-low"></span>
            <asp:Label ID="lblTopToken" runat="server" Text="No Active Token"></asp:Label>
          </a>
          <a href="notifications.aspx" class="qs-btn qs-btn-outline py-1.5 px-3 text-xs hidden md:inline-flex">
            Notifications (<asp:Label ID="lblUnreadBadge" runat="server" Text="0"></asp:Label>)
          </a>
          <a href="../explore.aspx" class="qs-btn qs-btn-primary py-1.5 px-3 text-xs">
            Find Venues
          </a>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 space-y-6 max-w-6xl w-full mx-auto">

        <asp:Panel ID="pnlDemoNotice" runat="server" Visible="false" CssClass="p-3.5 rounded-xl bg-amber-50 border border-amber-200 text-amber-900 text-xs font-medium">
          Demo / Test Account: This account is isolated from real business queues and production statistics.
        </asp:Panel>

        <!-- Primary KPI Summary -->
        <div class="grid grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Active Token</span>
            <div class="flex items-baseline justify-between gap-2">
              <asp:Label ID="lblActiveToken" runat="server" Text="None" CssClass="text-xl sm:text-2xl font-bold text-blue-600 qs-mono"></asp:Label>
              <asp:Label ID="lblActiveStatus" runat="server" Text="-" CssClass="text-[11px] font-semibold px-2 py-0.5 rounded-md bg-slate-100 text-slate-700"></asp:Label>
            </div>
            <asp:Label ID="lblActiveBiz" runat="server" Text="No active queue" CssClass="text-xs text-slate-500 block truncate"></asp:Label>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Queue Position &amp; Wait</span>
            <div class="flex items-baseline justify-between gap-2">
              <asp:Label ID="lblQueuePos" runat="server" Text="-" CssClass="text-xl sm:text-2xl font-bold text-slate-900 tabular-nums"></asp:Label>
              <asp:Label ID="lblEstWait" runat="server" Text="-" CssClass="text-xs font-semibold text-teal-700 tabular-nums"></asp:Label>
            </div>
            <p class="text-xs text-slate-500">Current live estimate</p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Completed Visits</span>
            <div class="flex items-baseline justify-between">
              <asp:Label ID="lblCompletedCount" runat="server" Text="0" CssClass="text-xl sm:text-2xl font-bold text-emerald-700 tabular-nums"></asp:Label>
              <a href="history.aspx?status=completed" class="text-xs text-blue-600 font-semibold hover:underline">History &rarr;</a>
            </div>
            <p class="text-xs text-slate-500">Served tokens</p>
          </div>

          <div class="qs-panel p-4 sm:p-5 space-y-1.5">
            <span class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Cancelled Tokens</span>
            <div class="flex items-baseline justify-between">
              <asp:Label ID="lblCancelledCount" runat="server" Text="0" CssClass="text-xl sm:text-2xl font-bold text-slate-900 tabular-nums"></asp:Label>
              <a href="history.aspx?status=cancelled" class="text-xs text-blue-600 font-semibold hover:underline">View &rarr;</a>
            </div>
            <p class="text-xs text-slate-500">Cancelled bookings</p>
          </div>
        </div>

        <!-- Live Queue Status Banner -->
        <div class="bg-slate-900 text-white rounded-xl p-5 sm:p-6 border border-slate-800 flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <div class="space-y-1">
            <span class="text-[11px] font-semibold uppercase tracking-wider text-teal-400">Current Queue Status</span>
            <h2 class="text-lg sm:text-xl font-bold text-white">
              <asp:Label ID="lblHeroTitle" runat="server" Text="No Active Queue Right Now"></asp:Label>
            </h2>
            <p class="text-xs sm:text-sm text-slate-300">
              <asp:Label ID="lblHeroSub" runat="server" Text="Find an active business and take a token to track your turn live."></asp:Label>
            </p>
          </div>
          <div class="flex items-center gap-2.5 shrink-0">
            <a href="my-queue.aspx" class="qs-btn qs-btn-primary py-2 px-4 text-xs">
              Book or Manage Token
            </a>
          </div>
        </div>

        <!-- Secondary Account Widgets -->
        <div class="grid grid-cols-1 lg:grid-cols-3 gap-4">
          <div class="qs-panel p-5 space-y-2">
            <div class="flex items-center justify-between">
              <h3 class="text-sm font-bold text-slate-900">Profile Snapshot</h3>
              <a href="profile.aspx" class="text-xs font-semibold text-blue-600 hover:underline">Edit &rarr;</a>
            </div>
            <p class="text-xs font-semibold text-slate-800"><asp:Label ID="lblProfName" runat="server"></asp:Label></p>
            <p class="text-xs text-slate-500"><asp:Label ID="lblProfEmail" runat="server"></asp:Label></p>
            <p class="text-xs text-slate-500 tabular-nums"><asp:Label ID="lblProfPhone" runat="server"></asp:Label></p>
          </div>

          <div class="qs-panel p-5 space-y-2">
            <div class="flex items-center justify-between">
              <h3 class="text-sm font-bold text-slate-900">Saved Businesses</h3>
              <a href="favorites.aspx" class="text-xs font-semibold text-blue-600 hover:underline">Open &rarr;</a>
            </div>
            <p class="text-2xl font-bold text-slate-900 tabular-nums"><asp:Label ID="lblFavCount" runat="server" Text="0"></asp:Label></p>
            <p class="text-xs text-slate-500">Active businesses bookmarked for quick access.</p>
          </div>

          <div class="qs-panel p-5 space-y-2">
            <div class="flex items-center justify-between">
              <h3 class="text-sm font-bold text-slate-900">Notifications &amp; Support</h3>
              <a href="notifications.aspx" class="text-xs font-semibold text-blue-600 hover:underline">Inbox &rarr;</a>
            </div>
            <div class="flex items-baseline gap-4">
              <div>
                <p class="text-2xl font-bold text-blue-700 tabular-nums"><asp:Label ID="lblUnreadCount" runat="server" Text="0"></asp:Label></p>
                <p class="text-[11px] text-slate-500">Unread alerts</p>
              </div>
              <div>
                <p class="text-2xl font-bold text-slate-900 tabular-nums"><asp:Label ID="lblComplaintCount" runat="server" Text="0"></asp:Label></p>
                <p class="text-[11px] text-slate-500">Support tickets</p>
              </div>
            </div>
          </div>
        </div>

        <!-- Recent Queue Tokens Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between">
            <div>
              <h3 class="font-bold text-sm text-slate-900">Recent Queue Tokens</h3>
              <p class="text-xs text-slate-500">Your latest online tokens and live status</p>
            </div>
            <a href="history.aspx" class="text-xs font-semibold text-blue-600 hover:underline">Full history &rarr;</a>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="Token #">
                  <ItemStyle CssClass="font-bold text-blue-600 qs-mono" />
                  <ItemTemplate><a href='token-confirmation.aspx?id=<%# Eval("Id") %>' class="hover:underline"><%# HttpUtility.HtmlEncode(Eval("TokenNumber").ToString()) %></a></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("BusinessName").ToString()) %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Service">
                  <ItemStyle CssClass="text-slate-600" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("ServiceName").ToString()) %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Position">
                  <ItemStyle CssClass="tabular-nums font-medium" />
                  <ItemTemplate><%# Convert.ToInt32(Eval("QueuePosition")) > 0 ? ("#" + Eval("QueuePosition")) : "-" %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Est. Wait">
                  <ItemStyle CssClass="tabular-nums text-slate-600" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("EstimatedWaitDisplay").ToString()) %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Serving" ? "qs-badge badge-crowd-low" : (Eval("Status").ToString() == "Completed" ? "qs-badge bg-blue-50 text-blue-700 border border-blue-200" : (Eval("Status").ToString() == "Cancelled" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate")) %>'>
                      <%# HttpUtility.HtmlEncode(Eval("Status").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">
                  You haven't booked any queue tokens yet. <a href="my-queue.aspx" class="text-blue-600 font-semibold hover:underline">Book your first token</a>.
                </div>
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
      if (typeof UI !== 'undefined' && UI.renderUserSidebar) {
        document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('overview', '../');
      }
    });
  </script>
</body>
</html>
