<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="complaints.aspx.cs" Inherits="QueueSense.User.Complaints" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Support &amp; Complaints — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=JetBrains+Mono:wght@500;600&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" data-user="<%= Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "") %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Support &amp; Complaints</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Report skipped tokens, delays, or counter issues</p>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-6xl w-full mx-auto space-y-6">

        <!-- Submit Complaint -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Submit a Complaint</h2>
            <p class="text-xs text-slate-500 mt-0.5">Tickets are reviewed by administrators and visible to the selected business.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Venue / Business</label>
              <asp:DropDownList ID="drpbiz" runat="server" CssClass="qs-select"></asp:DropDownList>
            </div>
            <div>
              <label class="qs-label">Your Name / Email</label>
              <asp:TextBox ID="txtcmp" runat="server" placeholder="Enter your name" CssClass="qs-input"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Priority</label>
              <asp:DropDownList ID="drppri" runat="server" CssClass="qs-select">
                <asp:ListItem Value="High">High</asp:ListItem>
                <asp:ListItem Value="Medium" Selected="True">Medium</asp:ListItem>
                <asp:ListItem Value="Low">Low</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div>
            <label class="qs-label">Issue Description</label>
            <asp:TextBox ID="txtiss" runat="server" placeholder="Describe the queue delay, skipped token, or counter issue..." CssClass="qs-input"></asp:TextBox>
          </div>

          <div class="flex flex-wrap items-center gap-4 pt-1">
            <asp:Button ID="Button1" runat="server" Text="Submit Complaint" OnClick="Button1_Click" CssClass="qs-btn qs-btn-primary text-xs px-5 py-2.5" />
            <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold text-emerald-700"></asp:Label>
          </div>
        </div>

        <!-- Complaints List -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Your Submitted Complaints</h3>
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
                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("Venue") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Complainant">
                  <ItemTemplate>
                    <asp:Label ID="Label3" runat="server" Text='<%# Eval("Complainant") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Issue">
                  <ItemStyle CssClass="max-w-xs" />
                  <ItemTemplate>
                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("Issue") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Priority">
                  <ItemTemplate>
                    <span class='<%# Eval("Priority").ToString() == "High" ? "qs-badge badge-crowd-high" : "qs-badge badge-crowd-moderate" %>'>
                      <%# Eval("Priority") %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                  <ItemTemplate>
                    <span class='<%# Eval("Status").ToString() == "Resolved" ? "qs-badge badge-crowd-low" : "qs-badge bg-blue-50 text-blue-700 border border-blue-200" %>'>
                      <%# Eval("Status") %>
                    </span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1.5" />
                  <ItemTemplate>
                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs">Edit</asp:LinkButton>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs" OnClientClick="return confirm('Delete this complaint?');">Delete</asp:LinkButton>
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
      document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('complaints', '../');
    });
  </script>
</body>
</html>
