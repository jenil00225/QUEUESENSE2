<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="favorites.aspx.cs" Inherits="QueueSense.User.Favorites" %>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Saved Venues — QueueSense</title>
  <script src="https://cdn.tailwindcss.com"></script>
  <link rel="stylesheet" href="../assets/css/styles.css?v=2">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet">
</head>
<body class="bg-slate-50 text-slate-900 min-h-screen flex">

  <form id="form1" runat="server" class="flex flex-1 min-h-screen w-full">
    <div id="userSidebarContainer" data-user="<%= Session["name"] != null ? Session["name"].ToString() : (Session["unm"] != null ? Session["unm"].ToString() : "") %>"></div>

    <div class="flex-1 flex flex-col min-h-screen overflow-y-auto min-w-0">
      <header class="h-16 px-4 sm:px-6 bg-white border-b border-slate-200 flex items-center justify-between gap-3 sticky top-0 z-30">
        <div class="min-w-0">
          <h1 class="text-base sm:text-lg font-bold text-slate-900 truncate">Saved Venues</h1>
          <p class="text-xs text-slate-500 hidden sm:block">Quick access to your bookmarked businesses</p>
        </div>
        <a href="../explore.aspx" class="qs-btn qs-btn-primary text-xs px-3.5 py-2 shrink-0">
          Explore Venues
        </a>
      </header>

      <main class="p-4 sm:p-6 lg:p-8 max-w-6xl w-full mx-auto space-y-6">
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
          <asp:Repeater ID="rptFavorites" runat="server" OnItemCommand="rptFavorites_ItemCommand">
            <ItemTemplate>
              <div class="qs-card overflow-hidden flex flex-col">
                <div class="relative h-40 w-full overflow-hidden bg-slate-100 flex items-center justify-center border-b border-slate-100">
                  <%# Eval("Image") != DBNull.Value && Eval("Image").ToString() != ""
                      ? "<img src='../" + Eval("Image") + "' alt='" + Eval("BusinessName") + "' class='w-full h-full object-cover' />"
                      : "<span class='text-sm font-semibold text-slate-400 px-3 text-center'>" + HttpUtility.HtmlEncode(Eval("BusinessName").ToString()) + "</span>" %>
                  <div class="absolute top-3 left-3">
                    <span class="px-2.5 py-1 rounded-md text-xs font-semibold bg-white/95 text-slate-800 border border-slate-200/80"><%# Eval("Category") %></span>
                  </div>
                  <div class="absolute top-3 right-3">
                    <asp:LinkButton ID="btnRemove" runat="server" CommandName="cmd_remove" CommandArgument='<%# Eval("FavId") %>' CssClass="px-2.5 py-1 rounded-md text-xs font-semibold bg-white/95 hover:bg-rose-50 text-rose-700 border border-rose-200">
                      Remove
                    </asp:LinkButton>
                  </div>
                </div>
                <div class="p-5 flex-1 flex flex-col justify-between gap-4">
                  <div>
                    <h3 class="font-bold text-base text-slate-900"><%# Eval("BusinessName") %></h3>
                    <div class="mt-3 p-2.5 bg-slate-50 border border-slate-200/70 rounded-lg flex items-center justify-between text-xs">
                      <span class="text-slate-600">Capacity</span>
                      <span class="font-semibold text-slate-900 tabular-nums"><%# Eval("Capacity") %></span>
                    </div>
                  </div>
                  <div class="grid grid-cols-2 gap-2">
                    <a href='../business-details.aspx?id=<%# Eval("Id") %>' class="qs-btn qs-btn-outline text-xs py-2">View Detail</a>
                    <a href='my-queue.aspx?biz=<%# Server.UrlEncode(Eval("BusinessName").ToString()) %>' class="qs-btn qs-btn-primary text-xs py-2">Join Queue</a>
                  </div>
                </div>
              </div>
            </ItemTemplate>
          </asp:Repeater>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="qs-panel p-10 text-center space-y-3">
          <h3 class="text-sm font-bold text-slate-900">No saved venues yet</h3>
          <p class="text-xs text-slate-500 max-w-sm mx-auto">
            Browse Explore or Business Details and click Save to bookmark venues you visit frequently.
          </p>
          <a href="../explore.aspx" class="inline-flex qs-btn qs-btn-primary text-xs px-4 py-2">
            Browse Businesses
          </a>
        </asp:Panel>
      </main>
    </div>
  </form>

  <script src="../assets/js/components.js?v=11"></script>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      if (typeof UI !== 'undefined' && UI.renderUserSidebar) {
        document.getElementById('userSidebarContainer').innerHTML = UI.renderUserSidebar('favorites', '../');
      }
    });
  </script>
</body>
</html>
