<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="categories.aspx.cs" Inherits="QueueSense.Admin.Categories" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Categories — QueueSense Admin</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="adminSidebarContainer"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Service Categories</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Configure business sectors, icons, and capacity defaults</p>
        </div>
        <asp:Button ID="btnDownloadReport" runat="server" Text="Export PDF" OnClick="btnDownloadReport_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0" />
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">
        <asp:Label ID="lblReportMsg" runat="server" Visible="false" CssClass="block px-4 py-2.5 rounded-lg bg-amber-50 border border-amber-200 text-amber-800 text-xs font-medium"></asp:Label>
        <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="block p-3 rounded-lg text-xs font-medium border"></asp:Label>

        <!-- Category Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Manage Category</h2>
            <p class="text-xs text-slate-500 mt-0.5">Add a new category or select Edit on any row below to update.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <div>
              <label class="qs-label">Category Name</label>
              <asp:TextBox ID="txtnm" runat="server" MaxLength="100" placeholder="e.g. Dental Clinics" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Icon / Emoji</label>
              <asp:TextBox ID="txticon" runat="server" MaxLength="20" placeholder="e.g. &#127973;" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Default Capacity</label>
              <asp:TextBox ID="txtcap" runat="server" MaxLength="10" placeholder="e.g. 25" CssClass="qs-input tabular-nums"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Status</label>
              <asp:DropDownList ID="drpst" runat="server" CssClass="qs-select">
                <asp:ListItem Value="Active">Active</asp:ListItem>
                <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div class="pt-1 flex flex-wrap items-center gap-2">
            <asp:Button ID="Button1" runat="server" Text="Save" OnClick="Button1_Click" CssClass="qs-btn qs-btn-indigo text-xs px-5 py-2.5" />
            <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" Visible="false" OnClick="btnCancelEdit_Click" CssClass="qs-btn qs-btn-outline text-xs px-4 py-2.5" />
          </div>
        </div>

        <!-- Categories Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Configured Categories</h3>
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

                <asp:TemplateField HeaderText="Category Name">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("CategoryName")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Icon">
                  <ItemStyle CssClass="text-xl" />
                  <ItemTemplate>
                    <asp:Label ID="Label3" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("Icon")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Default Capacity">
                  <ItemStyle CssClass="tabular-nums text-slate-700" />
                  <ItemTemplate>
                    <asp:Label ID="Label4" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("Capacity")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Active" ? "qs-badge badge-crowd-low" : "qs-badge badge-crowd-high" %>'>
                      <%# QueueSense.app_security.SafeText(Eval("Status")) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Edit">
                  <HeaderStyle CssClass="text-center" />
                  <ItemStyle CssClass="text-center" />
                  <ItemTemplate>
                    <asp:LinkButton ID="LinkButton1" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs">Edit</asp:LinkButton>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delete">
                  <HeaderStyle CssClass="text-center" />
                  <ItemStyle CssClass="text-center" />
                  <ItemTemplate>
                    <asp:LinkButton ID="LinkButton2" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('Are you sure you want to delete this category?');" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs">Delete</asp:LinkButton>
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">
                  No service categories found yet. Add one using the form above.
                </div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

        <!-- Category-Wise Business & Queue Performance Comparison -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Category-Wise Business &amp; Performance Comparison</h3>
            <p class="text-xs text-slate-500 mt-0.5">Live aggregated businesses, queue bookings, and average review rating per sector</p>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewCategoryPerf" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="Category">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <span><%# QueueSense.app_security.SafeText(Eval("Icon")) %> <%# QueueSense.app_security.SafeText(Eval("CategoryName")) %></span>
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Businesses">
                  <ItemStyle CssClass="tabular-nums font-medium text-slate-800" />
                  <ItemTemplate>
                    <%# Eval("BusinessCount") %>
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Bookings">
                  <ItemStyle CssClass="tabular-nums font-semibold text-indigo-700" />
                  <ItemTemplate>
                    <%# Eval("TotalBookings") %>
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Avg Rating">
                  <ItemStyle CssClass="tabular-nums text-amber-700 font-semibold" />
                  <ItemTemplate>
                    <%# Convert.ToDouble(Eval("AvgRating")).ToString("0.0") %> ★
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Default Capacity">
                  <ItemStyle CssClass="tabular-nums text-slate-600" />
                  <ItemTemplate>
                    <%# QueueSense.app_security.SafeText(Eval("Capacity")) %>
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Active" ? "qs-badge badge-crowd-low" : "qs-badge badge-crowd-high" %>'>
                      <%# QueueSense.app_security.SafeText(Eval("Status")) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-8 text-center text-slate-500 text-xs">
                  No category performance data available yet.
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
      if (typeof UI !== 'undefined' && UI.renderAdminSidebar) {
        document.getElementById('adminSidebarContainer').innerHTML = UI.renderAdminSidebar('categories', '../');
      }
    });
  </script>
</body>
</html>
