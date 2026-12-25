<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="history.aspx.cs" Inherits="QueueSense.User.History" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Visit History — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" data-user="<%= Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "") %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Visit History</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Past and current queue tokens under your account</p>
        </div>
        <a href="my-queue.aspx" class="qs-btn qs-btn-primary text-xs px-3.5 py-2 shrink-0">Book Token</a>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-6xl w-full mx-auto space-y-6">
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="font-bold text-sm text-slate-900">Queue &amp; Visit Log</h3>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:BoundField DataField="TokenNumber" HeaderText="Token #" ItemStyle-CssClass="font-bold text-blue-600 qs-mono" />
                <asp:BoundField DataField="BusinessName" HeaderText="Business" ItemStyle-CssClass="font-semibold text-slate-900" />
                <asp:BoundField DataField="ServiceName" HeaderText="Service" ItemStyle-CssClass="text-slate-600" />
                <asp:BoundField DataField="JoinedTime" HeaderText="Time" ItemStyle-CssClass="text-slate-500 tabular-nums" />
                <asp:BoundField DataField="Status" HeaderText="Status" ItemStyle-CssClass="font-semibold text-slate-800" />
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">
                  No visit history recorded yet.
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
        document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('history', '../');
      }
    });
  </script>
</body>
</html>
