<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="profile.aspx.cs" Inherits="QueueSense.User.Profile" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Account Settings — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" class="shrink-0" data-user="<%= HttpUtility.HtmlAttributeEncode(Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "")) %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Account Settings</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Manage your profile details and update your password securely</p>
        </div>
        <div class="flex items-center gap-2 shrink-0">
          <asp:Label ID="lblAccountStatus" runat="server" CssClass="px-2.5 py-1 rounded-md text-xs font-semibold bg-emerald-50 text-emerald-700 border border-emerald-200" Text="Active"></asp:Label>
          <asp:Label ID="lblDemoBadge" runat="server" Visible="false" CssClass="px-2.5 py-1 rounded-md text-xs font-semibold bg-amber-50 text-amber-800 border border-amber-200" Text="Demo Account"></asp:Label>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-3xl w-full mx-auto space-y-6">
        <!-- Personal Info Card -->
        <div class="qs-panel p-5 sm:p-6 space-y-5">
          <div class="border-b border-slate-100 pb-3">
            <h3 class="font-bold text-sm sm:text-base text-slate-900">Personal Information</h3>
            <p class="text-xs text-slate-500 mt-0.5">Passwords are never displayed. Use the Change Password card below to update your password.</p>
          </div>

          <div class="space-y-4">
            <div class="flex flex-col sm:flex-row sm:items-center gap-4 pb-2">
              <asp:Image ID="imgProfile" runat="server" Height="64px" Width="64px" CssClass="rounded-lg object-cover border border-slate-200 bg-slate-100 shrink-0" Visible="false" />
              <div class="flex-1">
                <label class="qs-label">Profile Photo (.png, .jpg, .webp, .gif — max 3 MB)</label>
                <asp:FileUpload ID="flpimg" runat="server" CssClass="qs-input py-1.5 text-xs" />
              </div>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label class="qs-label">Full Name</label>
                <asp:TextBox ID="txtnm" runat="server" placeholder="Enter full name" CssClass="qs-input"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Phone Number</label>
                <asp:TextBox ID="txtmbl" runat="server" placeholder="Enter phone number" CssClass="qs-input"></asp:TextBox>
              </div>
            </div>

            <div>
              <label class="qs-label">Email Address</label>
              <asp:TextBox ID="txteml" runat="server" TextMode="Email" placeholder="Enter email address" CssClass="qs-input"></asp:TextBox>
            </div>

            <div class="pt-4 border-t border-slate-100 flex flex-wrap items-center justify-between gap-3">
              <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold"></asp:Label>
              <asp:Button ID="Button1" runat="server" Text="Save Profile Changes" OnClick="Button1_Click" CssClass="qs-btn qs-btn-primary py-2 px-5 text-xs" />
            </div>
          </div>
        </div>

        <!-- Change Password Card -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h3 class="font-bold text-sm sm:text-base text-slate-900">Change Password</h3>
            <p class="text-xs text-slate-500 mt-0.5">Verify your current password before setting a new one (minimum 8 chars, upper, lower, digit).</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Current Password</label>
              <asp:TextBox ID="txtCurrentPass" runat="server" TextMode="Password" autocomplete="current-password" placeholder="Current password" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">New Password</label>
              <asp:TextBox ID="txtNewPass" runat="server" TextMode="Password" autocomplete="new-password" placeholder="New password" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Confirm New Password</label>
              <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password" autocomplete="new-password" placeholder="Confirm password" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div class="pt-3 border-t border-slate-100 flex flex-wrap items-center justify-between gap-3">
            <asp:Label ID="lblPassMsg" runat="server" CssClass="text-xs font-semibold"></asp:Label>
            <asp:Button ID="btnChangePass" runat="server" Text="Update Password" OnClick="btnChangePass_Click" CssClass="qs-btn qs-btn-outline py-2 px-5 text-xs" />
          </div>
        </div>
      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('profile', '../');
    });
  </script>
</body>
</html>
