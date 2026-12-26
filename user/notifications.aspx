<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="notifications.aspx.cs" Inherits="QueueSense.User.Notifications" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Notifications — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" data-user="<%= HttpUtility.HtmlAttributeEncode(Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "")) %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Notifications</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Token confirmations, queue position updates, turn alerts, and responses</p>
        </div>
        <div class="flex items-center gap-3 shrink-0">
          <asp:Label ID="lblUnread" runat="server" CssClass="px-2.5 py-1 rounded-md text-xs font-semibold bg-blue-50 text-blue-700 border border-blue-200 tabular-nums" Text="0 Unread"></asp:Label>
          <asp:LinkButton ID="btnMarkAll" runat="server" OnClick="btnMarkAll_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs">Mark all read</asp:LinkButton>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-3xl w-full mx-auto space-y-3">
        <asp:Label ID="lblMsg" runat="server" CssClass="block text-xs font-semibold text-rose-700"></asp:Label>

        <asp:Repeater ID="rptNotifications" runat="server" OnItemCommand="rptNotifications_ItemCommand">
          <ItemTemplate>
            <div class='<%# Convert.ToBoolean(Eval("IsRead")) ? "qs-panel p-4 flex items-start gap-3.5" : "p-4 rounded-xl bg-blue-50/40 border border-blue-200 flex items-start gap-3.5" %>'>
              <div class='<%# Eval("Type").ToString() == "success" ? "w-8 h-8 rounded-lg bg-emerald-50 text-emerald-700 border border-emerald-200 flex items-center justify-center font-bold text-sm shrink-0" : (Eval("Type").ToString() == "warning" ? "w-8 h-8 rounded-lg bg-amber-50 text-amber-700 border border-amber-200 flex items-center justify-center font-bold text-sm shrink-0" : "w-8 h-8 rounded-lg bg-blue-50 text-blue-700 border border-blue-200 flex items-center justify-center font-bold text-sm shrink-0") %>'>
                <%# Eval("Type").ToString() == "success" ? "&#10003;" : (Eval("Type").ToString() == "warning" ? "!" : "i") %>
              </div>
              <div class="flex-1 min-w-0">
                <div class="flex items-center justify-between gap-2">
                  <h4 class="font-semibold text-sm text-slate-900"><%# HttpUtility.HtmlEncode(Eval("Title").ToString()) %></h4>
                  <span class="text-[11px] text-slate-400 font-medium tabular-nums shrink-0"><%# Eval("CreatedAt", "{0:dd MMM, hh:mm tt}") %></span>
                </div>
                <p class="text-xs text-slate-600 mt-1 leading-relaxed"><%# HttpUtility.HtmlEncode(Eval("Message").ToString()) %></p>
                <div class="mt-2.5 flex items-center gap-3">
                  <asp:LinkButton ID="btnRead" runat="server" CommandName="cmd_read" CommandArgument='<%# Eval("Id") %>' Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>' CssClass="text-xs font-semibold text-blue-600 hover:underline">Mark as read</asp:LinkButton>
                  <asp:LinkButton ID="btnDel" runat="server" CommandName="cmd_del" CommandArgument='<%# Eval("Id") %>' CssClass="text-xs font-medium text-rose-600 hover:underline" OnClientClick="return confirm('Delete this notification?');">Delete</asp:LinkButton>
                </div>
              </div>
            </div>
          </ItemTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="qs-panel p-10 text-center space-y-1.5">
          <h4 class="font-bold text-sm text-slate-900">No notifications yet</h4>
          <p class="text-xs text-slate-500">Queue updates and account alerts will appear here automatically.</p>
        </asp:Panel>
      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('notifications', '../');
    });
  </script>
</body>
</html>
