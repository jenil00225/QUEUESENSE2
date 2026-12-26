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

    <asp:DataList ID="DataList1" runat="server" RepeatLayout="Flow" CssClass="block w-full" OnItemCommand="DataList1_ItemCommand">
      <ItemTemplate>
        <div class="qs-panel overflow-hidden">
          <!-- Business Uploaded Image -->
          <div class="relative h-64 sm:h-80 w-full bg-slate-900 flex items-center justify-center overflow-hidden">
            <%# Eval("Image") != DBNull.Value && Eval("Image").ToString() != ""
                ? "<img src='" + Eval("Image") + "' alt='" + Eval("BusinessName") + "' class='w-full h-full object-cover' />"
                : "<span class='text-2xl font-bold tracking-tight text-slate-300'>" + HttpUtility.HtmlEncode(Eval("BusinessName").ToString()) + "</span>" %>
            <div class="absolute inset-0 bg-gradient-to-t from-slate-950/90 via-slate-950/30 to-transparent"></div>

            <div class="absolute bottom-6 left-6 right-6 flex flex-col sm:flex-row sm:items-end justify-between gap-4 text-white">
              <div class="space-y-2">
                <div class="flex flex-wrap items-center gap-2">
                  <span class="inline-flex items-center px-2.5 py-1 rounded-md text-xs font-semibold bg-blue-600 text-white">
                    <%# Eval("Category") %>
                  </span>
                  <span class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-md text-xs font-semibold bg-emerald-600 text-white">
                    <%# Eval("Status") %>
                  </span>
                </div>
                <h1 class="text-2xl sm:text-3xl font-bold tracking-tight text-white"><%# Eval("BusinessName") %></h1>
              </div>

              <div class="flex items-center gap-2.5 shrink-0">
                <asp:LinkButton ID="btnFavDetail" runat="server" CommandName="cmd_fav" CommandArgument='<%# Eval("Id") %>'
                  CssClass='<%# Convert.ToBoolean(Eval("IsFav")) ? "qs-btn px-4 py-2.5 text-sm bg-rose-600 hover:bg-rose-700 text-white" : "qs-btn px-4 py-2.5 text-sm bg-white hover:bg-slate-100 text-slate-900" %>'>
                  <%# Convert.ToBoolean(Eval("IsFav")) ? "&#9829; Saved" : "&#9825; Save Favorite" %>
                </asp:LinkButton>
                <a href='<%# Session["unm"] != null ? ("user/my-queue.aspx?biz=" + Server.UrlEncode(Eval("BusinessName").ToString())) : "login.aspx" %>' class="qs-btn qs-btn-primary px-5 py-2.5 text-sm text-center">
                  Join Queue
                </a>
              </div>
            </div>
          </div>

          <!-- Business Info Grid -->
          <div class="p-6 sm:p-8 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 bg-white">
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Capacity</p>
              <p class="text-xl font-bold text-slate-900 mt-1 tabular-nums"><%# Eval("Capacity") %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Operating Hours</p>
              <p class="text-sm font-semibold text-slate-900 mt-1 tabular-nums"><%# Eval("OpenTime") %> – <%# Eval("CloseTime") %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Contact</p>
              <p class="text-sm font-semibold text-slate-900 mt-1 tabular-nums"><%# Eval("Phone") %></p>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200/80">
              <p class="text-[11px] font-semibold uppercase tracking-wider text-slate-500">Address</p>
              <p class="text-sm font-semibold text-slate-900 mt-1"><%# Eval("Address") %></p>
            </div>
          </div>
        </div>
      </ItemTemplate>
    </asp:DataList>
  </main>
  </form>

</asp:Content>
