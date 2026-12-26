<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="queue-monitoring.aspx.cs" Inherits="QueueSense.Admin.QueueMonitoring" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Queue Monitor — QueueSense Admin</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="adminSidebarContainer" class="shrink-0"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Queue Monitor</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Monitor and manage live queue tokens and venue occupancy across the platform</p>
        </div>
        <asp:Button ID="btnDownloadReport" runat="server" Text="Export PDF" OnClick="btnDownloadReport_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0" />
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">
        <asp:Label ID="lblReportMsg" runat="server" Visible="false" CssClass="block px-4 py-2.5 rounded-lg bg-amber-50 border border-amber-200 text-amber-800 text-xs font-medium"></asp:Label>
        <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="block p-3 rounded-lg text-xs font-medium border"></asp:Label>

        <!-- Token Control Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Manage Queue Token</h2>
            <p class="text-xs text-slate-500 mt-0.5">Add a token or click Edit on any entry below to change status.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
            <div>
              <label class="qs-label">Token #</label>
              <asp:TextBox ID="txttkn" runat="server" MaxLength="30" placeholder="e.g. T-105" CssClass="qs-input qs-mono"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Customer Name</label>
              <asp:TextBox ID="txtcnm" runat="server" MaxLength="100" placeholder="Customer name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Business Name</label>
              <asp:TextBox ID="txtbnm" runat="server" MaxLength="150" placeholder="Business name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Service</label>
              <asp:TextBox ID="txtsrv" runat="server" MaxLength="120" placeholder="Service name" CssClass="qs-input"></asp:TextBox>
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

          <div class="pt-1 flex flex-wrap items-center gap-2">
            <asp:Button ID="Button1" runat="server" Text="Save Token" OnClick="Button1_Click" CssClass="qs-btn qs-btn-indigo text-xs px-5 py-2.5" />
            <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" Visible="false" OnClick="btnCancelEdit_Click" CssClass="qs-btn qs-btn-outline text-xs px-4 py-2.5" />
          </div>
        </div>

        <!-- Queue Tokens Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex flex-col md:flex-row md:items-center justify-between gap-3">
            <h3 class="text-sm font-bold text-slate-900">All Online &amp; Walk-in Queue Tokens</h3>
            <div class="flex flex-wrap items-center gap-2">
              <asp:TextBox ID="txtSearch" runat="server" placeholder="Search token, customer, business..." CssClass="qs-input py-1.5 text-xs w-44 sm:w-52"></asp:TextBox>
              <asp:DropDownList ID="ddlFilterType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged" CssClass="qs-select w-auto py-1.5 text-xs">
                <asp:ListItem Value="All" Text="All Channels"></asp:ListItem>
                <asp:ListItem Value="Online" Text="Online"></asp:ListItem>
                <asp:ListItem Value="Walk-in" Text="Walk-in"></asp:ListItem>
              </asp:DropDownList>
              <asp:DropDownList ID="ddlFilterStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged" CssClass="qs-select w-auto py-1.5 text-xs">
                <asp:ListItem Value="All" Text="All Statuses"></asp:ListItem>
                <asp:ListItem Value="Waiting" Text="Waiting"></asp:ListItem>
                <asp:ListItem Value="Serving" Text="Serving"></asp:ListItem>
                <asp:ListItem Value="Completed" Text="Completed"></asp:ListItem>
                <asp:ListItem Value="Skipped" Text="Skipped"></asp:ListItem>
                <asp:ListItem Value="Cancelled" Text="Cancelled"></asp:ListItem>
              </asp:DropDownList>
              <asp:Button ID="btnFilter" runat="server" Text="Filter" OnClick="btnFilter_Click" CssClass="qs-btn qs-btn-indigo py-1.5 px-3 text-xs" />
            </div>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="#">
                  <ItemStyle CssClass="qs-mono text-slate-500" />
                  <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Token #">
                  <ItemStyle CssClass="font-bold text-indigo-600 qs-mono" />
                  <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("TokenNumber")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Channel">
                  <ItemTemplate>
                    <span class='<%# Eval("QueueTypeDisplay").ToString() == "Walk-in" ? "qs-badge bg-amber-50 text-amber-800 border border-amber-200" : "qs-badge bg-indigo-50 text-indigo-700 border border-indigo-200" %>'>
                      <%# QueueSense.app_security.SafeText(Eval("QueueTypeDisplay")) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="Label3" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("CustomerName")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Business">
                  <ItemTemplate>
                    <asp:Label ID="Label4" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("BusinessName")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Service">
                  <ItemTemplate>
                    <asp:Label ID="Label5" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("ServiceName")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Time">
                  <ItemStyle CssClass="text-slate-500 tabular-nums" />
                  <ItemTemplate>
                    <asp:Label ID="Label6" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("JoinedTime")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Serving" ? "qs-badge badge-crowd-low" : (Eval("Status").ToString() == "Completed" ? "qs-badge bg-blue-50 text-blue-700 border border-blue-200" : (Eval("Status").ToString() == "Cancelled" || Eval("Status").ToString() == "Skipped" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate")) %>'>
                      <%# QueueSense.app_security.SafeText(Eval("Status")) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1.5" />
                  <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs" OnClientClick="return confirm('Delete this token record?');" />
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">
                  No queue tokens match the selected filter.
                </div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

        <!-- Facility Crowd Overview -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Venue Occupancy Snapshot</h3>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewCrowd" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="#">
                  <ItemStyle CssClass="qs-mono text-slate-500" />
                  <ItemTemplate>
                    <asp:Label ID="lblCId" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="lblCBiz" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("BusinessName")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Occupancy / Capacity">
                  <ItemStyle CssClass="font-medium text-slate-800 tabular-nums" />
                  <ItemTemplate>
                    <span><%# QueueSense.app_security.SafeText(Eval("CurrentOccupancy")) %> / <%# QueueSense.app_security.SafeText(Eval("MaxCapacity")) %></span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Crowd Level">
                  <ItemTemplate>
                    <span class='<%# Eval("CrowdLevel").ToString() == "Low" ? "qs-badge badge-crowd-low" : (Eval("CrowdLevel").ToString() == "High" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate") %>'>
                      <%# QueueSense.app_security.SafeText(Eval("CrowdLevel")) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Updated">
                  <ItemStyle CssClass="text-slate-500 tabular-nums" />
                  <ItemTemplate>
                    <asp:Label ID="lblCTm" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("UpdatedTime")) %>'></asp:Label>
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
      document.getElementById('adminSidebarContainer').innerHTML = UI.renderAdminSidebar('monitoring', '../');
    });
  </script>
</body>
</html>
