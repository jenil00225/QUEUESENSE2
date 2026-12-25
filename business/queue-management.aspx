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
    <div id="bizSidebarContainer" class="shrink-0" data-user="<%= Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "") %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Queue Desk</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Add walk-in tokens or advance booked visitors through Serving and Completed</p>
        </div>
        <a href="services-counters.aspx" class="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0">Counters</a>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <!-- Manage Queue Token Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Manage Walk-In or Booked Token</h2>
            <p class="text-xs text-slate-500 mt-0.5">Issue a walk-in token or click Edit on any row below to update its status.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
            <div>
              <label class="qs-label">Token #</label>
              <asp:TextBox ID="txttkn" runat="server" placeholder="e.g. T-105" CssClass="qs-input qs-mono"></asp:TextBox>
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
              </asp:DropDownList>
            </div>
          </div>

          <div class="pt-1">
            <asp:Button ID="Button1" runat="server" Text="Save Token" OnClick="Button1_Click" CssClass="qs-btn qs-btn-secondary text-xs px-5 py-2.5" />
          </div>
        </div>

        <!-- Queue Tokens Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Active &amp; Recent Queue Tokens</h3>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="ID">
                  <ItemStyle CssClass="qs-mono text-slate-500" />
                  <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Token #">
                  <ItemStyle CssClass="font-bold text-teal-700 qs-mono" />
                  <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("TokenNumber") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="Label3" runat="server" Text='<%# Eval("CustomerName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Business">
                  <ItemTemplate>
                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("BusinessName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Service">
                  <ItemTemplate>
                    <asp:Label ID="Label5" runat="server" Text='<%# Eval("ServiceName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Time">
                  <ItemStyle CssClass="text-slate-500 tabular-nums" />
                  <ItemTemplate>
                    <asp:Label ID="Label6" runat="server" Text='<%# Eval("JoinedTime") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Serving" ? "qs-badge badge-crowd-low" : (Eval("Status").ToString() == "Completed" ? "qs-badge bg-blue-50 text-blue-700 border border-blue-200" : "qs-badge badge-crowd-moderate") %>'>
                      <%# Eval("Status") %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1.5" />
                  <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs" OnClientClick="return confirm('Delete this token?');" />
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
