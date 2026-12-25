<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reports.aspx.cs" Inherits="QueueSense.Admin.Reports" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Reports & Export — QueueSense Admin</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <script>
    tailwind.config = {
      theme: {
        extend: {
          colors: {
            primary: { DEFAULT: '#2563EB', hover: '#1D4ED8', light: '#EFF6FF' },
            secondary: { DEFAULT: '#14B8A6', hover: '#0D9488', light: '#F0FDFA' }
          }
        }
      }
    }
  </script>
  <link rel="stylesheet" href="../assets/css/styles.css">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-950 text-slate-100 min-h-screen">
  <form id="form1" runat="server" class="flex min-h-screen w-full">
  <div id="adminSidebarContainer"></div>

  <div class="flex-1 flex flex-col min-h-screen overflow-y-auto">
    <header class="h-16 px-6 bg-slate-900 border-b border-slate-800 flex flex-col sm:flex-row sm:items-center justify-between gap-2 sticky top-0 z-30">
      <div>
        <h1 class="text-lg font-extrabold text-white">System Reports &amp; Export Engine</h1>
      </div>

      <div class="flex items-center gap-2">
        <asp:Button ID="btnExportCsv" runat="server" Text="Export CSV" OnClick="BtnExportCsv_Click" CssClass="qs-btn qs-btn-secondary py-1.5 px-3 text-xs font-bold shadow-md cursor-pointer" />
        <button type="button" onclick="window.print()" class="qs-btn qs-btn-outline py-1.5 px-3 text-xs bg-slate-800 text-slate-300 border-slate-700 cursor-pointer">
          &#128424;&#65039; Print View
        </button>
      </div>
    </header>

    <main class="p-6 sm:p-8 max-w-6xl w-full mx-auto space-y-8">
      
      <!-- Report Generator Filters Card -->
      <div class="bg-slate-900 p-6 sm:p-8 rounded-3xl border border-slate-800 shadow-xl space-y-4">
        <h3 class="font-bold text-base text-white">Select Dataset to Generate Audit Report</h3>

        <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <div>
            <label class="block text-xs font-bold uppercase text-slate-400 mb-1">Report Dataset</label>
            <asp:DropDownList ID="ddlReportType" runat="server" CssClass="w-full bg-slate-800 border border-slate-700 rounded-xl px-3 py-2 text-xs text-white">
              <asp:ListItem Value="businesses" Text="Connected Venues Directory (Business)"></asp:ListItem>
              <asp:ListItem Value="queues" Text="Queue Tokens &amp; Wait Logs (Queue)"></asp:ListItem>
              <asp:ListItem Value="crowd" Text="Live Crowd Occupancy Logs (Crowd)"></asp:ListItem>
              <asp:ListItem Value="users" Text="Registered Users (Register)"></asp:ListItem>
              <asp:ListItem Value="complaints" Text="Customer Complaints (Complaint)"></asp:ListItem>
              <asp:ListItem Value="reviews" Text="Customer Reviews (Review)"></asp:ListItem>
            </asp:DropDownList>
          </div>

          <div>
            <label class="block text-xs font-bold uppercase text-slate-400 mb-1">Status Filter (if applicable)</label>
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="w-full bg-slate-800 border border-slate-700 rounded-xl px-3 py-2 text-xs text-white">
              <asp:ListItem Value="ALL" Text="All Records"></asp:ListItem>
              <asp:ListItem Value="Active" Text="Active"></asp:ListItem>
              <asp:ListItem Value="Pending" Text="Pending"></asp:ListItem>
              <asp:ListItem Value="Waiting" Text="Waiting"></asp:ListItem>
              <asp:ListItem Value="Serving" Text="Serving"></asp:ListItem>
              <asp:ListItem Value="Completed" Text="Completed"></asp:ListItem>
              <asp:ListItem Value="Resolved" Text="Resolved"></asp:ListItem>
            </asp:DropDownList>
          </div>

          <div class="flex items-end">
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Report" OnClick="BtnGenerate_Click" CssClass="qs-btn qs-btn-primary w-full py-2.5 rounded-xl text-xs font-bold shadow-lg cursor-pointer" />
          </div>
        </div>
      </div>

      <!-- Generated Report Table Preview -->
      <div class="bg-slate-900 rounded-3xl border border-slate-800 shadow-xl overflow-hidden p-6 sm:p-8 space-y-4">
        <div class="flex items-center justify-between pb-3 border-b border-slate-800">
          <h3 class="font-bold text-base text-white">SQL Server Report Data Preview</h3>
          <asp:Label ID="lblReportInfo" runat="server" CssClass="text-xs text-teal-400 font-semibold"></asp:Label>
        </div>

        <div class="overflow-x-auto">
          <asp:GridView ID="GridViewReport" runat="server" AutoGenerateColumns="True" GridLines="None" EmptyDataText="No records found for the selected report &amp; filter." CssClass="w-full text-left text-xs sm:text-sm">
            <HeaderStyle CssClass="bg-slate-800/60 text-slate-400 uppercase text-[11px] font-bold tracking-wider" />
            <RowStyle CssClass="border-b border-slate-800 hover:bg-slate-800/50 transition-colors" />
          </asp:GridView>
        </div>
      </div>

    </main>
  </div>
  </form>

  <script src="../assets/js/components.js?v=6"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      document.getElementById('adminSidebarContainer').innerHTML = UI.renderAdminSidebar('reports', '../');
    });
  </script>
</body>
</html>
