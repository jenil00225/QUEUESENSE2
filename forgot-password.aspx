<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="forgot-password.aspx.cs" Inherits="QueueSense.ForgotPassword" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Forgot Password — QueueSense</title>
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
      <a href="login.aspx" class="text-xs font-medium text-slate-500 hover:text-slate-900">&larr; Back to sign in</a>
    </div>

    <div>
      <h1 class="text-xl font-bold text-slate-900">Reset your password</h1>
      <p class="text-xs sm:text-sm text-slate-500 mt-1">
        Enter the email address registered with your User, Business, or Admin account. We will send a single-use reset link valid for 30 minutes.
      </p>
    </div>

    <form id="form1" runat="server" class="space-y-4">
      <div>
        <label for="txtEmail" class="qs-label">Registered Email Address</label>
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" required="required" placeholder="name@company.com" CssClass="qs-input"></asp:TextBox>
      </div>

      <asp:Button ID="btnSendReset" runat="server" Text="Send Reset Link" OnClick="btnSendReset_Click" CssClass="qs-btn qs-btn-primary w-full py-2.5 text-sm" />

      <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="block p-3 rounded-lg text-xs font-medium border"></asp:Label>
    </form>
  </div>

</body>
</html>
