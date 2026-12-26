<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="users.aspx.cs" Inherits="QueueSense.Admin.Users" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Users Directory — QueueSense Admin</title>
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
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Users Directory</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Manage genuine users, activate/deactivate access, and import dev demo samples</p>
        </div>
        <div class="flex items-center gap-2 shrink-0">
          <asp:Button ID="btnDownloadReport" runat="server" Text="Export PDF" OnClick="btnDownloadReport_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="block p-3 rounded-lg text-xs font-medium border"></asp:Label>

        <!-- User Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Manage User Account</h2>
            <p class="text-xs text-slate-500 mt-0.5">Create a user or click Edit on a row below. Passwords are stored securely with PBKDF2.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
            <div>
              <label class="qs-label">Full Name</label>
              <asp:TextBox ID="txtnm" runat="server" placeholder="Full name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Email Address</label>
              <asp:TextBox ID="txteml" runat="server" placeholder="Email address" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Phone Number</label>
              <asp:TextBox ID="txtmbl" runat="server" placeholder="Phone number" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Password (min 6 chars)</label>
              <asp:TextBox ID="txtpass" runat="server" TextMode="Password" placeholder="Leave blank on edit to keep" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Photo (.png / .jpg)</label>
              <asp:FileUpload ID="flpimg" runat="server" CssClass="qs-input py-1.5 text-xs" />
            </div>
          </div>

          <div class="pt-1 flex flex-wrap items-center justify-between gap-3">
            <div class="flex items-center gap-2">
              <asp:Button ID="Button1" runat="server" Text="Save" OnClick="Button1_Click" CssClass="qs-btn qs-btn-indigo text-xs px-5 py-2.5" />
              <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" Visible="false" OnClick="btnCancelEdit_Click" CssClass="qs-btn qs-btn-outline text-xs px-4 py-2.5" />
            </div>

            <!-- Dev-Only DummyJSON Import -->
            <div class="flex flex-wrap items-center gap-2 border-t sm:border-t-0 pt-3 sm:pt-0 border-slate-100">
              <span class="text-[11px] font-medium text-slate-500">Dev Seed (DummyJSON `limit=50`, `IsDemo=1`):</span>
              <asp:Button ID="btnImportDummy" runat="server" Text="Import 50 Sample Users" OnClick="btnImportDummy_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
            </div>
          </div>
        </div>

        <!-- Users Table with Search & Filter -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <h3 class="text-sm font-bold text-slate-900">User Directory</h3>
            <div class="flex flex-wrap items-center gap-2">
              <asp:TextBox ID="txtSearch" runat="server" placeholder="Search name, email, phone..." CssClass="qs-input py-1.5 text-xs w-48 sm:w-56"></asp:TextBox>
              <asp:DropDownList ID="ddlFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged" CssClass="qs-select w-auto py-1.5 text-xs">
                <asp:ListItem Value="GenuineAll" Text="Genuine Users"></asp:ListItem>
                <asp:ListItem Value="GenuineActive" Text="Active Genuine"></asp:ListItem>
                <asp:ListItem Value="GenuineInactive" Text="Inactive Genuine"></asp:ListItem>
                <asp:ListItem Value="DemoOnly" Text="Demo Records (IsDemo=1)"></asp:ListItem>
                <asp:ListItem Value="All" Text="All Records"></asp:ListItem>
              </asp:DropDownList>
              <asp:Button ID="btnSearch" runat="server" Text="Filter" OnClick="btnSearch_Click" CssClass="qs-btn qs-btn-indigo py-1.5 px-3 text-xs" />
            </div>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="ID">
                  <ItemStyle CssClass="qs-mono text-slate-500" />
                  <ItemTemplate>
                    <%# Eval("Id") %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Name">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("Name").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Email">
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("Email").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Phone">
                  <ItemStyle CssClass="tabular-nums" />
                  <ItemTemplate>
                    <%# HttpUtility.HtmlEncode(Eval("Phone").ToString()) %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Account Status">
                  <ItemTemplate>
                    <span class='<%# Eval("AccountStatus").ToString() == "Active" ? "qs-badge badge-crowd-low" : (Eval("AccountStatus").ToString() == "Demo" ? "qs-badge bg-indigo-50 text-indigo-700 border border-indigo-200" : "qs-badge badge-crowd-high") %>'>
                      <%# HttpUtility.HtmlEncode(Eval("AccountStatus").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Image">
                  <ItemTemplate>
                    <asp:Image ID="Image1" runat="server" Height="38px" Width="38px" CssClass="rounded-lg object-cover border border-slate-200 bg-slate-100" ImageUrl='<%# Eval("Image") != DBNull.Value && Eval("Image").ToString() != "" ? "~/" + Eval("Image") : "" %>' Visible='<%# Eval("Image") != DBNull.Value && Eval("Image").ToString() != "" %>' />
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1" />
                  <ItemTemplate>
                    <asp:LinkButton ID="lnkToggle" runat="server" CommandName="cmd_toggle" CommandArgument='<%# Eval("Id") %>' Visible='<%# !Convert.ToBoolean(Eval("IsDemo")) %>' CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs">
                      <%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>
                    </asp:LinkButton>
                    <asp:LinkButton ID="LinkButton1" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Visible='<%# !Convert.ToBoolean(Eval("IsDemo")) %>' CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs">Edit</asp:LinkButton>
                    <asp:LinkButton ID="LinkButton2" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('Delete this user record?');" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2 text-xs">Delete</asp:LinkButton>
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">
                  No matching user records found.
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
      document.getElementById('adminSidebarContainer').innerHTML = UI.renderAdminSidebar('users', '../');
    });
  </script>
</body>
</html>
