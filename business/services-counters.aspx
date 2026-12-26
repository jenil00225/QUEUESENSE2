<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="services-counters.aspx.cs" Inherits="QueueSense.Business.ServicesCounters" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Services &amp; Counters — QueueSense Business</title>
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
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Services &amp; Counters</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Assign service categories, durations, staff, and counter availability</p>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <!-- Manage Service Counter -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Configure Service Counter</h2>
            <p class="text-xs text-slate-500 mt-0.5">Active counters for <strong class="text-slate-800"><%= HttpUtility.HtmlEncode(Session["name"] != null ? Session["name"].ToString() : "Business") %></strong> appear in visitor booking and wait-time estimates.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Counter Name</label>
              <asp:TextBox ID="txtcnm" runat="server" placeholder="e.g. Counter 1" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Service Name</label>
              <asp:TextBox ID="txtsrv" runat="server" placeholder="e.g. General Consultation" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Service Category</label>
              <asp:DropDownList ID="ddlCategory" runat="server" CssClass="qs-select"></asp:DropDownList>
            </div>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Staff / Specialist</label>
              <asp:TextBox ID="txtstf" runat="server" placeholder="e.g. Dr. Patel" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Duration (minutes)</label>
              <asp:TextBox ID="txttm" runat="server" placeholder="e.g. 15" CssClass="qs-input tabular-nums"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Availability</label>
              <asp:DropDownList ID="drpst" runat="server" CssClass="qs-select">
                <asp:ListItem Value="Active">Active</asp:ListItem>
                <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div class="pt-1 flex flex-wrap items-center justify-between gap-3">
            <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold"></asp:Label>
            <asp:Button ID="Button1" runat="server" Text="Save Counter" OnClick="Button1_Click" CssClass="qs-btn qs-btn-secondary text-xs px-5 py-2.5" />
          </div>
        </div>

        <!-- Counters Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <h3 class="text-sm font-bold text-slate-900">Configured Service Counters</h3>
            <div class="flex items-center gap-2">
              <label class="text-xs text-slate-500 font-medium">Category:</label>
              <asp:DropDownList ID="ddlFilterCat" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterCat_SelectedIndexChanged" CssClass="qs-select w-auto py-1.5 text-xs"></asp:DropDownList>
            </div>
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

                <asp:TemplateField HeaderText="Category">
                  <ItemStyle CssClass="text-slate-600 text-xs" />
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("CategoryName") != DBNull.Value && Eval("CategoryName").ToString() != "" ? Eval("CategoryName").ToString() : "General") %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Counter">
                  <ItemStyle CssClass="text-teal-700 font-semibold" />
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("CounterName").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Service">
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("ServiceName").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Staff">
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("StaffName").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Duration">
                  <ItemStyle CssClass="tabular-nums text-slate-600" />
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("AvgTime").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Active" ? "qs-badge badge-crowd-low" : "qs-badge badge-crowd-moderate" %>'>
                      <%# HttpUtility.HtmlEncode(Eval("Status").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1" />
                  <ItemTemplate>
                    <asp:Button ID="btnToggle" runat="server" CommandName="cmd_toggle" CommandArgument='<%# Eval("Id") %>' Text='<%# Eval("Status").ToString() == "Active" ? "Deactivate" : "Activate" %>' CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2 text-xs" OnClientClick="return confirm('Delete this counter?');" />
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
      document.getElementById('bizSidebarContainer').innerHTML = UI.renderBusinessSidebar('services', '../');
    });
  </script>
</body>
</html>
