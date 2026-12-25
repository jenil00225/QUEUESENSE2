<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="register.aspx.cs" Inherits="QueueSense.Register" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Create Account — QueueSense</title>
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
        <h2 class="text-2xl xl:text-3xl font-bold leading-snug">
          One platform for visitors and service counters.
        </h2>
        <ul class="space-y-2.5 text-sm text-slate-300">
          <li class="flex items-center gap-2.5">
            <span class="text-teal-400 font-bold">&#10003;</span> Live queue tracking and wait estimation
          </li>
          <li class="flex items-center gap-2.5">
            <span class="text-teal-400 font-bold">&#10003;</span> Remote digital token reservation
          </li>
          <li class="flex items-center gap-2.5">
            <span class="text-teal-400 font-bold">&#10003;</span> Counter operations and crowd analytics
          </li>
        </ul>
      </div>

      <div class="text-xs text-slate-500">
        &copy; 2026 QueueSense. Smart Queue Management.
      </div>
    </div>

    <!-- Right Registration Form -->
    <div class="flex-1 flex items-center justify-center p-6 sm:p-10 bg-white overflow-y-auto">
      <div class="max-w-lg w-full space-y-5 py-4">

        <div class="lg:hidden flex items-center justify-between">
          <a href="index.aspx" class="flex items-center gap-2">
            <div class="w-8 h-8 rounded-lg bg-blue-600 text-white flex items-center justify-center">
              <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
            </div>
            <span class="qs-heading font-bold text-lg text-slate-900">QueueSense</span>
          </a>
          <a href="login.aspx" class="text-xs font-semibold text-blue-600">Sign In</a>
        </div>

        <div>
          <h1 class="text-2xl font-bold text-slate-900">Create your account</h1>
          <p class="text-xs sm:text-sm text-slate-500 mt-1">Choose whether you are booking queues or managing a facility.</p>
        </div>

        <!-- Account Type Segmented Control -->
        <div class="grid grid-cols-2 p-1 bg-slate-100 rounded-lg border border-slate-200">
          <button type="button" id="roleUserBtn" onclick="selectRole('user')" class="py-2 rounded-md text-xs font-semibold bg-white text-slate-900 shadow-xs transition-all">
            Visitor / Customer
          </button>
          <button type="button" id="roleBizBtn" onclick="selectRole('business')" class="py-2 rounded-md text-xs font-semibold text-slate-600 hover:text-slate-900 transition-all">
            Business / Facility
          </button>
        </div>

        <form id="form1" runat="server" class="space-y-4">
          <asp:HiddenField ID="hfRole" runat="server" ClientIDMode="Static" Value="user" />

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label for="txtFullName" class="qs-label">Full Name</label>
              <asp:TextBox ID="txtFullName" runat="server" ClientIDMode="Static" required="required" placeholder="Enter your full name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label for="txtPhone" class="qs-label">Phone Number</label>
              <asp:TextBox ID="txtPhone" runat="server" ClientIDMode="Static" TextMode="Phone" required="required" placeholder="e.g. 9876543210" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div>
            <label for="txtEmail" class="qs-label">Email Address</label>
            <asp:TextBox ID="txtEmail" runat="server" ClientIDMode="Static" TextMode="Email" required="required" placeholder="name@company.com" CssClass="qs-input"></asp:TextBox>
          </div>

          <div>
            <label for="flpimg" class="qs-label">Profile or Venue Image (.jpg, .png, .webp)</label>
            <asp:FileUpload ID="flpimg" runat="server" ClientIDMode="Static" CssClass="qs-input py-1.5 text-xs" />
          </div>

          <!-- Business Fields -->
          <div id="businessFields" class="hidden space-y-4 p-4 rounded-xl bg-slate-50 border border-slate-200">
            <div class="text-xs font-semibold text-slate-800 border-b border-slate-200 pb-2">Business &amp; Facility Details</div>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <div>
                <label for="txtBizName" class="qs-label">Business Name</label>
                <asp:TextBox ID="txtBizName" runat="server" ClientIDMode="Static" placeholder="e.g. Metro Health Clinic" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label for="ddlBizCategory" class="qs-label">Category</label>
                <asp:DropDownList ID="ddlBizCategory" runat="server" ClientIDMode="Static" CssClass="qs-select"></asp:DropDownList>
              </div>
            </div>

            <div>
              <label for="txtBizAddress" class="qs-label">Address</label>
              <asp:TextBox ID="txtBizAddress" runat="server" placeholder="Street address, area, city" CssClass="qs-input"></asp:TextBox>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-3 gap-3">
              <div>
                <label for="txtBizCapacity" class="qs-label">Hall Capacity</label>
                <asp:TextBox ID="txtBizCapacity" runat="server" TextMode="Number" Text="40" min="5" max="200" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label for="txtBizOpen" class="qs-label">Opening Time</label>
                <asp:TextBox ID="txtBizOpen" runat="server" Text="08:00 AM" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label for="txtBizClose" class="qs-label">Closing Time</label>
                <asp:TextBox ID="txtBizClose" runat="server" Text="08:00 PM" CssClass="qs-input"></asp:TextBox>
              </div>
            </div>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label for="txtPassword" class="qs-label">Password</label>
              <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" required="required" placeholder="Create password" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label for="txtConfirmPassword" class="qs-label">Confirm Password</label>
              <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" required="required" placeholder="Repeat password" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <asp:Button ID="btnRegister" runat="server" Text="Create User Account" CssClass="qs-btn qs-btn-primary w-full py-2.5 text-sm" OnClick="btnRegister_Click" />

          <div class="text-center pt-1">
            <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold text-emerald-700"></asp:Label>
          </div>
        </form>

        <p class="text-center text-xs text-slate-500 pt-2 border-t border-slate-100">
          Already have an account?
          <a href="login.aspx" class="font-semibold text-blue-600 hover:underline">Sign in</a>
        </p>

      </div>
    </div>

  </div>

  <script>
    function selectRole(role) {
      const userBtn = document.getElementById('roleUserBtn');
      const bizBtn = document.getElementById('roleBizBtn');
      const bizFields = document.getElementById('businessFields');
      const submitBtn = document.getElementById('btnRegister');
      const hfRole = document.getElementById('hfRole');

      if (hfRole) hfRole.value = role;

      if (role === 'user') {
        userBtn.className = 'py-2 rounded-md text-xs font-semibold bg-white text-slate-900 shadow-xs transition-all';
        bizBtn.className = 'py-2 rounded-md text-xs font-semibold text-slate-600 hover:text-slate-900 transition-all';
        bizFields.classList.add('hidden');
        if (submitBtn) {
          submitBtn.value = 'Create User Account';
          submitBtn.className = 'qs-btn qs-btn-primary w-full py-2.5 text-sm';
        }
      } else {
        bizBtn.className = 'py-2 rounded-md text-xs font-semibold bg-white text-teal-700 shadow-xs transition-all';
        userBtn.className = 'py-2 rounded-md text-xs font-semibold text-slate-600 hover:text-slate-900 transition-all';
        bizFields.classList.remove('hidden');
        if (submitBtn) {
          submitBtn.value = 'Register Business Account';
          submitBtn.className = 'qs-btn qs-btn-secondary w-full py-2.5 text-sm';
        }
      }
    }

    document.addEventListener('DOMContentLoaded', function () {
      var hfRole = document.getElementById('hfRole');
      if (hfRole && hfRole.value === 'business') {
        selectRole('business');
      }
    });
  </script>
</body>
</html>
