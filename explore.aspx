<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="explore.aspx.cs" Inherits="QueueSense.Explore" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="HeadContent" runat="server">
  <title>Explore Live Queues — QueueSense</title>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

  <!-- Main Explore Interface -->
  <main class="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-8">
    
    <!-- Top Header & Search Bar -->
    <div class="mb-8 space-y-4">
      <div class="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <div>
          <h1 class="text-2xl sm:text-3xl font-extrabold text-slate-950">Explore Live Queues</h1>
          <p class="text-xs sm:text-sm text-slate-500 mt-1">Discover live waiting times, crowd occupancy, and active service counters.</p>
        </div>
        <div class="flex items-center gap-3">
          <a href="compare.aspx" class="qs-btn qs-btn-outline text-xs font-semibold py-2 px-3.5 flex items-center gap-2">
            <svg class="w-4 h-4 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" /></svg>
            Compare Departments
          </a>
        </div>
      </div>

      <!-- Search & Sorting Bar -->
      <div class="bg-white p-2.5 rounded-xl shadow-sm border border-slate-200 flex flex-col md:flex-row items-center gap-3">
        <div class="flex-1 flex items-center gap-3 px-3 w-full">
          <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
          </svg>
          <input type="text" id="searchInput" placeholder="Search by venue name, department, or service..." class="w-full text-sm text-slate-800 focus:outline-none placeholder-slate-400 py-1.5">
        </div>

        <div class="hidden md:block h-6 w-px bg-slate-200"></div>

        <!-- Sorting Dropdown -->
        <div class="flex items-center gap-2 w-full md:w-auto shrink-0 justify-between md:justify-start px-2">
          <span class="text-xs text-slate-500 font-medium">Sort By:</span>
          <select id="sortSelect" class="bg-slate-50 border border-slate-200 rounded-lg px-3 py-1.5 text-xs font-semibold text-slate-700 focus:outline-none focus:border-blue-500">
            <option value="recommended">Default Order</option>
            <option value="name">Name (A-Z)</option>
          </select>
        </div>
      </div>
    </div>

    <!-- Layout: Filters Sidebar + Business Grid -->
    <form id="formExplore" runat="server">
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

        <!-- Category Filter -->
        <div>
          <div class="space-y-1" id="categoryFilterList">
            <a href="explore.aspx"
               class='flex items-center justify-between gap-2 text-xs cursor-pointer px-2.5 py-2 rounded-lg transition-colors <%= (SelectedCatId == 0 && string.IsNullOrEmpty(SelectedCategory)) ? "bg-blue-50 text-blue-700 font-semibold border border-blue-200" : "text-slate-700 hover:bg-slate-50 font-medium" %>'>
              <span>All Categories</span>
            </a>
            <asp:Repeater ID="DataListCat" runat="server" OnItemCommand="DataListCat_ItemCommand">
              <ItemTemplate>
                <asp:LinkButton ID="lnkCat" runat="server" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_cid"
                   CssClass='<%# (Convert.ToInt32(Eval("Id")) == SelectedCatId || string.Equals(Eval("CategoryName").ToString(), SelectedCategory, StringComparison.OrdinalIgnoreCase)) ? "flex items-center justify-between gap-2 text-xs cursor-pointer px-2.5 py-2 rounded-lg transition-colors bg-blue-50 text-blue-700 font-semibold border border-blue-200 w-full" : "flex items-center justify-between gap-2 text-xs cursor-pointer px-2.5 py-2 rounded-lg transition-colors text-slate-700 hover:bg-slate-50 w-full" %>'>
                  <div class="flex items-center gap-2">
                    <span><%# Eval("Icon") %></span>
                    <span class="font-medium"><%# Eval("CategoryName") %></span>
                  </div>
                  <span class="text-[11px] text-slate-400 tabular-nums"><%# Eval("Capacity") %></span>
                </asp:LinkButton>
              </ItemTemplate>
            </asp:Repeater>
          </div>
        </div>
      </aside>

      <!-- Right Main Results Grid -->
      <section class="lg:col-span-3 space-y-5">
        <!-- Results Counter -->
        <div class="flex items-center justify-between text-xs text-slate-500">
          <div>
            Showing <strong id="resultsCount" class="text-slate-900 font-semibold tabular-nums">0</strong> active businesses
            <%= string.IsNullOrEmpty(SelectedCategory) ? "" : ("in <strong class='text-blue-700'>" + Server.HtmlEncode(SelectedCategory) + "</strong>") %>
          </div>
          <a href="compare.aspx" class="text-blue-600 font-semibold hover:underline">Side-by-side compare &rarr;</a>
        </div>

        <!-- Grid Cards Container -->
        <div id="exploreGrid" class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5">
          <asp:Repeater ID="DataList1" runat="server" OnItemCommand="DataList1_ItemCommand">
            <ItemTemplate>
              <div class="venue-card qs-card overflow-hidden flex flex-col h-full"
                   data-name='<%# Eval("BusinessName").ToString().ToLower() %>'
                   data-category='<%# Eval("Category").ToString().ToLower() %>'>
                <!-- Business Uploaded Image -->
                <div class="relative h-44 w-full overflow-hidden bg-slate-100 flex items-center justify-center border-b border-slate-100">
                  <%# Eval("Image") != DBNull.Value && Eval("Image").ToString() != ""
                      ? "<img src='" + Eval("Image") + "' alt='" + Eval("BusinessName") + "' class='w-full h-full object-cover' />"
                      : "<span class='text-4xl'>" + Eval("CatIcon") + "</span>" %>

                  <!-- Category Pill & Save Favorite -->
                  <div class="absolute top-3 left-3 right-3 flex items-center justify-between gap-2">
                    <span class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-md text-xs font-semibold bg-white text-slate-800 border border-slate-200">
                      <span><%# Eval("CatIcon") %></span> <%# Eval("Category") %>
                    </span>
                    <asp:LinkButton ID="btnFav" runat="server" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_fav"
                      CssClass='<%# Convert.ToBoolean(Eval("IsFav")) ? "px-2.5 py-1 rounded-md text-xs font-semibold bg-rose-600 text-white border border-rose-600" : "px-2.5 py-1 rounded-md text-xs font-semibold bg-white text-slate-700 border border-slate-200 hover:border-rose-300 hover:text-rose-600" %>'>
                      <%# Convert.ToBoolean(Eval("IsFav")) ? "&#9829; Saved" : "&#9825; Save" %>
                    </asp:LinkButton>
                  </div>
                </div>

                <!-- Card Body: Business Name & Capacity -->
                <div class="p-5 flex-1 flex flex-col justify-between">
                  <div>
                    <h3 class="font-bold text-base text-slate-900 line-clamp-1"><%# Eval("BusinessName") %></h3>

                    <div class="mt-3 px-3 py-2 bg-slate-50 border border-slate-200/70 rounded-lg flex items-center justify-between text-xs">
                      <span class="text-slate-500 font-medium">Capacity</span>
                      <span class="font-semibold text-slate-900 tabular-nums"><%# Eval("Capacity") %></span>
                    </div>
                  </div>

                  <!-- Actions -->
                  <div class="mt-4 grid grid-cols-2 gap-2.5">
                    <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_vdl" CssClass="qs-btn qs-btn-outline text-xs py-2 w-full text-center">
                      Details
                    </asp:LinkButton>
                    <a href='<%# Session["unm"] != null ? ("user/my-queue.aspx?biz=" + Server.UrlEncode(Eval("BusinessName").ToString())) : "login.aspx" %>' class="qs-btn qs-btn-primary text-xs py-2 w-full text-center">
                      Join Queue
                    </a>
                  </div>
                </div>
              </div>
            </ItemTemplate>
          </asp:Repeater>
        </div>

        <!-- Empty State (hidden by default) -->
        <div id="emptyState" class="hidden qs-panel p-12 text-center space-y-4">
          <div class="w-12 h-12 rounded-lg bg-slate-100 text-slate-500 flex items-center justify-center mx-auto">
            <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" /></svg>
          </div>
          <h3 class="text-base font-bold text-slate-900">No active venues found</h3>
          <p class="text-xs text-slate-500 max-w-sm mx-auto">
            No active service locations match your current category or search filter.
          </p>
          <a href="explore.aspx" class="qs-btn qs-btn-primary text-xs py-2 px-4">
            Show All Categories
          </a>
        </div>
      </section>

    </div>
    </form>
  </main>

</asp:Content>

<asp:Content ContentPlaceHolderID="ScriptContent" runat="server">
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      const urlParams = new URLSearchParams(window.location.search);
      const initialQuery = urlParams.get('q') || '';

      if (initialQuery) {
        document.getElementById('searchInput').value = initialQuery;
      }

      document.getElementById('searchInput').addEventListener('input', renderFilteredQueues);
      document.getElementById('sortSelect').addEventListener('change', renderFilteredQueues);

      renderFilteredQueues();
    });

    function renderFilteredQueues() {
      const grid = document.getElementById('DataList1') || document.getElementById('exploreGrid');
      const cards = Array.from(grid.querySelectorAll('.venue-card'));
      const query = (document.getElementById('searchInput').value || '').toLowerCase().trim();
      const sortBy = document.getElementById('sortSelect').value;

      let visible = [];
      cards.forEach(card => {
        const name = card.dataset.name || '';
        const cCat = card.dataset.category || '';

        let match = true;
        if (query && !name.includes(query) && !cCat.includes(query)) match = false;

        card.style.display = match ? '' : 'none';
        if (match) visible.push(card);
      });

      if (sortBy === 'name') {
        visible.sort((a, b) => (a.dataset.name || '').localeCompare(b.dataset.name || ''));
        visible.forEach(c => grid.appendChild(c));
      }

      document.getElementById('resultsCount').textContent = visible.length;
      const empty = document.getElementById('emptyState');
      if (visible.length === 0) {
        empty.classList.remove('hidden');
      } else {
        empty.classList.add('hidden');
      }
    }
  </script>
</asp:Content>
