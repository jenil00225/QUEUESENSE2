<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="queue-management.aspx.cs" Inherits="QueueSense.Business.QueueManagement" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Queue Desk — QueueSense Business</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex-1 flex min-h-screen w-full">
    <div id="bizSidebarContainer" class="shrink-0" data-user="<%= HttpUtility.HtmlAttributeEncode(Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "")) %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Live Queue Desk</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Manage online &amp; walk-in tokens, call next customer, or pause/resume queue</p>
        </div>
        <div class="flex items-center gap-2 shrink-0">
          <asp:Button ID="btnCallNext" runat="server" Text="Call Next Customer" OnClick="BtnCallNext_Click" CssClass="qs-btn qs-btn-primary py-1.5 px-3 text-xs" />
          <asp:Button ID="btnToggleQueue" runat="server" Text="Pause Queue" OnClick="BtnToggleQueue_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
          <a href="services-counters.aspx" class="qs-btn qs-btn-outline py-1.5 px-3 text-xs">Counters</a>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <!-- Manage Queue Token Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3 flex flex-wrap items-center justify-between gap-2">
            <div>
              <h2 class="text-sm sm:text-base font-bold text-slate-900">Issue Walk-In Token or Edit Existing Token</h2>
              <p class="text-xs text-slate-500 mt-0.5">Walk-in tokens are assigned a unique atomic token number and appear alongside online bookings.</p>
            </div>
            <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold text-teal-700"></asp:Label>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
            <div>
              <label class="qs-label">Token # (auto for walk-in)</label>
              <asp:TextBox ID="txttkn" runat="server" placeholder="Auto-generated" CssClass="qs-input qs-mono"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Customer Name</label>
              <asp:TextBox ID="txtcnm" runat="server" placeholder="Visitor name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Business Name</label>
              <asp:TextBox ID="txtbnm" runat="server" placeholder="Business name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Service</label>
              <asp:TextBox ID="txtsrv" runat="server" placeholder="e.g. Consultation" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Status</label>
              <asp:DropDownList ID="drpst" runat="server" CssClass="qs-select">
                <asp:ListItem Value="Waiting">Waiting</asp:ListItem>
                <asp:ListItem Value="Serving">Serving</asp:ListItem>
                <asp:ListItem Value="Completed">Completed</asp:ListItem>
                <asp:ListItem Value="Skipped">Skipped</asp:ListItem>
                <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div class="pt-1 flex flex-wrap items-center justify-between gap-3">
            <asp:Button ID="Button1" runat="server" Text="Issue Walk-In Token" OnClick="Button1_Click" CssClass="qs-btn qs-btn-secondary text-xs px-5 py-2.5" />
            <div class="flex items-center gap-2">
              <span class="text-xs font-semibold text-slate-500">Filter:</span>
              <asp:DropDownList ID="ddlStatusFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdlStatusFilter_SelectedIndexChanged" CssClass="qs-select text-xs py-1.5">
                <asp:ListItem Value="ALL">All Tokens</asp:ListItem>
                <asp:ListItem Value="Waiting">Waiting</asp:ListItem>
                <asp:ListItem Value="Serving">Serving</asp:ListItem>
                <asp:ListItem Value="Completed">Completed</asp:ListItem>
                <asp:ListItem Value="Skipped">Skipped</asp:ListItem>
                <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>
        </div>

        <!-- Queue Tokens Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between">
            <h3 class="text-sm font-bold text-slate-900">Active &amp; Recent Queue Tokens (Online &amp; Walk-In)</h3>
            <asp:Label ID="lblQueueState" runat="server" CssClass="qs-badge badge-crowd-low"></asp:Label>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table" EmptyDataText="No tokens in queue.">
              <Columns>
                <asp:BoundField DataField="TokenNumber" HeaderText="Token #" ItemStyle-CssClass="font-bold text-teal-700 qs-mono" />
                <asp:TemplateField HeaderText="Source">
                  <ItemTemplate>
                    <span class='<%# (Eval("TokenSource") != DBNull.Value && Eval("TokenSource").ToString() == "Walk-In") ? "qs-badge bg-amber-50 text-amber-700 border border-amber-200" : "qs-badge bg-blue-50 text-blue-700 border border-blue-200" %>'>
                      <%# HttpUtility.HtmlEncode(Eval("TokenSource") != DBNull.Value ? Eval("TokenSource").ToString() : "Online") %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" ItemStyle-CssClass="font-semibold text-slate-900" />
                <asp:BoundField DataField="ServiceName" HeaderText="Service" />
                <asp:BoundField DataField="JoinedTime" HeaderText="Joined" ItemStyle-CssClass="text-slate-500 tabular-nums" />
                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Serving" ? "qs-badge badge-crowd-low" : (Eval("Status").ToString() == "Completed" ? "qs-badge bg-blue-50 text-blue-700 border border-blue-200" : "qs-badge badge-crowd-moderate") %>'>
                      <%# HttpUtility.HtmlEncode(Eval("Status").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Queue Controls">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1" />
                  <ItemTemplate>
                    <asp:Button ID="btnServe" runat="server" CommandName="cmd_serve" CommandArgument='<%# Eval("Id") %>' Text="Serve" CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnDone" runat="server" CommandName="cmd_complete" CommandArgument='<%# Eval("Id") %>' Text="Complete" CssClass="qs-btn qs-btn-secondary py-1 px-2 text-xs" />
                    <asp:Button ID="btnSkip" runat="server" CommandName="cmd_skip" CommandArgument='<%# Eval("Id") %>' Text="Skip" CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnRecall" runat="server" CommandName="cmd_recall" CommandArgument='<%# Eval("Id") %>' Text="Recall" CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnCancel" runat="server" CommandName="cmd_cancel" CommandArgument='<%# Eval("Id") %>' Text="Cancel" CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2 text-xs" OnClientClick="return confirm('Delete this token?');" />
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
            </asp:GridView>
          </div>
        </div>

      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      document.getElementById('bizSidebarContainer').innerHTML = UI.renderBusinessSidebar('queue', '../');
    });
  </script>
</body>
</html>
