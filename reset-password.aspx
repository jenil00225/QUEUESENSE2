<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reset-password.aspx.cs" Inherits="QueueSense.ResetPassword" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Set New Password — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="assets/css/styles.css?v=2">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex items-center justify-center p-6">
  <div class="max-w-md w-full qs-panel p-8 space-y-6">
    <div>
      <h1 class="text-2xl font-bold text-slate-900">Set New Password</h1>
      <p class="text-xs text-slate-500 mt-1">Enter your new password below.</p>
    </div>
    <form id="form1" runat="server" class="space-y-4">
      <div>
        <label class="qs-label">New Password</label>
        <asp:TextBox ID="txtNewPass" runat="server" TextMode="Password" required="required" placeholder="Minimum 6 characters" CssClass="qs-input"></asp:TextBox>
      </div>
      <div>
        <label class="qs-label">Confirm Password</label>
        <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password" required="required" placeholder="Confirm new password" CssClass="qs-input"></asp:TextBox>
      </div>
      <asp:Button ID="btnReset" runat="server" Text="Update Password" OnClick="BtnReset_Click" CssClass="qs-btn qs-btn-primary w-full py-3 text-sm" />
      <asp:Label ID="lblMsg" runat="server" CssClass="block text-xs font-semibold text-slate-700"></asp:Label>
    </form>
    <p class="text-center text-xs text-slate-500">
      <a href="login.aspx" class="font-bold text-blue-600 hover:underline">Back to Sign In</a>
    </p>
  </div>
</body>
</html>
