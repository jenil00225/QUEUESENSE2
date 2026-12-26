<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="businesses.aspx.cs" Inherits="QueueSense.Admin.Businesses" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Businesses — QueueSense Admin</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex-1 flex min-h-screen w-full">
    <div id="adminSidebarContainer"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Businesses &amp; Approvals</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Verify registered venues, update account status, and export directory PDF</p>
        </div>
        <asp:Button ID="btnDownloadReport" runat="server" Text="Export PDF" OnClick="btnDownloadReport_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0" />
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="block p-3 rounded-lg text-xs font-medium border"></asp:Label>

        <!-- Business Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Manage Business Record</h2>
            <p class="text-xs text-slate-500 mt-0.5">Add a venue or select Edit below to activate, pause, or update details.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Business Name</label>
              <asp:TextBox ID="txtnm" runat="server" placeholder="e.g. City Care Clinic" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Category</label>
              <asp:DropDownList ID="ddlcat" runat="server" CssClass="qs-select"></asp:DropDownList>
            </div>
            <div>
              <label class="qs-label">Owner / Contact Name</label>
              <asp:TextBox ID="txtfnm" runat="server" placeholder="Contact person" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Phone Number</label>
              <asp:TextBox ID="txtphn" runat="server" placeholder="Phone number" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Email Address</label>
              <asp:TextBox ID="txteml" runat="server" placeholder="Email address" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Address</label>
              <asp:TextBox ID="txtaddr" runat="server" placeholder="Street address and city" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div class="grid grid-cols-2 sm:grid-cols-4 gap-4">
            <div>
              <label class="qs-label">Hall Capacity</label>
              <asp:TextBox ID="txtcap" runat="server" placeholder="50" CssClass="qs-input tabular-nums"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Opening Time</label>
              <asp:TextBox ID="txtopen" runat="server" placeholder="08:00 AM" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Closing Time</label>
              <asp:TextBox ID="txtclose" runat="server" placeholder="08:00 PM" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Status</label>
              <asp:DropDownList ID="drpst" runat="server" CssClass="qs-select">
                <asp:ListItem Value="Active">Active</asp:ListItem>
                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                <asp:ListItem Value="Suspended">Suspended</asp:ListItem>
                <asp:ListItem Value="Rejected">Rejected</asp:ListItem>
                <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4 items-end">
            <div>
              <label class="qs-label">Venue Photo (.jpg / .png / .webp)</label>
              <asp:FileUpload ID="flpimg" runat="server" CssClass="qs-input py-1.5 text-xs" />
            </div>
            <div class="flex flex-wrap items-center gap-2">
              <asp:Button ID="Button1" runat="server" Text="Save Business" OnClick="Button1_Click" CssClass="qs-btn qs-btn-indigo text-xs px-5 py-2.5" />
              <asp:Button ID="btnCancelEdit" runat="server" Text="Reset" Visible="false" OnClick="btnCancelEdit_Click" CssClass="qs-btn qs-btn-outline text-xs px-4 py-2.5" />
            </div>
          </div>
        </div>

        <!-- Businesses Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <h3 class="text-sm font-bold text-slate-900">Registered Venues</h3>
            <div class="flex flex-wrap items-center gap-2">
              <asp:TextBox ID="txtSearch" runat="server" placeholder="Search venue or email..." CssClass="qs-input py-1.5 text-xs w-44 sm:w-52"></asp:TextBox>
              <asp:DropDownList ID="ddlFilterStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filters_Changed" CssClass="qs-select w-auto py-1.5 text-xs">
                <asp:ListItem Value="All" Text="All Statuses"></asp:ListItem>
                <asp:ListItem Value="Pending" Text="Pending Approval"></asp:ListItem>
                <asp:ListItem Value="Active" Text="Active"></asp:ListItem>
                <asp:ListItem Value="Suspended" Text="Suspended"></asp:ListItem>
                <asp:ListItem Value="Rejected" Text="Rejected"></asp:ListItem>
              </asp:DropDownList>
              <asp:DropDownList ID="ddlFilterCat" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filters_Changed" CssClass="qs-select w-auto py-1.5 text-xs"></asp:DropDownList>
              <asp:Button ID="btnSearch" runat="server" Text="Filter" OnClick="Filters_Changed" CssClass="qs-btn qs-btn-indigo py-1.5 px-3 text-xs" />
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

                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("BusinessName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Category">
                  <ItemStyle CssClass="text-teal-700 font-medium" />
                  <ItemTemplate>
                    <asp:Label ID="Label3" runat="server" Text='<%# Eval("Category") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Contact">
                  <ItemTemplate>
                    <div class="font-medium text-slate-900"><%# Eval("FullName") %></div>
                    <div class="text-[11px] text-slate-500"><%# Eval("Phone") %> &bull; <%# Eval("Email") %></div>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Address">
                  <ItemStyle CssClass="text-slate-600 max-w-xs" />
                  <ItemTemplate>
                    <asp:Label ID="Label5" runat="server" Text='<%# Eval("Address") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Capacity &amp; Hours">
                  <ItemStyle CssClass="text-xs tabular-nums" />
                  <ItemTemplate>
                    <div class="font-semibold text-slate-900">Cap: <%# Eval("Capacity") %></div>
                    <div class="text-[11px] text-slate-500"><%# Eval("OpenTime") %> &ndash; <%# Eval("CloseTime") %></div>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Image">
                  <ItemTemplate>
                    <asp:Image ID="Image1" runat="server" Height="38px" Width="38px" CssClass="rounded-lg object-cover border border-slate-200 bg-slate-100" ImageUrl='<%# Eval("Image") != DBNull.Value && Eval("Image").ToString() != "" ? "~/" + Eval("Image") : "" %>' Visible='<%# Eval("Image") != DBNull.Value && Eval("Image").ToString() != "" %>' />
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Active" ? "qs-badge badge-crowd-low" : (Eval("Status").ToString() == "Pending" ? "qs-badge badge-crowd-moderate" : "qs-badge badge-crowd-high") %>'>
                      <%# HttpUtility.HtmlEncode(Eval("Status").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1" />
                  <ItemTemplate>
                    <asp:Button ID="btnApprove" runat="server" CommandName="cmd_approve" CommandArgument='<%# Eval("Id") %>' Text="Approve" Visible='<%# Eval("Status").ToString() == "Pending" %>' CssClass="qs-btn qs-btn-secondary py-1 px-2 text-xs" />
                    <asp:Button ID="btnReject" runat="server" CommandName="cmd_reject" CommandArgument='<%# Eval("Id") %>' Text="Reject" Visible='<%# Eval("Status").ToString() == "Pending" %>' CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2 text-xs" />
                    <asp:Button ID="btnSuspend" runat="server" CommandName="cmd_suspend" CommandArgument='<%# Eval("Id") %>' Text="Suspend" Visible='<%# Eval("Status").ToString() == "Active" %>' CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnReactivate" runat="server" CommandName="cmd_reactivate" CommandArgument='<%# Eval("Id") %>' Text="Reactivate" Visible='<%# Eval("Status").ToString() == "Suspended" || Eval("Status").ToString() == "Rejected" || Eval("Status").ToString() == "Inactive" %>' CssClass="qs-btn qs-btn-primary py-1 px-2 text-xs" />
                    <asp:Button ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="qs-btn qs-btn-outline py-1 px-2 text-xs" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2 text-xs" OnClientClick="return confirm('Are you sure you want to delete this business?');" />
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
      document.getElementById('adminSidebarContainer').innerHTML = UI.renderAdminSidebar('businesses', '../');
    });
  </script>
</body>
</html>
