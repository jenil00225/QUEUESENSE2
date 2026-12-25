<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="how-it-works.aspx.cs" Inherits="QueueSense.HowItWorks" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="HeadContent" runat="server">
  <title>How It Works — QueueSense</title>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

  <main class="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-12 space-y-16">

    <!-- Hero Header -->
    <div class="text-center max-w-3xl mx-auto space-y-3">
      <span class="inline-block text-xs font-semibold uppercase tracking-wider text-blue-600">
        <asp:Label ID="lblBadge" runat="server"></asp:Label>
      </span>
      <h1 class="text-3xl sm:text-4xl font-bold text-slate-900 tracking-tight">
        <asp:Label ID="lblTitle" runat="server"></asp:Label>
      </h1>
      <p class="text-sm sm:text-base text-slate-600 leading-relaxed">
        <asp:Label ID="lblDesc" runat="server"></asp:Label>
      </p>
    </div>

    <!-- Dynamic Workflow Steps -->
    <div class="relative border-l-2 border-slate-200 ml-4 sm:ml-24 space-y-8 pb-4">
      <asp:Repeater ID="rptSteps" runat="server">
        <ItemTemplate>
          <div class="relative pl-6 sm:pl-10">
            <div class='<%# GetBadgeBgClass(Eval("BadgeColor").ToString()) %>'>
              <%# Eval("StepNumber") %>
            </div>
            <div class="qs-panel p-5 sm:p-6 space-y-1.5">
              <span class='<%# GetTagTextClass(Eval("BadgeColor").ToString()) %>'><%# Server.HtmlEncode(Eval("TagText").ToString()) %></span>
              <h3 class="text-lg font-bold text-slate-900"><%# Server.HtmlEncode(Eval("StepTitle").ToString()) %></h3>
              <p class="text-xs sm:text-sm text-slate-600 leading-relaxed">
                <%# Server.HtmlEncode(Eval("StepDescription").ToString()) %>
              </p>
            </div>
          </div>
        </ItemTemplate>
      </asp:Repeater>
    </div>

    <!-- CTA Card -->
    <div class="bg-slate-900 rounded-xl p-6 sm:p-8 text-white text-center space-y-3">
      <h2 class="text-xl sm:text-2xl font-bold"><asp:Label ID="lblCtaTitle" runat="server"></asp:Label></h2>
      <p class="text-slate-300 max-w-xl mx-auto text-xs sm:text-sm">
        <asp:Label ID="lblCtaDesc" runat="server"></asp:Label>
      </p>
      <div class="flex flex-wrap items-center justify-center gap-3 pt-2">
        <a href="explore.aspx" class="qs-btn qs-btn-primary text-xs sm:text-sm">Explore Active Queues</a>
        <a href="business/queue-management.aspx" class="qs-btn bg-slate-800 hover:bg-slate-700 text-white border border-slate-700 text-xs sm:text-sm">Operator Console</a>
      </div>
    </div>

  </main>

</asp:Content>
