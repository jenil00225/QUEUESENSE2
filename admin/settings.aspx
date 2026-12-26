<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="settings.aspx.cs" Inherits="QueueSense.Admin.Settings" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Platform Settings — QueueSense Admin</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="adminSidebarContainer"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Platform Settings &amp; CMS</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Manage queue defaults, crowd thresholds, and public page content</p>
        </div>
        <asp:Label ID="lblUpdated" runat="server" CssClass="text-xs text-slate-500 hidden md:block shrink-0"></asp:Label>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-5xl w-full mx-auto space-y-6">

        <!-- General Platform Configuration -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h3 class="font-bold text-sm sm:text-base text-slate-900">General Configuration</h3>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Platform Name</label>
              <asp:TextBox ID="txtPlatformName" runat="server" CssClass="qs-input" placeholder="QueueSense"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Support Email</label>
              <asp:TextBox ID="txtSupportEmail" runat="server" CssClass="qs-input" placeholder="admin@queuesense.io"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Queue Token Prefix</label>
              <asp:TextBox ID="txtTokenPrefix" runat="server" MaxLength="8" CssClass="qs-input qs-mono" placeholder="T-"></asp:TextBox>
            </div>
          </div>
        </div>

        <!-- Crowd Thresholds -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h3 class="font-bold text-sm sm:text-base text-slate-900">Crowd Status Thresholds (%)</h3>
            <p class="text-xs text-slate-500 mt-0.5">Controls how occupancy percentages map to Low, Moderate, and High crowd labels.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="qs-label">Moderate Starts At (%)</label>
              <asp:TextBox ID="txtLowMax" runat="server" TextMode="Number" CssClass="qs-input tabular-nums"></asp:TextBox>
              <p class="text-[11px] text-slate-500 mt-1">Below this percentage is labeled <span class="text-emerald-700 font-semibold">Low</span> (default: 50%)</p>
            </div>
            <div>
              <label class="qs-label">High Crowd Starts At (%)</label>
              <asp:TextBox ID="txtModMax" runat="server" TextMode="Number" CssClass="qs-input tabular-nums"></asp:TextBox>
              <p class="text-[11px] text-slate-500 mt-1">Between thresholds is <span class="text-amber-700 font-semibold">Moderate</span>; at or above is <span class="text-rose-700 font-semibold">High</span> (default: 80%)</p>
            </div>
          </div>
        </div>

        <!-- System Feature Controls -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <h3 class="font-bold text-sm sm:text-base text-slate-900">System Feature Toggles</h3>

          <div class="space-y-3 divide-y divide-slate-100">
            <div class="flex items-center justify-between pt-3 gap-4">
              <div>
                <h4 class="text-xs font-semibold text-slate-900">Automated Notifications</h4>
                <p class="text-xs text-slate-500">Send queue and complaint notifications across User, Business, and Admin portals</p>
              </div>
              <asp:CheckBox ID="chkAutoNotifs" runat="server" CssClass="w-4 h-4 accent-indigo-600 shrink-0" />
            </div>

            <div class="flex items-center justify-between pt-3 gap-4">
              <div>
                <h4 class="text-xs font-semibold text-slate-900">Allow New Registrations</h4>
                <p class="text-xs text-slate-500">Enable new visitor and business signups on register.aspx</p>
              </div>
              <asp:CheckBox ID="chkAllowReg" runat="server" CssClass="w-4 h-4 accent-indigo-600 shrink-0" />
            </div>
          </div>

          <asp:Label ID="lblMsg" runat="server" CssClass="block text-xs font-semibold text-emerald-700 pt-1"></asp:Label>

          <div class="pt-4 border-t border-slate-100 flex flex-wrap justify-between items-center gap-3">
            <asp:Button ID="btnResetDefaults" runat="server" Text="Reset to Defaults" OnClick="btnResetDefaults_Click" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 text-xs py-2 px-4" />
            <asp:Button ID="btnSaveSettings" runat="server" Text="Save Platform Settings" OnClick="btnSaveSettings_Click" CssClass="qs-btn qs-btn-indigo text-xs py-2 px-5" />
          </div>
        </div>

        <!-- Public About Us CMS Editor -->
        <div class="qs-panel p-5 sm:p-6 space-y-5">
          <div class="flex flex-wrap items-center justify-between gap-2 pb-3 border-b border-slate-100">
            <div>
              <h3 class="font-bold text-sm sm:text-base text-slate-900">Public "About Us" Page Content</h3>
              <p class="text-xs text-slate-500">Updates saved here appear immediately on <a href="../about.aspx" target="_blank" class="text-blue-600 font-semibold hover:underline">about.aspx</a>.</p>
            </div>
            <asp:Button ID="btnSaveAbout" runat="server" Text="Save About Page" OnClick="btnSaveAbout_Click" CssClass="qs-btn qs-btn-primary text-xs py-2 px-4" />
          </div>

          <asp:Label ID="lblAboutMsg" runat="server" CssClass="block text-xs font-semibold text-emerald-700"></asp:Label>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="qs-label">Header Badge</label>
              <asp:TextBox ID="txtAboutBadge" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Main Title</label>
              <asp:TextBox ID="txtAboutTitle" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div>
            <label class="qs-label">Main Description</label>
            <asp:TextBox ID="txtAboutDesc" runat="server" TextMode="MultiLine" Rows="2" CssClass="qs-input"></asp:TextBox>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200 space-y-2">
              <label class="qs-label text-blue-700">Pillar 1 Title</label>
              <asp:TextBox ID="txtP1Title" runat="server" CssClass="qs-input"></asp:TextBox>
              <label class="qs-label">Pillar 1 Description</label>
              <asp:TextBox ID="txtP1Desc" runat="server" TextMode="MultiLine" Rows="3" CssClass="qs-input"></asp:TextBox>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200 space-y-2">
              <label class="qs-label text-teal-700">Pillar 2 Title</label>
              <asp:TextBox ID="txtP2Title" runat="server" CssClass="qs-input"></asp:TextBox>
              <label class="qs-label">Pillar 2 Description</label>
              <asp:TextBox ID="txtP2Desc" runat="server" TextMode="MultiLine" Rows="3" CssClass="qs-input"></asp:TextBox>
            </div>
            <div class="p-4 rounded-lg bg-slate-50 border border-slate-200 space-y-2">
              <label class="qs-label text-indigo-700">Pillar 3 Title</label>
              <asp:TextBox ID="txtP3Title" runat="server" CssClass="qs-input"></asp:TextBox>
              <label class="qs-label">Pillar 3 Description</label>
              <asp:TextBox ID="txtP3Desc" runat="server" TextMode="MultiLine" Rows="3" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div class="grid grid-cols-2 sm:grid-cols-4 gap-4">
            <div>
              <label class="qs-label">Project Title</label>
              <asp:TextBox ID="txtProjTitle" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Project Guide</label>
              <asp:TextBox ID="txtProjGuide" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Department</label>
              <asp:TextBox ID="txtDepartment" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Technology Stack</label>
              <asp:TextBox ID="txtTechStack" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>
        </div>

        <!-- Public How It Works CMS Editor -->
        <div class="qs-panel p-5 sm:p-6 space-y-5">
          <div class="flex flex-wrap items-center justify-between gap-2 pb-3 border-b border-slate-100">
            <div>
              <h3 class="font-bold text-sm sm:text-base text-slate-900">Public "How It Works" Page &amp; Steps</h3>
              <p class="text-xs text-slate-500">Updates saved here appear immediately on <a href="../how-it-works.aspx" target="_blank" class="text-blue-600 font-semibold hover:underline">how-it-works.aspx</a>.</p>
            </div>
            <asp:Button ID="btnSaveHowHeader" runat="server" Text="Save Header &amp; CTA" OnClick="btnSaveHowHeader_Click" CssClass="qs-btn qs-btn-secondary text-xs py-2 px-4" />
          </div>

          <asp:Label ID="lblHowMsg" runat="server" CssClass="block text-xs font-semibold text-emerald-700"></asp:Label>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="qs-label">Hero Badge</label>
              <asp:TextBox ID="txtHowBadge" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Hero Title</label>
              <asp:TextBox ID="txtHowTitle" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div>
            <label class="qs-label">Hero Description</label>
            <asp:TextBox ID="txtHowDesc" runat="server" TextMode="MultiLine" Rows="2" CssClass="qs-input"></asp:TextBox>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="qs-label">Bottom CTA Title</label>
              <asp:TextBox ID="txtHowCtaTitle" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Bottom CTA Description</label>
              <asp:TextBox ID="txtHowCtaDesc" runat="server" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div class="pt-4 border-t border-slate-100 space-y-4">
            <h4 class="font-bold text-sm text-slate-900">Workflow Steps</h4>
            <div class="grid grid-cols-1 sm:grid-cols-4 gap-3">
              <div>
                <label class="qs-label">Step #</label>
                <asp:TextBox ID="txtStepNo" runat="server" TextMode="Number" CssClass="qs-input tabular-nums" placeholder="6"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Tag Label</label>
                <asp:TextBox ID="txtStepTag" runat="server" CssClass="qs-input" placeholder="Step 06 • Review"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Step Title</label>
                <asp:TextBox ID="txtStepTitle" runat="server" CssClass="qs-input" placeholder="Share Feedback"></asp:TextBox>
              </div>
              <div>
                <label class="qs-label">Badge Color</label>
                <asp:DropDownList ID="ddlStepColor" runat="server" CssClass="qs-select">
                  <asp:ListItem Value="blue" Text="Blue"></asp:ListItem>
                  <asp:ListItem Value="teal" Text="Teal"></asp:ListItem>
                  <asp:ListItem Value="amber" Text="Amber"></asp:ListItem>
                  <asp:ListItem Value="emerald" Text="Emerald"></asp:ListItem>
                  <asp:ListItem Value="purple" Text="Purple"></asp:ListItem>
                </asp:DropDownList>
              </div>
            </div>
            <div class="flex flex-col sm:flex-row gap-3 items-end">
              <div class="flex-1 w-full">
                <label class="qs-label">Step Description</label>
                <asp:TextBox ID="txtStepDesc" runat="server" CssClass="qs-input" placeholder="Describe what happens in this step..."></asp:TextBox>
              </div>
              <asp:Button ID="btnSaveStep" runat="server" Text="Add Step" OnClick="btnSaveStep_Click" CssClass="qs-btn qs-btn-primary text-xs py-2 px-5 shrink-0" />
            </div>

            <div class="overflow-x-auto border border-slate-200 rounded-lg">
              <asp:GridView ID="GridViewSteps" runat="server" AutoGenerateColumns="False" GridLines="None" OnRowCommand="GridViewSteps_RowCommand" CssClass="qs-table">
                <Columns>
                  <asp:BoundField DataField="StepNumber" HeaderText="#" ItemStyle-CssClass="font-bold text-blue-600 tabular-nums" />
                  <asp:BoundField DataField="TagText" HeaderText="Tag" ItemStyle-CssClass="text-slate-600" />
                  <asp:BoundField DataField="StepTitle" HeaderText="Title" ItemStyle-CssClass="font-semibold text-slate-900" />
                  <asp:BoundField DataField="StepDescription" HeaderText="Description" ItemStyle-CssClass="text-slate-600" />
                  <asp:TemplateField HeaderText="Action">
                    <HeaderStyle CssClass="text-right" />
                    <ItemStyle CssClass="text-right whitespace-nowrap space-x-2" />
                    <ItemTemplate>
                      <asp:LinkButton ID="lnkEditStep" runat="server" CommandName="cmd_edt_step" CommandArgument='<%# Eval("Id") %>' CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs">Edit</asp:LinkButton>
                      <asp:LinkButton ID="lnkDelStep" runat="server" CommandName="cmd_del_step" CommandArgument='<%# Eval("Id") %>' CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs">Delete</asp:LinkButton>
                    </ItemTemplate>
                  </asp:TemplateField>
                </Columns>
              </asp:GridView>
            </div>
          </div>
        </div>

        <!-- Activity & Security Audit Logs -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between gap-3">
            <div>
              <h3 class="text-sm sm:text-base font-bold text-slate-900">Recent Activity &amp; Security Audit Logs</h3>
              <p class="text-xs text-slate-500">Latest 100 security, authentication, approval, and administrative changes stored in dbo.AuditLogs</p>
            </div>
            <asp:Button ID="btnRefreshAudit" runat="server" Text="Refresh Logs" OnClick="btnRefreshAudit_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs shrink-0" />
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewAuditLogs" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:BoundField DataField="CreatedAt" HeaderText="Timestamp (UTC)" DataFormatString="{0:dd MMM HH:mm}" ItemStyle-CssClass="qs-mono text-xs text-slate-500 whitespace-nowrap" />
                <asp:BoundField DataField="ActorRole" HeaderText="Role" ItemStyle-CssClass="font-semibold text-xs text-indigo-700" />
                <asp:BoundField DataField="ActorEmail" HeaderText="Actor" ItemStyle-CssClass="text-xs text-slate-700" />
                <asp:BoundField DataField="Action" HeaderText="Action" ItemStyle-CssClass="qs-mono text-xs font-semibold text-slate-900" />
                <asp:BoundField DataField="TargetEntity" HeaderText="Entity" ItemStyle-CssClass="text-xs text-slate-600" />
                <asp:BoundField DataField="TargetId" HeaderText="Target" ItemStyle-CssClass="qs-mono text-xs text-slate-500" />
                <asp:BoundField DataField="Details" HeaderText="Details" ItemStyle-CssClass="text-xs text-slate-600 max-w-sm" />
              </Columns>
              <EmptyDataTemplate>
                <div class="py-8 text-center text-slate-500 text-xs">
                  No audit events recorded yet.
                </div>
              </EmptyDataTemplate>
            </asp:GridView>
          </div>
        </div>

      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      if (typeof UI !== 'undefined' && UI.renderAdminSidebar) {
        document.getElementById('adminSidebarContainer').innerHTML = UI.renderAdminSidebar('settings', '../');
      }
    });
  </script>
</body>
</html>
