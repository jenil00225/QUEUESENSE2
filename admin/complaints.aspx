<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="complaints.aspx.cs" Inherits="QueueSense.Admin.Complaints" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Reviews &amp; Complaints — QueueSense Admin</title>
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
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Reviews &amp; Complaints</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Moderate visitor complaints, review ratings, and export PDF reports</p>
        </div>
        <div class="flex flex-wrap items-center justify-end gap-2 shrink-0">
          <asp:Button ID="btnDownloadComplaintPdf" runat="server" Text="Complaints PDF" OnClick="btnDownloadComplaintPdf_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
          <asp:Button ID="btnDownloadReviewPdf" runat="server" Text="Reviews PDF" OnClick="btnDownloadReviewPdf_Click" CssClass="qs-btn qs-btn-outline py-1.5 px-3 text-xs" />
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">
        <asp:Label ID="lblReportMsg" runat="server" Visible="false" CssClass="block px-4 py-2.5 rounded-lg bg-amber-50 border border-amber-200 text-amber-800 text-xs font-medium"></asp:Label>
        <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="block p-3 rounded-lg text-xs font-medium border"></asp:Label>

        <!-- Manage Complaint Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Manage Complaint Ticket</h2>
            <p class="text-xs text-slate-500 mt-0.5">Log a ticket or click Edit below to update resolution status.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="qs-label">Venue / Business</label>
              <asp:TextBox ID="txtvn" runat="server" MaxLength="150" placeholder="Business name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Complainant</label>
              <asp:TextBox ID="txtcmp" runat="server" MaxLength="100" placeholder="Visitor name" CssClass="qs-input"></asp:TextBox>
            </div>
          </div>

          <div>
            <label class="qs-label">Issue Description</label>
            <asp:TextBox ID="txtiss" runat="server" MaxLength="500" placeholder="Describe the reported queue issue" CssClass="qs-input"></asp:TextBox>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="qs-label">Priority</label>
              <asp:DropDownList ID="ddlPriority" runat="server" CssClass="qs-select">
                <asp:ListItem Value="High">High</asp:ListItem>
                <asp:ListItem Value="Medium" Selected="True">Medium</asp:ListItem>
                <asp:ListItem Value="Low">Low</asp:ListItem>
              </asp:DropDownList>
            </div>
            <div>
              <label class="qs-label">Status</label>
              <asp:DropDownList ID="ddlStatus" runat="server" CssClass="qs-select">
                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                <asp:ListItem Value="Under Review">Under Review</asp:ListItem>
                <asp:ListItem Value="Resolved">Resolved</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div class="pt-1 flex flex-wrap items-center gap-2">
            <asp:Button ID="Button1" runat="server" Text="Save Ticket" OnClick="Button1_Click" CssClass="qs-btn qs-btn-indigo text-xs px-5 py-2.5" />
            <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" Visible="false" OnClick="btnCancelEdit_Click" CssClass="qs-btn qs-btn-outline text-xs px-4 py-2.5" />
          </div>
        </div>

        <!-- Complaints Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Submitted Complaints</h3>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="ID">
                  <ItemStyle CssClass="qs-mono text-slate-500" />
                  <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Venue">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("Venue")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Complainant">
                  <ItemTemplate>
                    <asp:Label ID="Label3" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("Complainant")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Issue">
                  <ItemStyle CssClass="max-w-xs" />
                  <ItemTemplate>
                    <asp:Label ID="Label4" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("Issue")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Priority">
                  <ItemTemplate>
                    <span class='<%# Eval("Priority").ToString() == "High" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate" %>'>
                      <%# QueueSense.app_security.SafeText(Eval("Priority")) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Resolved" ? "qs-badge badge-crowd-low" : "qs-badge bg-blue-50 text-blue-700 border border-blue-200" %>'>
                      <%# QueueSense.app_security.SafeText(Eval("Status")) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1.5" />
                  <ItemTemplate>
                    <asp:Button ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' Text="Edit" CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' Text="Delete" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs" OnClientClick="return confirm('Are you sure you want to delete this complaint ticket?');" />
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>
            </asp:GridView>
          </div>
        </div>

        <!-- Reviews Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">All Business Reviews</h3>
          </div>

          <div class="overflow-x-auto">
            <asp:GridView ID="GridViewReviews" runat="server" AutoGenerateColumns="False" OnRowCommand="GridViewReviews_RowCommand" GridLines="None" CssClass="qs-table">
              <Columns>
                <asp:TemplateField HeaderText="ID">
                  <ItemStyle CssClass="qs-mono text-slate-500" />
                  <ItemTemplate>
                    <asp:Label ID="lblRevId" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-teal-700" />
                  <ItemTemplate>
                    <asp:Label ID="lblRevBiz" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("BusinessName")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="User">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="lblRevUsr" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("UserName")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Rating">
                  <ItemStyle CssClass="font-semibold text-amber-600 tabular-nums" />
                  <ItemTemplate>
                    <asp:Label ID="lblRevRt" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("Rating")) %>'></asp:Label> ★
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Comment">
                  <ItemStyle CssClass="max-w-xs" />
                  <ItemTemplate>
                    <asp:Label ID="lblRevCmt" runat="server" Text='<%# QueueSense.app_security.SafeText(Eval("Comment")) %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Reply">
                  <ItemTemplate>
                    <span class="qs-badge bg-slate-100 text-slate-700 border border-slate-200">
                      <%# QueueSense.app_security.SafeText(Eval("Reply")) %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delete">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right" />
                  <ItemTemplate>
                    <asp:LinkButton ID="btnDeleteRev" runat="server" CommandName="cmd_dlt_rev" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('Delete this review?');" CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs">Delete</asp:LinkButton>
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
    document.addEventListener('DOMContentLoaded', () => {
      document.getElementById('adminSidebarContainer').innerHTML = UI.renderAdminSidebar('complaints', '../');
    });
  </script>
</body>
</html>
