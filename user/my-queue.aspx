<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="my-queue.aspx.cs" Inherits="QueueSense.User.MyQueue" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Book &amp; Track Queue — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" class="shrink-0" data-user="<%= HttpUtility.HtmlAttributeEncode(Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "")) %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Book &amp; Track Queue</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Generate an online token and monitor your live position and estimated wait time</p>
        </div>
        <a href="../compare.aspx" class="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0">Compare Venues</a>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-6xl w-full mx-auto space-y-6">

        <asp:Panel ID="pnlDemoBlock" runat="server" Visible="false" CssClass="p-4 rounded-xl bg-amber-50 border border-amber-200 text-amber-900 text-xs font-medium">
          Demo / Test Account Restriction: Demo accounts cannot generate tokens in real business queues or view real customer queue information.
        </asp:Panel>

        <!-- Book Queue Token Card -->
        <div class="qs-panel p-5 sm:p-6 space-y-5">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Get an Online Queue Token</h2>
            <p class="text-xs text-slate-500 mt-0.5">Select an active business and one of its currently available services.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Active Business</label>
              <asp:DropDownList ID="drpbiz" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpbiz_SelectedIndexChanged" CssClass="qs-select"></asp:DropDownList>
            </div>
            <div>
              <label class="qs-label">Customer Name (Your Account)</label>
              <asp:TextBox ID="txtcnm" runat="server" ReadOnly="true" CssClass="qs-input bg-slate-50 text-slate-600 cursor-not-allowed"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Available Service</label>
              <asp:DropDownList ID="drpsrv" runat="server" CssClass="qs-select"></asp:DropDownList>
            </div>
          </div>

          <!-- Selected Business Live Status Strip -->
          <asp:Panel ID="pnlBizStatus" runat="server" Visible="false" CssClass="rounded-lg border border-slate-200 bg-slate-50 p-4 grid grid-cols-2 sm:grid-cols-4 gap-3 text-xs">
            <div>
              <span class="block text-[10px] font-semibold uppercase tracking-wider text-slate-500">Queue State</span>
              <asp:Label ID="lblBizQueueState" runat="server" CssClass="font-bold text-emerald-700"></asp:Label>
            </div>
            <div>
              <span class="block text-[10px] font-semibold uppercase tracking-wider text-slate-500">Now Serving</span>
              <asp:Label ID="lblBizNowServing" runat="server" CssClass="font-bold text-slate-900 qs-mono"></asp:Label>
            </div>
            <div>
              <span class="block text-[10px] font-semibold uppercase tracking-wider text-slate-500">Waiting Ahead</span>
              <asp:Label ID="lblBizWaiting" runat="server" CssClass="font-bold text-blue-700 tabular-nums"></asp:Label>
            </div>
            <div>
              <span class="block text-[10px] font-semibold uppercase tracking-wider text-slate-500">Estimated Wait</span>
              <asp:Label ID="lblBizEta" runat="server" CssClass="font-bold text-slate-900 tabular-nums"></asp:Label>
            </div>
          </asp:Panel>

          <asp:Panel ID="pnlPausedWarning" runat="server" Visible="false" CssClass="p-3 rounded-lg bg-amber-50 border border-amber-200 text-amber-900 text-xs font-medium">
            <asp:Label ID="lblPausedReason" runat="server"></asp:Label>
          </asp:Panel>

          <div class="flex flex-wrap items-center gap-4 pt-1">
            <asp:Button ID="Button1" runat="server" Text="Book Queue Token" OnClick="Button1_Click" CssClass="qs-btn qs-btn-primary text-xs px-5 py-2.5" />
            <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold"></asp:Label>
          </div>
        </div>

        <!-- Booked Tokens Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between gap-2">
            <div>
              <h3 class="text-sm font-bold text-slate-900">My Queue Tokens</h3>
              <p class="text-xs text-slate-500">Online tokens can only be cancelled while in Waiting status. Completed and cancelled tokens remain in history.</p>
            </div>
            <asp:LinkButton ID="btnRefresh" runat="server" OnClick="btnRefresh_Click" CssClass="qs-btn qs-btn-outline text-xs py-1.5 px-3 shrink-0">Refresh Live Status</asp:LinkButton>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="Token #">
                  <ItemStyle CssClass="font-bold text-blue-600 qs-mono" />
                  <ItemTemplate>
                    <a href='token-confirmation.aspx?id=<%# Eval("Id") %>' class="hover:underline"><%# HttpUtility.HtmlEncode(Eval("TokenNumber").ToString()) %></a>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Source">
                  <ItemTemplate>
                    <span class="text-[11px] font-medium px-2 py-0.5 rounded bg-slate-100 text-slate-700"><%# HttpUtility.HtmlEncode(Eval("SourceLabel").ToString()) %></span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("BusinessName").ToString()) %></ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Service">
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("ServiceName").ToString()) %></ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Now Serving">
                  <ItemStyle CssClass="qs-mono text-slate-700" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("NowServingToken").ToString()) %></ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Position">
                  <ItemStyle CssClass="tabular-nums font-semibold" />
                  <ItemTemplate><%# Convert.ToInt32(Eval("QueuePosition")) > 0 ? ("#" + Eval("QueuePosition")) : "-" %></ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Est. Wait">
                  <ItemStyle CssClass="tabular-nums text-slate-600" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("EstimatedWaitDisplay").ToString()) %></ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Serving" ? "qs-badge badge-crowd-low" : (Eval("Status").ToString() == "Completed" ? "qs-badge bg-blue-50 text-blue-700 border border-blue-200" : (Eval("Status").ToString() == "Cancelled" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate")) %>'>
                      <%# HttpUtility.HtmlEncode(Eval("Status").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1.5" />
                  <ItemTemplate>
                    <a href='token-confirmation.aspx?id=<%# Eval("Id") %>' class="qs-btn qs-btn-outline py-1 px-2.5 text-xs">View</a>
                    <asp:LinkButton ID="btnCancel" runat="server" CommandName="cmd_cancel" CommandArgument='<%# Eval("Id") %>'
                      Visible='<%# Convert.ToBoolean(Eval("CanCancel")) %>'
                      CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs"
                      OnClientClick="return confirm('Cancel this waiting token?');">Cancel</asp:LinkButton>
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-10 text-center text-slate-500 text-xs">No queue tokens yet.</div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

        <!-- Live Facility Crowd Status -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Active Venue Occupancy</h3>
            <p class="text-xs text-slate-500">Latest occupancy reported by active QueueSense businesses</p>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewCrowd" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("BusinessName").ToString()) %></ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Occupancy / Capacity">
                  <ItemStyle CssClass="font-medium text-slate-700 tabular-nums" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("CurrentOccupancy").ToString()) %> / <%# HttpUtility.HtmlEncode(Eval("MaxCapacity").ToString()) %></ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Crowd Level">
                  <ItemTemplate>
                    <span class='<%# Eval("CrowdLevel").ToString() == "Low" ? "qs-badge badge-crowd-low" : (Eval("CrowdLevel").ToString() == "High" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate") %>'>
                      <%# HttpUtility.HtmlEncode(Eval("CrowdLevel").ToString()) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Last Updated">
                  <ItemStyle CssClass="text-slate-500 tabular-nums" />
                  <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("UpdatedTime").ToString()) %></ItemTemplate>
                </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                <div class="py-6 text-center text-slate-500 text-xs">No occupancy reports available for active businesses.</div>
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
      document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('my-queue', '../');
    });
  </script>
</body>
</html>
