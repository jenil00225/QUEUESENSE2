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
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Queue Desk</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Issue walk-in tokens, call next customer, pause/resume, and manage token states</p>
        </div>
        <div class="flex items-center gap-2 shrink-0">
          <asp:Button ID="btnTogglePause" runat="server" Text="Pause Queue" OnClick="btnTogglePause_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
          <asp:Button ID="btnCallNext" runat="server" Text="Call Next Customer" OnClick="btnCallNext_Click" CssClass="qs-btn qs-btn-secondary py-1.5 px-3.5 text-xs" />
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="block p-3 rounded-lg text-xs font-medium border"></asp:Label>

        <!-- Walk-in Token / Edit Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3 flex flex-wrap items-center justify-between gap-2">
            <div>
              <h2 class="text-sm sm:text-base font-bold text-slate-900">Issue Walk-In Token or Update Status</h2>
              <p class="text-xs text-slate-500 mt-0.5">Walk-in tokens auto-generate sequential numbers safely inside a database transaction.</p>
            </div>
            <asp:Label ID="lblQueueState" runat="server" Text="Queue Accepting" CssClass="qs-badge badge-crowd-low"></asp:Label>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
            <div>
              <label class="qs-label">Token #</label>
              <asp:TextBox ID="txttkn" runat="server" ReadOnly="true" placeholder="Auto-generated" CssClass="qs-input qs-mono bg-slate-50"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Customer Name</label>
              <asp:TextBox ID="txtcnm" runat="server" placeholder="Visitor name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Business Name</label>
              <asp:TextBox ID="txtbnm" runat="server" ReadOnly="true" CssClass="qs-input bg-slate-50"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Service</label>
              <asp:DropDownList ID="ddlService" runat="server" CssClass="qs-select"></asp:DropDownList>
            </div>
            <div>
              <label class="qs-label">Status (Edit Mode)</label>
              <asp:DropDownList ID="drpst" runat="server" CssClass="qs-select">
                <asp:ListItem Value="Waiting">Waiting</asp:ListItem>
                <asp:ListItem Value="Serving">Serving</asp:ListItem>
                <asp:ListItem Value="Completed">Completed</asp:ListItem>
                <asp:ListItem Value="Skipped">Skipped</asp:ListItem>
                <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div class="pt-1 flex flex-wrap items-center gap-2">
            <asp:Button ID="Button1" runat="server" Text="Issue Walk-In Token" OnClick="Button1_Click" CssClass="qs-btn qs-btn-secondary text-xs px-5 py-2.5" />
            <asp:Button ID="btnCancelEdit" runat="server" Text="Reset Form" Visible="false" OnClick="btnCancelEdit_Click" CssClass="qs-btn qs-btn-outline text-xs px-4 py-2.5" />
          </div>
        </div>

        <!-- Queue Tokens Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <h3 class="text-sm font-bold text-slate-900">Queue Tokens (Online &amp; Walk-In)</h3>
            <div class="flex flex-wrap items-center gap-2">
              <asp:DropDownList ID="ddlFilterType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filters_Changed" CssClass="qs-select w-auto py-1.5 text-xs">
                <asp:ListItem Value="All" Text="All Channels"></asp:ListItem>
                <asp:ListItem Value="Online" Text="Online"></asp:ListItem>
                <asp:ListItem Value="Walk-in" Text="Walk-in"></asp:ListItem>
              </asp:DropDownList>
              <asp:DropDownList ID="ddlFilterStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filters_Changed" CssClass="qs-select w-auto py-1.5 text-xs">
                <asp:ListItem Value="All" Text="All Statuses"></asp:ListItem>
                <asp:ListItem Value="Waiting" Text="Waiting"></asp:ListItem>
                <asp:ListItem Value="Serving" Text="Serving"></asp:ListItem>
                <asp:ListItem Value="Completed" Text="Completed"></asp:ListItem>
                <asp:ListItem Value="Skipped" Text="Skipped"></asp:ListItem>
                <asp:ListItem Value="Cancelled" Text="Cancelled"></asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="Token #">
                  <ItemStyle CssClass="font-bold text-teal-700 qs-mono" />
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("TokenNumber").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Channel">
                  <ItemTemplate>
                    <span class='<%# (Eval("QueueType") != DBNull.Value && Eval("QueueType").ToString() == "Walk-in") ? "qs-badge bg-slate-100 text-slate-700 border border-slate-200" : "qs-badge bg-blue-50 text-blue-700 border border-blue-200" %>'>
                      <%# HttpUtility.HtmlEncode(Eval("QueueType") != DBNull.Value ? Eval("QueueType").ToString() : "Online") %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("CustomerName").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Service">
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("ServiceName").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Joined">
                  <ItemStyle CssClass="text-slate-500 tabular-nums" />
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("JoinedTime").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Serving" ? "qs-badge badge-crowd-low" : (Eval("Status").ToString() == "Completed" ? "qs-badge bg-blue-50 text-blue-700 border border-blue-200" : (Eval("Status").ToString() == "Cancelled" || Eval("Status").ToString() == "Skipped" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate")) %>'>
                      <%# HttpUtility.HtmlEncode(Eval("Status").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Desk Controls">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1" />
                  <ItemTemplate>
                    <asp:Button ID="btnServe" runat="server" CommandName="cmd_serve" CommandArgument='<%# Eval("Id") %>' Text="Serve" Visible='<%# Eval("Status").ToString() == "Waiting" %>' CssClass="qs-btn qs-btn-secondary py-1 px-2 text-xs" />
                    <asp:Button ID="btnRecall" runat="server" CommandName="cmd_recall" CommandArgument='<%# Eval("Id") %>' Text="Recall" Visible='<%# Eval("Status").ToString() == "Skipped" %>' CssClass="qs-btn qs-btn-primary py-1 px-2 text-xs" />
                    <asp:Button ID="btnComplete" runat="server" CommandName="cmd_complete" CommandArgument='<%# Eval("Id") %>' Text="Complete" Visible='<%# Eval("Status").ToString() == "Serving" %>' CssClass="qs-btn bg-emerald-600 hover:bg-emerald-700 text-white py-1 px-2 text-xs" />
                    <asp:Button ID="btnSkip" runat="server" CommandName="cmd_skip" CommandArgument='<%# Eval("Id") %>' Text="Skip" Visible='<%# Eval("Status").ToString() == "Waiting" || Eval("Status").ToString() == "Serving" %>' CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnCancelTok" runat="server" CommandName="cmd_cancel" CommandArgument='<%# Eval("Id") %>' Text="Cancel" Visible='<%# Eval("Status").ToString() == "Waiting" %>' CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2 text-xs" />
                    <asp:Button ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2 text-xs" OnClientClick="return confirm('Delete this token record?');" />
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">No queue tokens match the selected filter.</div>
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
      document.getElementById('bizSidebarContainer').innerHTML = UI.renderBusinessSidebar('queue', '../');
    });
  </script>
</body>
</html>
