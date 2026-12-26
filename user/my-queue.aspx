<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="my-queue.aspx.cs" Inherits="QueueSense.User.MyQueue" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Track Queue — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" class="shrink-0" data-user="<%= Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "") %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Track Queue</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Monitor your live token position, status, and venue occupancy</p>
        </div>
        <a href="../compare.aspx" class="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0">Compare Venues</a>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-6xl w-full mx-auto space-y-6">

        <!-- Shown only when joining a venue (?biz=...) or editing a waiting token -->
        <asp:Panel ID="pnlBookToken" runat="server" Visible="false" CssClass="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Join Queue &amp; Generate Token</h2>
            <p class="text-xs text-slate-500 mt-0.5">Confirm your venue and service counter to generate your queue token.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Venue / Business</label>
              <asp:DropDownList ID="drpbiz" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpbiz_SelectedIndexChanged" CssClass="qs-select"></asp:DropDownList>
            </div>
            <div>
              <label class="qs-label">Visitor Name</label>
              <asp:TextBox ID="txtcnm" runat="server" ReadOnly="true" CssClass="qs-input bg-slate-50"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Service / Counter</label>
              <asp:DropDownList ID="drpsrv" runat="server" CssClass="qs-select"></asp:DropDownList>
            </div>
          </div>

          <div class="flex flex-wrap items-center gap-4 pt-1">
            <asp:Button ID="Button1" runat="server" Text="Book Queue Token" OnClick="Button1_Click" CssClass="qs-btn qs-btn-primary text-xs px-5 py-2.5" />
          </div>
        </asp:Panel>
        <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold text-emerald-700 block"></asp:Label>

        <!-- Booked Tokens Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">My Queue Tokens</h3>
            <p class="text-xs text-slate-500">Live updates as staff call or complete tokens</p>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="Token #">
                  <ItemStyle CssClass="font-bold text-blue-600 qs-mono" />
                  <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("TokenNumber") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("BusinessName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer">
                  <ItemTemplate>
                    <asp:Label ID="Label3" runat="server" Text='<%# Eval("CustomerName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Service">
                  <ItemTemplate>
                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("ServiceName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Booked Time">
                  <ItemStyle CssClass="tabular-nums text-slate-500" />
                  <ItemTemplate>
                    <asp:Label ID="Label5" runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("JoinedTime").ToString()) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Position / Est. Wait">
                  <ItemStyle CssClass="tabular-nums text-slate-700 font-medium" />
                  <ItemTemplate>
                    <%# Eval("Status").ToString() == "Waiting" ? ("#" + Eval("QueuePosition") + " (~" + Eval("EstWaitMinutes") + " min)") : "-" %>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Serving" ? "qs-badge badge-crowd-low" : (Eval("Status").ToString() == "Completed" ? "qs-badge bg-blue-50 text-blue-700 border border-blue-200" : (Eval("Status").ToString() == "Cancelled" || Eval("Status").ToString() == "Skipped" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate")) %>'>
                      <%# HttpUtility.HtmlEncode(Eval("Status").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1.5" />
                  <ItemTemplate>
                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("Status").ToString() == "Waiting" %>' CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs">Edit</asp:LinkButton>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="cmd_cancel" CommandArgument='<%# Eval("Id") %>' Visible='<%# Eval("Status").ToString() == "Waiting" %>' CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs" OnClientClick="return confirm('Cancel this waiting queue token?');">Cancel</asp:LinkButton>
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
            </asp:GridView>
          </div>
        </div>

        <!-- Live Facility Crowd Status -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Current Venue Occupancy</h3>
            <p class="text-xs text-slate-500">Live hall occupancy reported by participating businesses</p>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewCrowd" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="lblBiz" runat="server" Text='<%# Eval("BusinessName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Occupancy / Capacity">
                  <ItemStyle CssClass="font-medium text-slate-700 tabular-nums" />
                  <ItemTemplate>
                    <span><%# Eval("CurrentOccupancy") %> / <%# Eval("MaxCapacity") %></span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Crowd Level">
                  <ItemTemplate>
                    <span class='<%# Eval("CrowdLevel").ToString() == "Low" ? "qs-badge badge-crowd-low" : (Eval("CrowdLevel").ToString() == "High" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate") %>'>
                      <%# Eval("CrowdLevel") %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Last Updated">
                  <ItemStyle CssClass="text-slate-500 tabular-nums" />
                  <ItemTemplate>
                    <asp:Label ID="lblUpd" runat="server" Text='<%# Eval("UpdatedTime") %>'></asp:Label>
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
      document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('my-queue', '../');
    });
  </script>
</body>
</html>
