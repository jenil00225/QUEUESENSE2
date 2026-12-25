<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="explore.aspx.cs" Inherits="QueueSense.Explore" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="HeadContent" runat="server">
  <title>Explore Live Queues — QueueSense</title>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

  <main class="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-8">
    <form id="formExplore" runat="server">

      <!-- Top Header & Search Bar -->
      <div class="mb-8 space-y-4">
        <div class="flex flex-col md:flex-row md:items-center justify-between gap-4">
          <div>
            <h1 class="text-2xl sm:text-3xl font-extrabold text-slate-950">Explore Live Queues</h1>
            <p class="text-xs sm:text-sm text-slate-500 mt-1">Discover genuine active businesses, compare wait times, and filter by category or service.</p>
          </div>
          <div class="flex items-center gap-3">
            <a href='<%= string.IsNullOrEmpty(SelectedCategory) ? "compare.aspx" : ("compare.aspx?category=" + Server.UrlEncode(SelectedCategory)) %>' class="qs-btn qs-btn-outline text-xs font-semibold py-2 px-3.5 flex items-center gap-2">
              <svg class="w-4 h-4 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" /></svg>
              Compare in Category
            </a>
          </div>
        </div>

        <!-- Server-Side Search, Service Filter & Sort Bar -->
        <div class="bg-white p-3 rounded-xl shadow-sm border border-slate-200 grid grid-cols-1 md:grid-cols-12 gap-3 items-center">
          <div class="md:col-span-5 flex items-center gap-2.5 px-2">
            <svg class="w-4 h-4 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
            </svg>
            <asp:TextBox ID="txtSearch" runat="server" placeholder="Search business name, address, or service..." CssClass="w-full text-sm text-slate-800 focus:outline-none placeholder-slate-400 py-1.5"></asp:TextBox>
          </div>

          <div class="md:col-span-3">
            <asp:DropDownList ID="ddlService" runat="server" AutoPostBack="True" OnSelectedIndexChanged="FilterChanged"
              CssClass="w-full bg-slate-50 border border-slate-200 rounded-lg px-3 py-2 text-xs font-semibold text-slate-700 focus:outline-none focus:border-blue-500">
            </asp:DropDownList>
          </div>

          <div class="md:col-span-2">
            <asp:DropDownList ID="ddlSort" runat="server" AutoPostBack="True" OnSelectedIndexChanged="FilterChanged"
              CssClass="w-full bg-slate-50 border border-slate-200 rounded-lg px-3 py-2 text-xs font-semibold text-slate-700 focus:outline-none focus:border-blue-500">
              <asp:ListItem Value="name">Name (A-Z)</asp:ListItem>
              <asp:ListItem Value="wait">Fastest Wait</asp:ListItem>
            </asp:DropDownList>
          </div>

          <div class="md:col-span-2 flex items-center gap-2">
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="FilterChanged" CssClass="qs-btn qs-btn-primary text-xs py-2 px-4 w-full" />
          </div>
        </div>
      </div>

      <!-- Layout: Filters Sidebar + Business Grid -->
      <div class="grid grid-cols-1 lg:grid-cols-4 gap-8 items-start">

        <!-- Left Filters Sidebar -->
        <aside class="qs-panel p-5 space-y-5">
          <div class="flex items-center justify-between pb-3 border-b border-slate-100">
            <h3 class="font-bold text-sm text-slate-900 flex items-center gap-2">
              <svg class="w-4 h-4 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 4a1 1 0 011-1h16a1 1 0 011 1v2.586a1 1 0 01-.293.707l-6.414 6.414a1 1 0 00-.293.707V17l-4 4v-6.586a1 1 0 00-.293-.707L3.293 7.293A1 1 0 013 6.586V4z" /></svg>
              Categories
            </h3>
            <a href="explore.aspx" class="text-xs text-blue-600 font-semibold hover:underline">Reset</a>
          </div>

          <div class="space-y-1" id="categoryFilterList">
            <a href="explore.aspx"
               class='flex items-center justify-between gap-2 text-xs cursor-pointer px-2.5 py-2 rounded-lg transition-colors <%= (SelectedCatId == 0 && string.IsNullOrEmpty(SelectedCategory)) ? "bg-blue-50 text-blue-700 font-semibold border border-blue-200" : "text-slate-700 hover:bg-slate-50 font-medium" %>'>
              <span>All Categories</span>
            </a>
            <asp:Repeater ID="DataListCat" runat="server" OnItemCommand="DataListCat_ItemCommand">
              <ItemTemplate>
                <asp:LinkButton ID="lnkCat" runat="server" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_cid"
                   CssClass='<%# (Convert.ToInt32(Eval("Id")) == SelectedCatId || string.Equals(Eval("CategoryName").ToString(), SelectedCategory, StringComparison.OrdinalIgnoreCase)) ? "flex items-center justify-between gap-2 text-xs cursor-pointer px-2.5 py-2 rounded-lg transition-colors bg-blue-50 text-blue-700 font-semibold border border-blue-200 w-full" : "flex items-center justify-between gap-2 text-xs cursor-pointer px-2.5 py-2 rounded-lg transition-colors text-slate-700 hover:bg-slate-50 w-full" %>'>
                  <div class="flex items-center gap-2 min-w-0">
                    <span><%# HttpUtility.HtmlEncode(Eval("Icon").ToString()) %></span>
                    <span class="font-medium truncate"><%# HttpUtility.HtmlEncode(Eval("CategoryName").ToString()) %></span>
                  </div>
                  <span class="text-[11px] text-slate-400 tabular-nums shrink-0"><%# HttpUtility.HtmlEncode(Eval("Capacity").ToString()) %></span>
                </asp:LinkButton>
              </ItemTemplate>
            </asp:Repeater>
          </div>
        </aside>

        <!-- Right Main Results Grid -->
        <section class="lg:col-span-3 space-y-5">
          <div class="flex flex-wrap items-center justify-between gap-2 text-xs text-slate-500">
            <div>
              Showing <strong class="text-slate-900 font-semibold tabular-nums"><asp:Label ID="lblCount" runat="server" Text="0"></asp:Label></strong> active businesses
              <%= string.IsNullOrEmpty(SelectedCategory) ? "" : ("in <strong class='text-blue-700'>" + Server.HtmlEncode(SelectedCategory) + "</strong>") %>
            </div>
            <a href="compare.aspx" class="text-blue-600 font-semibold hover:underline">Side-by-side compare &rarr;</a>
          </div>

          <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="p-3 rounded-lg bg-rose-50 border border-rose-200 text-rose-700 text-xs font-medium">
            <asp:Label ID="lblError" runat="server"></asp:Label>
          </asp:Panel>

          <!-- Grid Cards Container -->
          <div id="exploreGrid" class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5">
            <asp:Repeater ID="DataList1" runat="server" OnItemCommand="DataList1_ItemCommand">
              <ItemTemplate>
                <div class="venue-card qs-card overflow-hidden flex flex-col h-full">
                  <div class="relative h-40 w-full overflow-hidden bg-slate-100 flex items-center justify-center border-b border-slate-100">
                    <%# RenderBusinessThumb(Eval("Image"), Eval("BusinessName"), Eval("CatIcon")) %>

                    <div class="absolute top-3 left-3 right-3 flex items-center justify-between gap-2">
                      <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-md text-[11px] font-semibold bg-white text-slate-800 border border-slate-200 truncate max-w-[65%]">
                        <span><%# HttpUtility.HtmlEncode(Eval("CatIcon").ToString()) %></span>
                        <span class="truncate"><%# HttpUtility.HtmlEncode(Eval("Category").ToString()) %></span>
                      </span>
                      <asp:LinkButton ID="btnFav" runat="server" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_fav"
                        CssClass='<%# Convert.ToBoolean(Eval("IsFav")) ? "px-2 py-0.5 rounded-md text-[11px] font-semibold bg-rose-600 text-white border border-rose-600 shrink-0" : "px-2 py-0.5 rounded-md text-[11px] font-semibold bg-white text-slate-700 border border-slate-200 hover:border-rose-300 hover:text-rose-600 shrink-0" %>'>
                        <%# Convert.ToBoolean(Eval("IsFav")) ? "Saved" : "Save" %>
                      </asp:LinkButton>
                    </div>
                  </div>

                  <div class="p-4 flex-1 flex flex-col justify-between gap-4">
                    <div class="space-y-2.5">
                      <div class="flex items-start justify-between gap-2">
                        <h3 class="font-bold text-base text-slate-900 line-clamp-1"><%# HttpUtility.HtmlEncode(Eval("BusinessName").ToString()) %></h3>
                        <span class='<%# Convert.ToBoolean(Eval("IsQueuePaused")) ? "px-2 py-0.5 rounded-md text-[10px] font-semibold bg-amber-50 text-amber-800 border border-amber-200 shrink-0" : "px-2 py-0.5 rounded-md text-[10px] font-semibold bg-emerald-50 text-emerald-800 border border-emerald-200 shrink-0" %>'>
                          <%# HttpUtility.HtmlEncode(Eval("QueueStateLabel").ToString()) %>
                        </span>
                      </div>

                      <p class="text-[11px] text-slate-500 line-clamp-1"><%# HttpUtility.HtmlEncode(Eval("ServicesSummary").ToString()) %></p>

                      <div class="grid grid-cols-3 gap-2 text-center bg-slate-50 border border-slate-200/70 rounded-lg p-2">
                        <div>
                          <span class="block text-[10px] font-semibold uppercase text-slate-400">Serving</span>
                          <span class="text-xs font-bold text-slate-900 qs-mono"><%# HttpUtility.HtmlEncode(Eval("NowServingToken").ToString()) %></span>
                        </div>
                        <div>
                          <span class="block text-[10px] font-semibold uppercase text-slate-400">Waiting</span>
                          <span class="text-xs font-bold text-blue-700 tabular-nums"><%# Eval("WaitingCount") %></span>
                        </div>
                        <div>
                          <span class="block text-[10px] font-semibold uppercase text-slate-400">Est. Wait</span>
                          <span class="text-xs font-bold text-slate-800 tabular-nums"><%# HttpUtility.HtmlEncode(Eval("EstimatedWaitDisplay").ToString()) %></span>
                        </div>
                      </div>
                    </div>

                    <div class="grid grid-cols-2 gap-2">
                      <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_vdl" CssClass="qs-btn qs-btn-outline text-xs py-2 w-full text-center">
                        Details
                      </asp:LinkButton>
                      <a href='<%# Session["unm"] != null && string.Equals(Session["role"] as string, "user", StringComparison.OrdinalIgnoreCase) ? ("user/my-queue.aspx?bizId=" + Eval("Id")) : "login.aspx" %>'
                         class='<%# Convert.ToBoolean(Eval("IsQueuePaused")) ? "qs-btn qs-btn-outline text-xs py-2 w-full text-center text-amber-800 border-amber-200 bg-amber-50" : "qs-btn qs-btn-primary text-xs py-2 w-full text-center" %>'>
                        <%# Convert.ToBoolean(Eval("IsQueuePaused")) ? "Queue Paused" : "Join Queue" %>
                      </a>
                    </div>
                  </div>
                </div>
              </ItemTemplate>
            </asp:Repeater>
          </div>

          <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="qs-panel p-12 text-center space-y-3">
            <h3 class="text-base font-bold text-slate-900">No active venues found</h3>
            <p class="text-xs text-slate-500 max-w-sm mx-auto">
              No active service locations match your current category, service, or search filter.
            </p>
            <a href="explore.aspx" class="inline-flex qs-btn qs-btn-primary text-xs py-2 px-4">
              Show All Categories
            </a>
          </asp:Panel>
        </section>

      </div>
    </form>
  </main>

</asp:Content>
