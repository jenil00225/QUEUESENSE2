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
    <a href="index.aspx" class="flex items-center gap-2.5">
      <div class="w-8 h-8 rounded-lg bg-blue-600 text-white flex items-center justify-center">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
      </div>
      <span class="qs-heading font-bold text-lg text-slate-900">QueueSense</span>
    </a>

    <div>
      <h1 class="text-xl font-bold text-slate-900">Choose a new password</h1>
      <p class="text-xs sm:text-sm text-slate-500 mt-1">
        Use at least 8 characters with an uppercase letter, a lowercase letter, and a number.
      </p>
    </div>

    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="p-3.5 rounded-lg border border-rose-200 bg-rose-50 text-rose-900 text-xs leading-relaxed space-y-2">
      <asp:Label ID="lblError" runat="server" CssClass="block font-medium"></asp:Label>
      <a href="forgot-password.aspx" class="inline-block font-semibold text-blue-700 hover:underline">Request a new reset link &rarr;</a>
    </asp:Panel>

    <asp:Panel ID="pnlForm" runat="server" Visible="false">
      <form id="form1" runat="server" class="space-y-4">
        <asp:HiddenField ID="hfToken" runat="server" />

        <div>
          <label for="txtNewPassword" class="qs-label">New Password</label>
          <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" required="required" autocomplete="new-password" placeholder="Enter new password" CssClass="qs-input"></asp:TextBox>
        </div>

        <div>
          <label for="txtConfirmPassword" class="qs-label">Confirm New Password</label>
          <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" required="required" autocomplete="new-password" placeholder="Repeat new password" CssClass="qs-input"></asp:TextBox>
        </div>

        <asp:Button ID="btnReset" runat="server" Text="Update Password" OnClick="btnReset_Click" CssClass="qs-btn qs-btn-primary w-full py-2.5 text-sm" />
      </form>
    </asp:Panel>

    <div class="pt-3 border-t border-slate-100 text-xs text-slate-500">
      <a href="login.aspx" class="font-semibold text-blue-600 hover:underline">&larr; Back to Sign In</a>
    </div>
  </div>

</body>
</html>
