<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="about.aspx.cs" Inherits="QueueSense.About" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="HeadContent" runat="server">
  <title>About Us — QueueSense</title>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

  <main class="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-10 space-y-12">

    <!-- Project Header -->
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

    <!-- Architectural Pillars -->
    <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
      <div class="qs-panel p-6 space-y-3">
        <div class="w-10 h-10 rounded-lg bg-blue-50 text-blue-600 flex items-center justify-center font-bold">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 7h6m0 10v-3m-3 3h.01M9 17h.01M9 14h.01M12 14h.01M15 11h.01M12 11h.01M9 11h.01M7 21h10a2 2 0 002-2V5a2 2 0 00-2-2H7a2 2 0 00-2 2v14a2 2 0 002 2z" /></svg>
        </div>
        <h3 class="text-base font-bold text-slate-900"><asp:Label ID="lblP1Title" runat="server"></asp:Label></h3>
        <p class="text-xs sm:text-sm text-slate-600 leading-relaxed">
          <asp:Label ID="lblP1Desc" runat="server"></asp:Label>
        </p>
      </div>

      <div class="qs-panel p-6 space-y-3">
        <div class="w-10 h-10 rounded-lg bg-teal-50 text-teal-600 flex items-center justify-center font-bold">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" /></svg>
        </div>
        <h3 class="text-base font-bold text-slate-900"><asp:Label ID="lblP2Title" runat="server"></asp:Label></h3>
        <p class="text-xs sm:text-sm text-slate-600 leading-relaxed">
          <asp:Label ID="lblP2Desc" runat="server"></asp:Label>
        </p>
      </div>

      <div class="qs-panel p-6 space-y-3">
        <div class="w-10 h-10 rounded-lg bg-indigo-50 text-indigo-600 flex items-center justify-center font-bold">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 20l4-16m4 4l4 4-4 4M6 16l-4-4 4-4" /></svg>
        </div>
        <h3 class="text-base font-bold text-slate-900"><asp:Label ID="lblP3Title" runat="server"></asp:Label></h3>
        <p class="text-xs sm:text-sm text-slate-600 leading-relaxed">
          <asp:Label ID="lblP3Desc" runat="server"></asp:Label>
        </p>
      </div>
    </div>

    <!-- Platform Specifications Summary -->
    <div class="qs-panel p-6 sm:p-8">
      <h3 class="text-xs font-bold uppercase tracking-wider text-slate-500 mb-6 border-b border-slate-100 pb-3">Platform Specifications &amp; Architecture</h3>
      <div class="grid grid-cols-2 md:grid-cols-4 gap-6 text-left">
        <div>
          <span class="text-xs text-slate-500 uppercase font-semibold">Project Title</span>
          <p class="text-sm font-bold text-slate-900 mt-1"><asp:Label ID="lblProjTitle" runat="server"></asp:Label></p>
          <p class="text-xs text-slate-500">Queue Management</p>
        </div>
        <div>
          <span class="text-xs text-slate-500 uppercase font-semibold">Project Guide</span>
          <p class="text-sm font-bold text-slate-900 mt-1"><asp:Label ID="lblProjGuide" runat="server"></asp:Label></p>
          <p class="text-xs text-slate-500">Faculty Guide</p>
        </div>
        <div>
          <span class="text-xs text-slate-500 uppercase font-semibold">Department</span>
          <p class="text-sm font-bold text-slate-900 mt-1"><asp:Label ID="lblDepartment" runat="server"></asp:Label></p>
          <p class="text-xs text-slate-500">Academic Year 2025–26</p>
        </div>
        <div>
          <span class="text-xs text-slate-500 uppercase font-semibold">Technology Stack</span>
          <p class="text-sm font-bold text-slate-900 mt-1"><asp:Label ID="lblTechStack" runat="server"></asp:Label></p>
          <p class="text-xs text-slate-500">Web Forms Architecture</p>
        </div>
      </div>
    </div>

  </main>

</asp:Content>
