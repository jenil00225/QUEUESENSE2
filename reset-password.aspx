<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reset-password.aspx.cs" Inherits="QueueSense.ResetPassword" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Set New Password — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex items-center justify-center p-6">

  <div class="max-w-md w-full qs-panel p-6 sm:p-8 space-y-6">
    <div class="flex items-center justify-between">
      <a href="index.aspx" class="flex items-center gap-2">
        <div class="w-8 h-8 rounded-lg bg-blue-600 text-white flex items-center justify-center">
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
        </div>
        <span class="qs-heading font-bold text-lg text-slate-900">QueueSense</span>
      </a>
      <a href="login.aspx" class="text-xs font-medium text-slate-500 hover:text-slate-900">Sign In &rarr;</a>
    </div>

    <div>
      <h1 class="text-xl font-bold text-slate-900">Create a new password</h1>
      <p class="text-xs sm:text-sm text-slate-500 mt-1">
        Choose a strong password (minimum 6 characters).
      </p>
    </div>

    <form id="form1" runat="server" class="space-y-4">
      <asp:Label ID="lblStatus" runat="server" Visible="false" CssClass="block p-3 rounded-lg text-xs font-medium border"></asp:Label>

      <asp:Panel ID="pnlResetForm" runat="server" CssClass="space-y-4">
        <div>
          <label for="txtNewPass" class="qs-label">New Password</label>
          <asp:TextBox ID="txtNewPass" runat="server" TextMode="Password" required="required" placeholder="Enter new password" CssClass="qs-input"></asp:TextBox>
        </div>

        <div>
          <label for="txtConfirmPass" class="qs-label">Confirm Password</label>
          <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password" required="required" placeholder="Re-enter new password" CssClass="qs-input"></asp:TextBox>
        </div>

        <asp:Button ID="btnUpdatePassword" runat="server" Text="Update Password" OnClick="btnUpdatePassword_Click" CssClass="qs-btn qs-btn-primary w-full py-2.5 text-sm" />
      </asp:Panel>

      <asp:Panel ID="pnlBackToLogin" runat="server" Visible="false" CssClass="pt-2">
        <a href="login.aspx" class="qs-btn qs-btn-outline w-full text-center py-2 text-xs">Return to Sign In</a>
      </asp:Panel>
    </form>
  </div>

</body>
</html>
