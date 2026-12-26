<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="token-confirmation.aspx.cs" Inherits="QueueSense.User.TokenConfirmation" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Token Confirmation — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" class="shrink-0" data-user="<%= HttpUtility.HtmlAttributeEncode(Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "")) %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Queue Token Details</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Live confirmation and current turn estimate</p>
        </div>
        <a href="my-queue.aspx" class="qs-btn qs-btn-outline text-xs py-1.5 px-3 shrink-0">&larr; My Queue</a>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-3xl w-full mx-auto space-y-6">

        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="qs-panel p-10 text-center space-y-3">
          <h2 class="text-base font-bold text-slate-900">Token not found</h2>
          <p class="text-xs text-slate-500">This token does not exist or belongs to another account.</p>
          <a href="my-queue.aspx" class="inline-flex qs-btn qs-btn-primary text-xs px-4 py-2">Back to My Queue</a>
        </asp:Panel>

        <asp:Panel ID="pnlCreated" runat="server" Visible="false" CssClass="p-4 rounded-xl bg-emerald-50 border border-emerald-200 text-emerald-900 text-xs font-medium">
          Your online queue token has been generated and saved. A confirmation notification has been added to your inbox.
        </asp:Panel>

        <asp:Panel ID="pnlDetails" runat="server" Visible="false" CssClass="qs-panel overflow-hidden">
          <div class="bg-slate-900 text-white p-6 sm:p-8 text-center space-y-2">
            <span class="text-[11px] font-semibold uppercase tracking-wider text-teal-400">Your Token Number</span>
            <div class="text-4xl sm:text-5xl font-bold qs-mono tracking-tight">
              <asp:Label ID="lblTokenNumber" runat="server"></asp:Label>
            </div>
            <div class="pt-1">
              <asp:Label ID="lblStatusBadge" runat="server" CssClass="inline-flex px-3 py-1 rounded-full text-xs font-semibold bg-white/15 text-white border border-white/25"></asp:Label>
            </div>
          </div>

          <div class="p-6 space-y-6">
            <div class="grid grid-cols-2 sm:grid-cols-4 gap-3 text-center">
              <div class="p-3 rounded-lg bg-slate-50 border border-slate-200">
                <span class="block text-[10px] font-semibold uppercase text-slate-500">Now Serving</span>
                <asp:Label ID="lblNowServing" runat="server" CssClass="text-base font-bold text-slate-900 qs-mono"></asp:Label>
              </div>
              <div class="p-3 rounded-lg bg-slate-50 border border-slate-200">
                <span class="block text-[10px] font-semibold uppercase text-slate-500">Your Position</span>
                <asp:Label ID="lblPosition" runat="server" CssClass="text-base font-bold text-blue-700 tabular-nums"></asp:Label>
              </div>
              <div class="p-3 rounded-lg bg-slate-50 border border-slate-200">
                <span class="block text-[10px] font-semibold uppercase text-slate-500">Est. Wait</span>
                <asp:Label ID="lblEta" runat="server" CssClass="text-base font-bold text-slate-900 tabular-nums"></asp:Label>
              </div>
              <div class="p-3 rounded-lg bg-slate-50 border border-slate-200">
                <span class="block text-[10px] font-semibold uppercase text-slate-500">Source</span>
                <asp:Label ID="lblSource" runat="server" CssClass="text-base font-bold text-teal-700"></asp:Label>
              </div>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4 text-xs border-t border-slate-100 pt-5">
              <div>
                <span class="text-slate-500 block">Business</span>
                <asp:Label ID="lblBusiness" runat="server" CssClass="font-semibold text-slate-900 text-sm"></asp:Label>
              </div>
              <div>
                <span class="text-slate-500 block">Service</span>
                <asp:Label ID="lblService" runat="server" CssClass="font-semibold text-slate-900 text-sm"></asp:Label>
              </div>
              <div>
                <span class="text-slate-500 block">Customer</span>
                <asp:Label ID="lblCustomer" runat="server" CssClass="font-semibold text-slate-900 text-sm"></asp:Label>
              </div>
              <div>
                <span class="text-slate-500 block">Joined Time</span>
                <asp:Label ID="lblJoinedTime" runat="server" CssClass="font-semibold text-slate-900 text-sm tabular-nums"></asp:Label>
              </div>
            </div>

            <asp:Panel ID="pnlPaused" runat="server" Visible="false" CssClass="p-3 rounded-lg bg-amber-50 border border-amber-200 text-amber-900 text-xs font-medium">
              <asp:Label ID="lblPaused" runat="server"></asp:Label>
            </asp:Panel>

            <div class="pt-4 border-t border-slate-100 flex flex-wrap items-center justify-between gap-3 print:hidden">
              <div class="flex items-center gap-2">
                <a href="my-queue.aspx" class="qs-btn qs-btn-primary text-xs px-4 py-2">Track My Queue</a>
                <a href="dashboard.aspx" class="qs-btn qs-btn-outline text-xs px-4 py-2">Dashboard</a>
              </div>
              <button type="button" onclick="window.print()" class="qs-btn qs-btn-outline text-xs px-4 py-2">Print Ticket</button>
            </div>
          </div>
        </asp:Panel>

      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('my-queue', '../');
    });
  </script>
</body>
</html>
