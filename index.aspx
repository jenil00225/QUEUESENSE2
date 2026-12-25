<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="QueueSense.Index" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="HeadContent" runat="server">
  <title>QueueSense — Smart Queue &amp; Waiting Time Management</title>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

  <!-- HERO SECTION -->
  <section class="py-12 lg:py-20 bg-white border-b border-slate-200">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-12 items-center">

        <!-- Left Hero Copy & Search -->
        <div class="lg:col-span-7 space-y-6">
          <% if (Session["unm"] != null) { %>
            <div class="inline-flex items-center gap-2 px-2.5 py-1 rounded-md bg-emerald-50 border border-emerald-200 text-emerald-800 text-xs font-semibold">
              <span class="pulse-dot pulse-dot-low"></span> Signed in as <%= HttpUtility.HtmlEncode(Session["name"] != null ? Session["name"].ToString() : Session["unm"].ToString()) %>
            </div>

            <h1 class="text-3xl sm:text-4xl lg:text-5xl font-extrabold text-slate-900 tracking-tight leading-[1.15]">
              Manage your queues without waiting in line
            </h1>

            <p class="text-base text-slate-600 max-w-xl leading-relaxed">
              Reserve digital tokens remotely, check live waiting times across local venues, and receive updates before your turn arrives.
            </p>
          <% } else { %>
            <div class="inline-flex items-center gap-2 px-2.5 py-1 rounded-md bg-blue-50 border border-blue-200 text-blue-700 text-xs font-semibold">
              <span class="pulse-dot pulse-dot-low"></span> Real-Time Queue &amp; Token Platform
            </div>

            <h1 class="text-3xl sm:text-4xl lg:text-5xl font-extrabold text-slate-900 tracking-tight leading-[1.15]">
              Know the wait before you go.
            </h1>

            <p class="text-base text-slate-600 max-w-xl leading-relaxed">
              QueueSense connects visitors and service teams with live queue counts, estimated wait times, and remote digital tokens for clinics, banks, and service centers.
            </p>
          <% } %>

          <!-- Search Bar -->
          <div class="bg-slate-50 p-2 rounded-xl border border-slate-200 max-w-2xl">
            <form action="explore.aspx" method="GET" class="flex flex-col sm:flex-row items-stretch sm:items-center gap-2">
              <div class="flex-1 flex items-center gap-2.5 px-3 bg-white border border-slate-200 rounded-lg">
                <svg class="w-4 h-4 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                </svg>
                <input type="text" name="q" id="homeSearchInput" placeholder="Search hospitals, salons, service centers..." class="w-full text-sm text-slate-800 focus:outline-none placeholder-slate-400 py-2.5 bg-transparent">
              </div>

              <button type="submit" class="qs-btn qs-btn-primary px-5 py-2.5 text-sm rounded-lg shrink-0">
                Find Venues
              </button>
            </form>
          </div>

          <!-- Quick Action Buttons -->
          <div class="flex flex-wrap items-center gap-3">
            <% if (Session["unm"] != null) { %>
              <a href="user/my-queue.aspx" class="qs-btn qs-btn-primary px-5 py-2.5 text-sm">
                Book Queue Token
              </a>
              <a href="user/dashboard.aspx" class="qs-btn qs-btn-outline px-5 py-2.5 text-sm">
                Open Dashboard
              </a>
              <a href="compare.aspx" class="qs-btn qs-btn-outline px-5 py-2.5 text-sm">
                Compare Venues
              </a>
            <% } else { %>
              <a href="register.aspx" class="qs-btn qs-btn-primary px-5 py-2.5 text-sm">
                Get Started Free
              </a>
              <a href="explore.aspx" class="qs-btn qs-btn-outline px-5 py-2.5 text-sm">
                Explore Active Queues
              </a>
              <a href="compare.aspx" class="qs-btn qs-btn-outline px-5 py-2.5 text-sm">
                Compare Venues
              </a>
            <% } %>
          </div>
        </div>

        <!-- Right Hero Live Queue Snapshot -->
        <div class="lg:col-span-5">
          <div class="qs-panel p-5 sm:p-6 space-y-5">
            <div class="flex items-center justify-between pb-4 border-b border-slate-100">
              <div class="flex items-center gap-3 min-w-0">
                <div class="w-10 h-10 rounded-lg bg-blue-50 border border-blue-100 text-blue-600 flex items-center justify-center shrink-0">
                  <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4" /></svg>
                </div>
                <div class="min-w-0">
                  <h3 class="font-bold text-sm text-slate-900 truncate"><%= HttpUtility.HtmlEncode(HeroBizName) %></h3>
                  <p class="text-xs text-slate-500 truncate"><%= HttpUtility.HtmlEncode(HeroBizCategory) %></p>
                </div>
              </div>
              <span class="qs-badge badge-crowd-low">
                <span class="pulse-dot pulse-dot-low"></span> Active
              </span>
            </div>

            <div class="grid grid-cols-2 gap-3">
              <div class="bg-slate-50 p-3.5 rounded-lg border border-slate-200/80">
                <p class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">In Queue</p>
                <div class="flex items-baseline gap-1.5 mt-1">
                  <span class="text-2xl font-bold text-slate-900 tabular-nums"><%= HeroWaitingCount %></span>
                  <span class="text-xs text-slate-500">waiting</span>
                </div>
              </div>

              <div class="bg-slate-50 p-3.5 rounded-lg border border-slate-200/80">
                <p class="text-[11px] font-semibold text-slate-500 uppercase tracking-wider">Active Venues</p>
                <div class="flex items-baseline gap-1.5 mt-1">
                  <span class="text-2xl font-bold text-blue-600 tabular-nums"><%= HeroActiveBusinesses %></span>
                  <span class="text-xs text-slate-500">verified</span>
                </div>
              </div>
            </div>

            <div class="bg-slate-900 text-white p-4 rounded-lg flex items-center justify-between gap-3">
              <div>
                <p class="text-[11px] uppercase font-semibold tracking-wider text-slate-400">Latest Token</p>
                <h4 class="text-xl font-bold qs-mono text-white mt-0.5"><%= HttpUtility.HtmlEncode(HeroLatestToken) %></h4>
              </div>
              <span class="px-2.5 py-1 rounded-md text-xs font-semibold bg-slate-800 text-teal-300 border border-slate-700"><%= HttpUtility.HtmlEncode(HeroLatestStatus) %></span>
            </div>

            <% if (Session["unm"] != null) { %>
              <a href="user/my-queue.aspx" class="qs-btn qs-btn-primary w-full py-2.5 text-sm">
                Book Your Token
              </a>
            <% } else { %>
              <a href="login.aspx" class="qs-btn qs-btn-primary w-full py-2.5 text-sm">
                Sign In to Book Token
              </a>
            <% } %>
          </div>
        </div>

      </div>
    </div>
  </section>

  <!-- VALUE METRICS STRIP -->
  <section class="py-8 bg-slate-50 border-b border-slate-200">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="grid grid-cols-2 lg:grid-cols-4 gap-6">
        <div class="space-y-1">
          <div class="text-sm font-bold text-slate-900">Remote Token Booking</div>
          <p class="text-xs text-slate-500">Claim your place in line before leaving home or office.</p>
        </div>
        <div class="space-y-1">
          <div class="text-sm font-bold text-slate-900">Live Wait Estimation</div>
          <p class="text-xs text-slate-500">Calculated from active counters and current queue depth.</p>
        </div>
        <div class="space-y-1">
          <div class="text-sm font-bold text-slate-900">Side-by-Side Comparison</div>
          <p class="text-xs text-slate-500">Compare wait time, distance, crowd level, and ratings.</p>
        </div>
        <div class="space-y-1">
          <div class="text-sm font-bold text-slate-900">Multi-Role Workspace</div>
          <p class="text-xs text-slate-500">Dedicated portals for visitors, counter staff, and admins.</p>
        </div>
      </div>
    </div>
  </section>

  <!-- CATEGORY DIRECTORY -->
  <section class="py-12 lg:py-16 bg-slate-50">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4 mb-8">
        <div>
          <p class="text-xs font-semibold uppercase tracking-wider text-blue-600">Browse by Sector</p>
          <h2 class="text-2xl font-bold text-slate-900 mt-1">Service Categories</h2>
        </div>
        <a href="explore.aspx" class="text-xs font-semibold text-blue-600 hover:underline">View all categories &rarr;</a>
      </div>

      <form id="formCategories" runat="server">
      <div class="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3.5">
      <asp:Repeater ID="DataList1" runat="server" OnItemCommand="DataList1_ItemCommand">
        <ItemTemplate>
          <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_cid" CssClass="qs-card qs-card-interactive p-4 flex flex-col items-center justify-center text-center h-full">
            <span class="text-2xl mb-2"><%# Eval("Icon") %></span>
            <span class="text-[13px] font-semibold text-slate-800 line-clamp-1 block"><%# HttpUtility.HtmlEncode(Eval("CategoryName").ToString()) %></span>
            <span class="text-[11px] text-slate-500 mt-0.5 tabular-nums block">Capacity: <%# Eval("Capacity") %></span>
          </asp:LinkButton>
        </ItemTemplate>
      </asp:Repeater>
      </div>
      </form>
    </div>
  </section>

  <!-- ACTIVE VENUES -->
  <section class="py-12 lg:py-16 bg-white border-y border-slate-200">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="flex flex-col sm:flex-row sm:items-end justify-between mb-8 gap-4">
        <div>
          <p class="text-xs font-semibold uppercase tracking-wider text-teal-700">Live Venues</p>
          <h2 class="text-2xl font-bold text-slate-900 mt-1">Active Facilities Ready for Booking</h2>
          <p class="text-sm text-slate-500 mt-1">Inspect hall capacity or join a queue directly.</p>
        </div>
        <div class="flex items-center gap-2 shrink-0">
          <a href="compare.aspx" class="qs-btn qs-btn-outline text-xs py-2 px-3.5">Compare Selected</a>
          <a href="explore.aspx" class="qs-btn qs-btn-primary text-xs py-2 px-3.5">Explore All</a>
        </div>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
        <asp:Repeater ID="rptHomeBusinesses" runat="server">
          <ItemTemplate>
            <div class="qs-card overflow-hidden flex flex-col">
              <div class="relative h-44 w-full overflow-hidden bg-slate-100 flex items-center justify-center border-b border-slate-100">
                <%# Eval("Image") != DBNull.Value && Eval("Image").ToString() != ""
                    ? "<img src='" + Eval("Image") + "' alt='" + HttpUtility.HtmlAttributeEncode(Eval("BusinessName").ToString()) + "' class='w-full h-full object-cover' />"
                    : "<span class='text-4xl'>" + Eval("CatIcon") + "</span>" %>
                <div class="absolute top-3 left-3">
                  <span class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-md text-xs font-semibold bg-white/95 text-slate-800 border border-slate-200/80 shadow-xs">
                    <span><%# Eval("CatIcon") %></span> <%# HttpUtility.HtmlEncode(Eval("Category").ToString()) %>
                  </span>
                </div>
              </div>

              <div class="p-5 flex-1 flex flex-col justify-between gap-4">
                <div>
                  <h3 class="font-bold text-base text-slate-900 line-clamp-1"><%# HttpUtility.HtmlEncode(Eval("BusinessName").ToString()) %></h3>
                  <div class="mt-3 p-2.5 bg-slate-50 border border-slate-200/70 rounded-lg flex items-center justify-between text-xs">
                    <span class="text-slate-600 font-medium">Hall Capacity</span>
                    <span class="font-semibold text-slate-900 tabular-nums"><%# Eval("Capacity") %></span>
                  </div>
                </div>

                <div class="grid grid-cols-2 gap-2.5">
                  <a href='business-details.aspx?id=<%# Eval("Id") %>' class="qs-btn qs-btn-outline text-xs py-2 w-full">
                    View Details
                  </a>
                  <a href='<%# Session["unm"] != null ? ("user/my-queue.aspx?biz=" + Server.UrlEncode(Eval("BusinessName").ToString())) : "login.aspx" %>' class="qs-btn qs-btn-primary text-xs py-2 w-full">
                    Join Queue
                  </a>
                </div>
              </div>
            </div>
          </ItemTemplate>
        </asp:Repeater>
      </div>
    </div>
  </section>

  <!-- HOW IT WORKS SUMMARY -->
  <section class="py-12 lg:py-16 bg-slate-50">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="max-w-2xl mb-10">
        <p class="text-xs font-semibold uppercase tracking-wider text-blue-600">Workflow</p>
        <h2 class="text-2xl font-bold text-slate-900 mt-1">How QueueSense works in three steps</h2>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-3 gap-5">
        <div class="qs-panel p-6 space-y-2.5">
          <span class="inline-flex w-7 h-7 rounded-md bg-blue-50 text-blue-700 border border-blue-200 items-center justify-center font-bold text-xs tabular-nums">1</span>
          <h3 class="text-base font-bold text-slate-900">Choose a venue &amp; service</h3>
          <p class="text-xs sm:text-sm text-slate-600 leading-relaxed">
            Browse or compare facilities by live queue depth, crowd status, customer ratings, and distance.
          </p>
        </div>

        <div class="qs-panel p-6 space-y-2.5">
          <span class="inline-flex w-7 h-7 rounded-md bg-teal-50 text-teal-700 border border-teal-200 items-center justify-center font-bold text-xs tabular-nums">2</span>
          <h3 class="text-base font-bold text-slate-900">Book your digital token</h3>
          <p class="text-xs sm:text-sm text-slate-600 leading-relaxed">
            Reserve a sequential token online and see your position update as counter staff serve visitors.
          </p>
        </div>

        <div class="qs-panel p-6 space-y-2.5">
          <span class="inline-flex w-7 h-7 rounded-md bg-emerald-50 text-emerald-700 border border-emerald-200 items-center justify-center font-bold text-xs tabular-nums">3</span>
          <h3 class="text-base font-bold text-slate-900">Arrive right on time</h3>
          <p class="text-xs sm:text-sm text-slate-600 leading-relaxed">
            Receive status alerts when your turn approaches, check in at the counter, and leave feedback afterward.
          </p>
        </div>
      </div>
    </div>
  </section>

  <!-- CTA BANNER -->
  <section class="py-12 bg-slate-900 text-white border-t border-slate-800">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 flex flex-col md:flex-row md:items-center justify-between gap-6">
      <div class="space-y-1.5">
        <% if (Session["unm"] != null) { %>
          <h2 class="text-xl sm:text-2xl font-bold">Ready to manage your next visit?</h2>
          <p class="text-slate-300 text-sm">Book a live queue token or open your workspace dashboard.</p>
        <% } else { %>
          <h2 class="text-xl sm:text-2xl font-bold">Start managing queues with QueueSense</h2>
          <p class="text-slate-300 text-sm">Create a visitor or business account in under a minute.</p>
        <% } %>
      </div>
      <div class="flex flex-wrap items-center gap-3 shrink-0">
        <% if (Session["unm"] != null) { %>
          <a href="user/my-queue.aspx" class="qs-btn qs-btn-primary px-5 py-2.5 text-sm">Book Queue Token</a>
          <a href="user/dashboard.aspx" class="qs-btn qs-btn-outline px-5 py-2.5 text-sm">Open Dashboard</a>
        <% } else { %>
          <a href="register.aspx" class="qs-btn qs-btn-primary px-5 py-2.5 text-sm">Create Account</a>
          <a href="login.aspx" class="qs-btn qs-btn-outline px-5 py-2.5 text-sm">Sign In</a>
        <% } %>
      </div>
    </div>
  </section>

</asp:Content>

<asp:Content ContentPlaceHolderID="ScriptContent" runat="server">
</asp:Content>
