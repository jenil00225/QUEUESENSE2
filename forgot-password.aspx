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
    <a href="index.aspx" class="flex items-center gap-2.5">
      <div class="w-8 h-8 rounded-lg bg-blue-600 text-white flex items-center justify-center">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
      </div>
      <span class="qs-heading font-bold text-lg text-slate-900">QueueSense</span>
    </a>

    <div>
      <h1 class="text-xl font-bold text-slate-900">Reset your password</h1>
      <p class="text-xs sm:text-sm text-slate-500 mt-1">
        Enter the email address associated with your Customer, Business, or Admin account. We will send a single-use reset link if the account exists.
      </p>
    </div>

    <asp:Panel ID="pnlResult" runat="server" Visible="false" CssClass="p-3.5 rounded-lg border border-blue-200 bg-blue-50 text-blue-900 text-xs leading-relaxed">
      <asp:Label ID="lblResult" runat="server"></asp:Label>
    </asp:Panel>

    <asp:Panel ID="pnlPickupNotice" runat="server" Visible="false" CssClass="p-3 rounded-lg border border-amber-200 bg-amber-50 text-amber-900 text-[11px] leading-relaxed">
      Development note: local email pickup mode is active (<code>App_Data/mail_pickup/</code>). Real Gmail SMTP delivery requires setting <code>QUEUESENSE_EMAIL</code>, <code>QUEUESENSE_APP_PASSWORD</code>, and <code>SmtpDeliveryMode=Network</code>.
    </asp:Panel>

    <form id="form1" runat="server" class="space-y-4">
      <div>
        <label for="txtEmail" class="qs-label">Registered Email Address</label>
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" required="required" autocomplete="email" placeholder="name@example.com" CssClass="qs-input"></asp:TextBox>
      </div>

      <asp:Button ID="btnSendReset" runat="server" Text="Send Password Reset Link" OnClick="btnSendReset_Click" CssClass="qs-btn qs-btn-primary w-full py-2.5 text-sm" />
    </form>

    <div class="pt-3 border-t border-slate-100 flex items-center justify-between text-xs text-slate-500">
      <a href="login.aspx" class="font-semibold text-blue-600 hover:underline">&larr; Back to Sign In</a>
      <a href="register.aspx" class="hover:text-slate-900">Create account</a>
    </div>
  </div>

</body>
</html>
