<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reviews.aspx.cs" Inherits="QueueSense.Business.Reviews" EnableEventValidation="false" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Customer Reviews — QueueSense Business</title>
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
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Customer Reviews</h1>
          <p class="text-xs text-slate-500 hidden sm:block">View ratings from visitors and respond to feedback</p>
        </div>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-7xl w-full mx-auto space-y-6">

        <!-- Reply Form -->
        <div class="qs-panel p-5 sm:p-6 space-y-4">
          <div class="border-b border-slate-100 pb-3">
            <h2 class="text-sm sm:text-base font-bold text-slate-900">Respond to Review</h2>
            <p class="text-xs text-slate-500 mt-0.5">Select Reply on any customer review below, choose a response, and click Update Reply.</p>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label class="qs-label">Business Name</label>
              <asp:TextBox ID="txtbnm" runat="server" ReadOnly="true" placeholder="Select a review below" CssClass="qs-input bg-slate-100 text-slate-500 cursor-not-allowed"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Customer Name</label>
              <asp:TextBox ID="txtunm" runat="server" ReadOnly="true" placeholder="Select a review below" CssClass="qs-input bg-slate-100 text-slate-500 cursor-not-allowed"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Rating</label>
              <asp:TextBox ID="txtrt" runat="server" ReadOnly="true" placeholder="-" CssClass="qs-input bg-slate-100 text-amber-600 font-bold cursor-not-allowed"></asp:TextBox>
            </div>
          </div>

          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="qs-label">Customer Comment</label>
              <asp:TextBox ID="txtcmt" runat="server" ReadOnly="true" placeholder="Select a review below" CssClass="qs-input bg-slate-100 text-slate-500 cursor-not-allowed"></asp:TextBox>
            </div>
            <div>
              <label class="qs-label">Business Reply</label>
              <asp:DropDownList ID="drprpl" runat="server" CssClass="qs-select">
                <asp:ListItem Value="Done">Done</asp:ListItem>
                <asp:ListItem Value="Thank you for your feedback!">Thank you for your feedback!</asp:ListItem>
                <asp:ListItem Value="We will improve our service.">We will improve our service.</asp:ListItem>
                <asp:ListItem Value="Pending">Pending</asp:ListItem>
              </asp:DropDownList>
            </div>
          </div>

          <div class="flex flex-wrap items-center gap-4 pt-1">
            <asp:Button ID="Button1" runat="server" Text="Update Reply" OnClick="Button1_Click" CssClass="qs-btn qs-btn-secondary text-xs px-5 py-2.5" />
            <asp:Label ID="lblMsg" runat="server" CssClass="text-xs font-semibold text-teal-700"></asp:Label>
          </div>
        </div>

        <!-- Reviews Table -->
        <div class="qs-panel overflow-hidden">
          <div class="px-5 py-4 border-b border-slate-200">
            <h3 class="text-sm font-bold text-slate-900">Customer Reviews</h3>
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

                <asp:TemplateField HeaderText="Business">
                  <ItemStyle CssClass="font-semibold text-slate-900" />
                  <ItemTemplate>
                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("BusinessName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer">
                  <ItemTemplate>
                    <asp:Label ID="Label3" runat="server" Text='<%# Eval("UserName") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Rating">
                  <ItemStyle CssClass="font-semibold text-amber-600 tabular-nums whitespace-nowrap" />
                  <ItemTemplate>
                    <span><%# Eval("Rating") %> ★</span>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Comment">
                  <ItemStyle CssClass="max-w-xs" />
                  <ItemTemplate>
                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("Comment") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Reply">
                  <ItemStyle CssClass="text-teal-700 font-medium max-w-xs" />
                  <ItemTemplate>
                    <asp:Label ID="Label5" runat="server" Text='<%# Eval("Reply") %>'></asp:Label>
                  </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Actions">
                  <HeaderStyle CssClass="text-right" />
                  <ItemStyle CssClass="text-right whitespace-nowrap space-x-1.5" />
                  <ItemTemplate>
                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' CssClass="qs-btn qs-btn-outline py-1 px-2.5 text-xs">Reply</asp:LinkButton>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 py-1 px-2.5 text-xs" OnClientClick="return confirm('Delete this review?');">Delete</asp:LinkButton>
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
      document.getElementById('bizSidebarContainer').innerHTML = UI.renderBusinessSidebar('reviews', '../');
    });
  </script>
</body>
</html>
