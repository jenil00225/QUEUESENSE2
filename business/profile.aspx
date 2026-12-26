<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="profile.aspx.cs" Inherits="QueueSense.Business.Profile" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Business Profile — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex-1 flex min-h-screen w-full">
    <div id="bizSidebarContainer" class="shrink-0" data-user="<%= Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "") %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Business Profile</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Manage your public venue details, capacity, and operating hours</p>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-4xl w-full mx-auto space-y-6">

        <div class="qs-panel p-5 sm:p-6 space-y-5">
          <div class="border-b border-slate-100 pb-3">
            <h3 class="text-sm sm:text-base font-bold text-slate-900">Facility Listing Details</h3>
            <p class="text-xs text-slate-500 mt-0.5">Changes update your public listing on Explore and Compare immediately.</p>
          </div>

          <div class="space-y-4">
            <div class="flex flex-col sm:flex-row sm:items-center gap-4 pb-2">
              <asp:Image ID="imgBusiness" runat="server" Height="64px" Width="64px" CssClass="rounded-lg object-cover border border-slate-200 bg-slate-100 shrink-0" Visible="false" />
              <div class="flex-1">
                <label class="qs-label">Venue Photo (.png / .jpg)</label>
                <asp:FileUpload ID="flpimg" runat="server" CssClass="qs-input py-1.5 text-xs" />
              </div>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label class="qs-label">Business Name</label>
                <asp:TextBox ID="txtbnm" runat="server" placeholder="Business name" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Category</label>
                <asp:DropDownList ID="ddlcat" runat="server" CssClass="qs-select"></asp:DropDownList>
              </div>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <div>
                <label class="qs-label">Owner / Contact Name</label>
                <asp:TextBox ID="txtfnm" runat="server" placeholder="Contact name" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Phone Number</label>
                <asp:TextBox ID="txtphn" runat="server" placeholder="Phone number" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Email Address</label>
                <asp:TextBox ID="txteml" runat="server" placeholder="Email address" CssClass="qs-input"></asp:TextBox>
              </div>
            </div>

            <div>
              <label class="qs-label">Address</label>
              <asp:TextBox ID="txtaddr" runat="server" placeholder="Street address and city" CssClass="qs-input"></asp:TextBox>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <div>
                <label class="qs-label">Hall Capacity</label>
                <asp:TextBox ID="txtcap" runat="server" placeholder="50" CssClass="qs-input tabular-nums"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Opening Time</label>
                <asp:TextBox ID="txtopen" runat="server" placeholder="08:00 AM" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Closing Time</label>
                <asp:TextBox ID="txtclose" runat="server" placeholder="08:00 PM" CssClass="qs-input"></asp:TextBox>
              </div>
            </div>

            <div class="pt-4 border-t border-slate-100 flex flex-wrap items-center justify-between gap-3">
              <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold text-teal-700"></asp:Label>
              <asp:Button ID="Button1" runat="server" Text="Save Facility Profile" OnClick="Button1_Click" CssClass="qs-btn qs-btn-secondary py-2 px-5 text-xs" />
            </div>
          </div>
        </div>

        <!-- Dedicated Change Password Section -->
        <div class="qs-panel p-5 sm:p-6 space-y-5">
          <div class="border-b border-slate-100 pb-3">
            <h3 class="text-sm sm:text-base font-bold text-slate-900">Change Password</h3>
            <p class="text-xs text-slate-500 mt-0.5">Verify your current password to set a new one. Minimum 8 characters with uppercase, lowercase, and a number.</p>
          </div>

          <div class="space-y-4">
            <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <div>
                <label class="qs-label">Current Password</label>
                <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password" autocomplete="new-password" data-lpignore="true" placeholder="Enter current password" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">New Password</label>
                <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" autocomplete="new-password" data-lpignore="true" placeholder="Enter new password" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Confirm New Password</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" autocomplete="new-password" data-lpignore="true" placeholder="Re-enter new password" CssClass="qs-input"></asp:TextBox>
              </div>
            </div>

            <div class="pt-4 border-t border-slate-100 flex flex-wrap items-center justify-between gap-3">
              <asp:Label ID="lblPwdMsg" runat="server" CssClass="text-xs font-semibold text-teal-700"></asp:Label>
              <asp:Button ID="btnChangePassword" runat="server" Text="Update Password" OnClick="btnChangePassword_Click" CssClass="qs-btn qs-btn-primary py-2 px-5 text-xs" />
            </div>
          </div>
        </div>

      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      document.getElementById('bizSidebarContainer').innerHTML = UI.renderBusinessSidebar('profile', '../');

      // Prevent browser autofill from pre-populating password inputs on page load
      ['<%= txtCurrentPassword.ClientID %>', '<%= txtNewPassword.ClientID %>', '<%= txtConfirmPassword.ClientID %>'].forEach((id) => {
        const el = document.getElementById(id);
        if (!el) return;
        el.setAttribute('readonly', 'readonly');
        el.value = '';
        const unlock = () => el.removeAttribute('readonly');
        el.addEventListener('focus', unlock, { once: true });
        el.addEventListener('pointerdown', unlock, { once: true });
        setTimeout(() => { if (document.activeElement !== el) el.value = ''; }, 120);
      });
    });
  </script>
</body>
</html>
