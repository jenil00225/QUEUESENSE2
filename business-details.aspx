<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="business-details.aspx.cs" Inherits="QueueSense.BusinessDetails" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="HeadContent" runat="server">
  <title>Business Details — QueueSense</title>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

  <form id="formDetails" runat="server">
  <main class="flex-1 max-w-5xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-8 space-y-6">
    <div class="flex items-center justify-between gap-4">
      <a href="explore.aspx" class="qs-btn qs-btn-outline text-xs py-2 px-3.5">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" /></svg>
        Back to Explore
      </a>
    </div>

    <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="qs-panel p-10 text-center space-y-3">
      <h1 class="text-lg font-bold text-slate-900">Business unavailable</h1>
      <p class="text-xs sm:text-sm text-slate-500">This business could not be found or is not currently active on QueueSense.</p>
      <a href="explore.aspx" class="inline-flex qs-btn qs-btn-primary text-xs px-4 py-2">Browse Active Businesses</a>
    </asp:Panel>

    <asp:DataList ID="DataList1" runat="server" RepeatLayout="Flow" CssClass="block w-full" OnItemCommand="DataList1_ItemCommand">
      <ItemTemplate>
        <div class="qs-panel overflow-hidden">
          <div class="relative h-60 sm:h-72 w-full bg-slate-900 flex items-center justify-center overflow-hidden">
            <%# RenderHeroImage(Eval("Image"), Eval("BusinessName"), Eval("CatIcon")) %>
            <div class="absolute inset-0 bg-gradient-to-t from-slate-950/90 via-slate-950/35 to-transparent"></div>

            <div class="absolute bottom-6 left-6 right-6 flex flex-col sm:flex-row sm:items-end justify-between gap-4 text-white">
              <div class="space-y-2">
                <div class="flex flex-wrap items-center gap-2">
                  <span class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-md text-xs font-semibold bg-blue-600 text-white">
                    <span><%# HttpUtility.HtmlEncode(Eval("CatIcon").ToString()) %></span>
                    <%# HttpUtility.HtmlEncode(Eval("Category").ToString()) %>
                  </span>
                  <span class='<%# Convert.ToBoolean(Eval("IsQueuePaused")) ? "inline-flex items-center px-2.5 py-1 rounded-md text-xs font-semibold bg-amber-500 text-white" : "inline-flex items-center px-2.5 py-1 rounded-md text-xs font-semibold bg-emerald-600 text-white" %>'>
                    <%# Convert.ToBoolean(Eval("IsQueuePaused")) ? "Queue Paused" : "Queue Open" %>
                  </span>
                </div>
                <h1 class="text-2xl sm:text-3xl font-bold tracking-tight text-white"><%# HttpUtility.HtmlEncode(Eval("BusinessName").ToString()) %></h1>
              </div>

              <div class="flex items-center gap-2.5 shrink-0">
                <asp:LinkButton ID="btnFavDetail" runat="server" CommandName="cmd_fav" CommandArgument='<%# Eval("Id") %>'
                  CssClass='<%# Convert.ToBoolean(Eval("IsFav")) ? "qs-btn px-4 py-2.5 text-xs bg-rose-600 hover:bg-rose-700 text-white" : "qs-btn px-4 py-2.5 text-xs bg-white hover:bg-slate-100 text-slate-900" %>'>
                  <%# Convert.ToBoolean(Eval("IsFav")) ? "Saved" : "Save Favorite" %>
                </asp:LinkButton>
                <a href='<%# Session["unm"] != null && string.Equals(Session["role"] as string, "user", StringComparison.OrdinalIgnoreCase) ? ("user/my-queue.aspx?bizId=" + Eval("Id")) : "login.aspx" %>'
                   class='<%# Convert.ToBoolean(Eval("IsQueuePaused")) ? "qs-btn px-5 py-2.5 text-xs bg-amber-100 text-amber-900 border border-amber-300" : "qs-btn qs-btn-primary px-5 py-2.5 text-xs text-center" %>'>
                  <%# Convert.ToBoolean(Eval("IsQueuePaused")) ? "Queue Paused" : "Join Queue" %>
                </a>
              </div>
            </div>
          </div>

          <asp:Panel ID="pnlPausedNote" runat="server" Visible='<%# Convert.ToBoolean(Eval("IsQueuePaused")) %>' CssClass="px-6 py-3 bg-amber-50 border-b border-amber-200 text-xs text-amber-900 font-medium">
            Queue paused: <%# HttpUtility.HtmlEncode(Eval("QueuePausedReason").ToString() != "" ? Eval("QueuePausedReason").ToString() : "Temporarily paused by staff. Please check back shortly.") %>
          </asp:Panel>

          <!-- Live Queue Summary -->
          <div class="p-6 grid grid-cols-2 lg:grid-cols-4 gap-4 bg-white border-b border-slate-100">
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Now Serving</p>
              <p class="text-xl font-bold text-slate-900 qs-mono mt-1"><%# HttpUtility.HtmlEncode(Eval("NowServingToken").ToString()) %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Waiting in Line</p>
              <p class="text-xl font-bold text-blue-700 mt-1 tabular-nums"><%# Eval("WaitingCount") %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Est. Wait Time</p>
              <p class="text-xl font-bold text-slate-900 mt-1 tabular-nums"><%# HttpUtility.HtmlEncode(Eval("EstimatedWaitDisplay").ToString()) %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Active Counters</p>
              <p class="text-xl font-bold text-teal-700 mt-1 tabular-nums"><%# Eval("ActiveCounters") %></p>
            </div>
          </div>

          <!-- Business Info Grid -->
          <div class="p-6 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 bg-white">
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Capacity</p>
              <p class="text-sm font-bold text-slate-900 mt-1 tabular-nums"><%# HttpUtility.HtmlEncode(Eval("Capacity").ToString()) %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Operating Hours</p>
              <p class="text-sm font-semibold text-slate-900 mt-1 tabular-nums"><%# HttpUtility.HtmlEncode(Eval("OpenTime").ToString()) %> – <%# HttpUtility.HtmlEncode(Eval("CloseTime").ToString()) %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Contact</p>
              <p class="text-sm font-semibold text-slate-900 mt-1 tabular-nums"><%# HttpUtility.HtmlEncode(Eval("Phone").ToString()) %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Address</p>
              <p class="text-sm font-semibold text-slate-900 mt-1"><%# HttpUtility.HtmlEncode(Eval("Address").ToString()) %></p>
            </div>
          </div>
        </div>
      </ItemTemplate>
    </asp:DataList>

    <!-- Services Offered Section -->
    <asp:Panel ID="pnlServices" runat="server" Visible="false" CssClass="qs-panel overflow-hidden">
      <div class="px-6 py-4 border-b border-slate-200 flex items-center justify-between">
        <div>
          <h2 class="text-sm font-bold text-slate-900">Available Services &amp; Counters</h2>
          <p class="text-xs text-slate-500">Pick a service to generate your online queue token</p>
        </div>
      </div>
      <div class="overflow-x-auto">
        <asp:GridView ID="gvServices" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
          <Columns>
            <asp:TemplateField HeaderText="Service">
              <ItemStyle CssClass="font-semibold text-slate-900" />
              <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("ServiceName").ToString()) %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Counter">
              <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("CounterName").ToString()) %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Avg. Service Time">
              <ItemStyle CssClass="tabular-nums text-slate-600" />
              <ItemTemplate><%# HttpUtility.HtmlEncode(Eval("AvgTime").ToString()) %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status">
              <ItemTemplate><span class="qs-badge badge-crowd-low"><%# HttpUtility.HtmlEncode(Eval("Status").ToString()) %></span></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Action">
              <HeaderStyle CssClass="text-right" />
              <ItemStyle CssClass="text-right" />
              <ItemTemplate>
                <a href='<%# BuildServiceBookingUrl(Eval("ServiceName").ToString()) %>' class="qs-btn qs-btn-primary text-xs py-1 px-3">Take Token</a>
              </ItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate>
            <div class="p-6 text-center text-xs text-slate-500">No active services are currently listed for this business.</div>
          </EmptyDataTemplate>
        </asp:GridView>
      </div>
    </asp:Panel>

    <!-- Reviews Section -->
    <asp:Panel ID="pnlReviews" runat="server" Visible="false" CssClass="qs-panel overflow-hidden">
      <div class="px-6 py-4 border-b border-slate-200">
        <h2 class="text-sm font-bold text-slate-900">Customer Reviews</h2>
      </div>
      <div class="divide-y divide-slate-100">
        <asp:Repeater ID="rptReviews" runat="server">
          <ItemTemplate>
            <div class="px-6 py-4 space-y-1">
              <div class="flex items-center justify-between gap-2">
                <span class="text-xs font-semibold text-slate-900"><%# HttpUtility.HtmlEncode(Eval("UserName").ToString()) %></span>
                <span class="text-xs font-bold text-amber-600 tabular-nums"><%# HttpUtility.HtmlEncode(Eval("Rating").ToString()) %> / 5</span>
              </div>
              <p class="text-xs text-slate-600"><%# HttpUtility.HtmlEncode(Eval("Comment").ToString()) %></p>
              <%# (Eval("Reply") != DBNull.Value && Eval("Reply").ToString() != "" && Eval("Reply").ToString() != "Pending")
                  ? "<p class='text-[11px] text-teal-700 bg-teal-50 border border-teal-100 rounded-md px-3 py-1.5 mt-1'><strong>Business Reply:</strong> " + HttpUtility.HtmlEncode(Eval("Reply").ToString()) + "</p>"
                  : "" %>
            </div>
          </ItemTemplate>
        </asp:Repeater>
      </div>
    </asp:Panel>
  </main>
  </form>

</asp:Content>
