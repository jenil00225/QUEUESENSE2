<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="QueueSense.Login" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Sign In — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex flex-col">

  <div class="min-h-screen flex flex-col lg:flex-row">

    <!-- Left Brand Column -->
    <div class="hidden lg:flex lg:w-5/12 bg-slate-900 border-r border-slate-800 p-10 xl:p-12 text-white flex-col justify-between">
      <a href="index.aspx" class="flex items-center gap-2.5">
        <div class="w-8 h-8 rounded-lg bg-blue-600 text-white flex items-center justify-center">
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
        </div>
        <span class="qs-heading font-bold text-lg tracking-tight text-white">QueueSense</span>
      </a>

      <div class="space-y-5 max-w-md">
        <h2 class="text-2xl xl:text-3xl font-bold tracking-tight leading-snug">
          Real-time queue access for visitors and service teams.
        </h2>
        <p class="text-slate-400 text-sm leading-relaxed">
          Sign in to manage active digital tokens, monitor live desk throughput, or administer platform operations.
        </p>

        <div class="grid grid-cols-1 gap-3 pt-2">
          <div class="bg-slate-800/60 p-3.5 rounded-lg border border-slate-800">
            <h4 class="text-xs font-semibold text-white">Citizen Portal</h4>
            <p class="text-xs text-slate-400 mt-0.5">Compare wait times, save favorite venues, and track your token.</p>
          </div>
          <div class="bg-slate-800/60 p-3.5 rounded-lg border border-slate-800">
            <h4 class="text-xs font-semibold text-white">Business Operations</h4>
            <p class="text-xs text-slate-400 mt-0.5">Manage active counters, update crowd levels, and serve tokens.</p>
          </div>
        </div>
      </div>

      <div class="text-xs text-slate-500">
        &copy; 2026 QueueSense. Smart Queue Management.
      </div>
    </div>

    <!-- Right Sign-In Form -->
    <div class="flex-1 flex items-center justify-center p-6 sm:p-10 lg:p-16 bg-white">
      <div class="max-w-sm w-full space-y-6">

        <div class="lg:hidden flex items-center justify-between">
          <a href="index.aspx" class="flex items-center gap-2">
            <div class="w-8 h-8 rounded-lg bg-blue-600 text-white flex items-center justify-center">
              <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
            </div>
            <span class="qs-heading font-bold text-lg text-slate-900">QueueSense</span>
          </a>
          <a href="index.aspx" class="text-xs font-medium text-slate-500 hover:text-slate-900">&larr; Back home</a>
        </div>

        <div>
          <h1 class="text-2xl font-bold text-slate-900">Sign in to QueueSense</h1>
          <p class="text-xs sm:text-sm text-slate-500 mt-1">Enter your account email and password to continue.</p>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="p-3 rounded-lg border text-xs font-medium">
          <asp:Label ID="lblStatus" runat="server"></asp:Label>
        </asp:Panel>

        <form id="form1" runat="server" class="space-y-4">
          <div>
            <label for="txtEmail" class="qs-label">Email Address</label>
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" required="required" autocomplete="email" placeholder="name@company.com" CssClass="qs-input"></asp:TextBox>
          </div>

          <div>
            <div class="flex items-center justify-between mb-1">
              <label for="txtPassword" class="qs-label mb-0">Password</label>
              <a href="forgot-password.aspx" class="text-xs font-semibold text-blue-600 hover:underline">Forgot password?</a>
            </div>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" required="required" autocomplete="current-password" placeholder="Enter your password" CssClass="qs-input"></asp:TextBox>
          </div>

          <asp:CheckBox ID="chkRemember" runat="server" Text="Keep me signed in on this device" CssClass="flex items-center gap-2 text-xs text-slate-600 font-medium cursor-pointer [&>input]:w-4 [&>input]:h-4 [&>input]:accent-blue-600 [&>input]:rounded [&>input]:cursor-pointer" />

          <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="qs-btn qs-btn-primary w-full py-2.5 text-sm" OnClick="btnLogin_Click" />

          <div class="space-y-1 text-xs">
            <asp:Label ID="lblEmail" runat="server"></asp:Label>
            <asp:Label ID="lblPassword" runat="server"></asp:Label>
          </div>
        </form>

        <p class="text-center text-xs text-slate-500 pt-2 border-t border-slate-100">
          Don't have an account?
          <a href="register.aspx" class="font-semibold text-blue-600 hover:underline">Create an account</a>
        </p>

      </div>
    </div>

  </div>

</body>
</html>
