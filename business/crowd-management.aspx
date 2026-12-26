<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="crowd-management.aspx.cs" Inherits="QueueSense.Business.CrowdManagement" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Crowd &amp; Capacity — QueueSense Business</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex-1 flex min-h-screen w-full">
    <div id="bizSidebarContainer" class="shrink-0" data-user="<%= Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "") %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Crowd &amp; Capacity</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Update hall occupancy so visitors see accurate crowd status before booking</p>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <!-- Crowd Update Card -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Update Hall Occupancy</h2>
            <p class="text-xs text-slate-500 mt-0.5">Current occupancy for <strong class="text-slate-800"><%= HttpUtility.HtmlEncode(Session["name"] != null ? Session["name"].ToString() : "Business") %></strong> auto-updates whenever tokens are booked, served, completed, or cancelled.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Current Occupancy (Auto)</label>
              <asp:TextBox ID="txtocc" runat="server" ReadOnly="true" placeholder="Auto-calculated" CssClass="qs-input tabular-nums bg-slate-50 text-slate-600 cursor-not-allowed"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Max Capacity</label>
              <asp:TextBox ID="txtcap" runat="server" placeholder="e.g. 50" CssClass="qs-input tabular-nums"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Calculated Crowd Level</label>
              <div id="autoCrowdPreview" class="w-full bg-slate-50 border border-slate-200 rounded-lg px-3 py-2 text-xs text-slate-500 flex items-center justify-between">
                <span>Live preview</span>
                <span id="autoCrowdBadge" class="qs-badge bg-slate-200 text-slate-700">—</span>
              </div>
            </div>
          </div>

          <div class="pt-1 flex flex-wrap items-center justify-between gap-3">
            <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold"></asp:Label>
            <asp:Button ID="Button1" runat="server" Text="Broadcast Crowd Status" OnClick="Button1_Click" CssClass="qs-btn qs-btn-secondary text-xs px-5 py-2.5" />
          </div>
        </div>

        <!-- Crowd Records Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Occupancy History</h3>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="#">
                  <ItemStyle CssClass="qs-mono text-slate-500" />
                  <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("BusinessName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Occupancy / Capacity">
                  <ItemStyle CssClass="font-medium text-slate-800 tabular-nums" />
                  <ItemTemplate>
                    <span><%# Eval("CurrentOccupancy") %> / <%# Eval("MaxCapacity") %></span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Crowd Level">
                  <ItemTemplate>
                    <span class='<%# Eval("CrowdLevel").ToString() == "Low" ? "qs-badge badge-crowd-low" : (Eval("CrowdLevel").ToString() == "High" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate") %>'>
                      <%# Eval("CrowdLevel") %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Updated">
                  <ItemStyle CssClass="text-slate-500 tabular-nums" />
                  <ItemTemplate>
                    <asp:Label ID="Label5" runat="server" Text='<%# Eval("UpdatedTime") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1.5" />
                  <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs" OnClientClick="return confirm('Delete this crowd record?');" />
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
            </asp:GridView>
          </div>
        </div>

      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    function updateCrowdPreview() {
      const occEl = document.getElementById('<%= txtocc.ClientID %>');
      const capEl = document.getElementById('<%= txtcap.ClientID %>');
      const badge = document.getElementById('autoCrowdBadge');
      if (!occEl || !capEl || !badge) return;

      const occ = parseInt(occEl.value, 10);
      const cap = parseInt(capEl.value, 10);
      if (isNaN(occ) || isNaN(cap) || cap <= 0) {
        badge.textContent = '—';
        badge.className = 'qs-badge bg-slate-200 text-slate-700';
        return;
      }

      const pct = (Math.max(0, occ) * 100) / cap;
      if (pct >= 80) {
        badge.textContent = 'High';
        badge.className = 'qs-badge badge-crowd-high';
      } else if (pct >= 50) {
        badge.textContent = 'Moderate';
        badge.className = 'qs-badge badge-crowd-moderate';
      } else {
        badge.textContent = 'Low';
        badge.className = 'qs-badge badge-crowd-low';
      }
    }

    document.addEventListener('DOMContentLoaded', () => {
      document.getElementById('bizSidebarContainer').innerHTML = UI.renderBusinessSidebar('crowd', '../');
      const occEl = document.getElementById('<%= txtocc.ClientID %>');
      const capEl = document.getElementById('<%= txtcap.ClientID %>');
      if (occEl) occEl.addEventListener('input', updateCrowdPreview);
      if (capEl) capEl.addEventListener('input', updateCrowdPreview);
      updateCrowdPreview();
    });
  </script>
</body>
</html>
