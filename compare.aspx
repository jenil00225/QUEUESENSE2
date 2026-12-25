<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="compare.aspx.cs" Inherits="QueueSense.Compare" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="HeadContent" runat="server">
  <title>Compare Businesses — QueueSense</title>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

  <form id="formCompare" runat="server">
    <asp:HiddenField ID="hfUserLat" runat="server" />
    <asp:HiddenField ID="hfUserLng" runat="server" />
    <asp:HiddenField ID="hfGeoStatus" runat="server" Value="pending" />
    <asp:HiddenField ID="hfCompareActive" runat="server" Value="0" />

    <main class="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-8 space-y-8">

      <!-- Header -->
      <div class="flex flex-col lg:flex-row lg:items-end justify-between gap-4">
        <div>
          <p class="text-xs font-semibold uppercase tracking-wider text-blue-600 mb-1">Venue Comparison</p>
          <h1 class="text-2xl sm:text-3xl font-bold text-slate-900">Compare Businesses Side by Side</h1>
          <p class="text-xs sm:text-sm text-slate-500 mt-1">
            Select 2 or 3 active businesses below to compare waiting time, distance, crowd level, and customer ratings.
          </p>
        </div>

        <!-- Category Filter & Location Status -->
        <div class="flex flex-wrap items-center gap-3">
          <div class="flex items-center gap-2">
            <label for="<%= ddlCategory.ClientID %>" class="text-xs font-semibold text-slate-700">Category:</label>
            <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"
              CssClass="bg-white border border-slate-300 rounded-lg px-3 py-1.5 text-xs font-semibold text-slate-800 focus:outline-none focus:border-blue-500 shadow-sm"></asp:DropDownList>
          </div>

          <button type="button" id="btnDetectLocation" onclick="requestUserLocation(true)"
            class="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg border border-slate-300 bg-white hover:bg-slate-50 text-xs font-semibold text-slate-700 shadow-sm transition-colors">
            <svg class="w-3.5 h-3.5 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" />
            </svg>
            <span id="geoBtnLabel">Detect Location</span>
          </button>
        </div>
      </div>

      <!-- Geolocation Status Banner (Non-blocking) -->
      <div id="geoStatusBar" class="bg-white border border-slate-200 rounded-xl px-4 py-3 flex flex-col sm:flex-row sm:items-center justify-between gap-2 text-xs">
        <div class="flex items-center gap-2 text-slate-600">
          <span id="geoStatusDot" class="w-2 h-2 rounded-full bg-amber-400 shrink-0"></span>
          <span id="geoStatusText">Requesting browser location to calculate distances in km (optional)...</span>
        </div>
        <span class="text-[11px] text-slate-400">Location permission is optional — all queue metrics still work without it.</span>
      </div>

      <!-- Selection Control Bar -->
      <div id="selectionSection" class="bg-white rounded-xl border border-slate-200 shadow-sm p-4 sm:p-5 space-y-4">
        <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-3 border-b border-slate-100">
          <div class="flex flex-wrap items-center gap-3">
            <h2 class="font-bold text-base text-slate-900">1. Select Businesses (Min 2, Max 3)</h2>
            <span id="selectedCountBadge" class="px-2.5 py-1 rounded-full text-xs font-bold bg-blue-50 text-blue-700 border border-blue-200">
              Selected: 0 / 3
            </span>
          </div>

          <div class="flex flex-wrap items-center gap-2">
            <asp:Button ID="btnClearSelection" runat="server" Text="Clear Selection" OnClick="btnClearSelection_Click"
              OnClientClick="clearAllSelectionsClient(); return true;"
              CssClass="qs-btn qs-btn-outline text-xs px-3.5 py-2 rounded-lg font-semibold cursor-pointer" />
            <asp:Button ID="btnCompareSelected" runat="server" Text="Compare Selected" OnClick="btnCompareSelected_Click"
              OnClientClick="return validateBeforeCompare();"
              CssClass="qs-btn qs-btn-primary text-xs px-4 py-2 rounded-lg font-semibold cursor-pointer shadow-sm" />
          </div>
        </div>

        <!-- Client & Server Validation Message -->
        <div id="clientSelectionAlert" class="hidden rounded-lg px-4 py-2.5 text-xs font-semibold bg-amber-50 text-amber-800 border border-amber-200"></div>
        <asp:Panel ID="pnlServerMsg" runat="server" Visible="false" CssClass="rounded-lg px-4 py-2.5 text-xs font-semibold bg-rose-50 text-rose-700 border border-rose-200">
          <asp:Label ID="lblSelectionMsg" runat="server"></asp:Label>
        </asp:Panel>

        <!-- Business Selection Cards -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          <asp:Repeater ID="rptBusinessCards" runat="server">
            <ItemTemplate>
              <div class='<%# Convert.ToBoolean(Eval("IsSelected")) ? "biz-select-card rounded-xl border-2 border-blue-600 ring-2 ring-blue-100 bg-blue-50/30 p-4 transition-all flex flex-col justify-between gap-4" : "biz-select-card rounded-xl border border-slate-200 bg-white hover:border-blue-300 p-4 transition-all flex flex-col justify-between gap-4" %>'>
                <div class="space-y-3">
                  <div class="flex items-start justify-between gap-3">
                    <div>
                      <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-md text-[11px] font-semibold bg-slate-100 text-slate-700 mb-1.5">
                        <span><%# Eval("CatIcon") %></span> <%# Server.HtmlEncode(Eval("Category").ToString()) %>
                      </span>
                      <h3 class="font-bold text-base text-slate-900 leading-snug"><%# Server.HtmlEncode(Eval("BusinessName").ToString()) %></h3>
                      <p class="text-[11px] text-slate-500 mt-0.5 line-clamp-1"><%# Server.HtmlEncode(Eval("Address").ToString()) %></p>
                    </div>

                    <label class="inline-flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg border border-slate-200 bg-white cursor-pointer hover:bg-slate-50 shrink-0 select-none">
                      <asp:HiddenField ID="hfCardBizId" runat="server" Value='<%# Eval("Id") %>' />
                      <asp:CheckBox ID="chkSelect" runat="server" Checked='<%# Convert.ToBoolean(Eval("IsSelected")) %>'
                        CssClass="biz-select-chk w-4 h-4 accent-blue-600 cursor-pointer" />
                      <span class="text-xs font-semibold text-slate-700">Select</span>
                    </label>
                  </div>

                  <div class="grid grid-cols-3 gap-2 pt-2 border-t border-slate-100 text-center">
                    <div class="bg-slate-50 rounded-lg p-2">
                      <span class="block text-[10px] font-bold uppercase text-slate-400">Waiting</span>
                      <span class="text-xs font-bold text-blue-700 whitespace-nowrap"><%# Eval("WaitingCount") %> people</span>
                    </div>
                    <div class="bg-slate-50 rounded-lg p-2">
                      <span class="block text-[10px] font-bold uppercase text-slate-400">Crowd</span>
                      <span class='<%# GetCrowdBadgeCss(Eval("CrowdStatus").ToString()) %>'><%# Server.HtmlEncode(Eval("CrowdStatus").ToString()) %></span>
                    </div>
                    <div class="bg-slate-50 rounded-lg p-2">
                      <span class="block text-[10px] font-bold uppercase text-slate-400">Rating</span>
                      <span class="text-xs font-bold text-amber-600 whitespace-nowrap"><%# Server.HtmlEncode(Eval("RatingShort").ToString()) %></span>
                    </div>
                  </div>
                </div>

                <div class="flex items-center justify-between text-[11px] text-slate-500 pt-2 border-t border-slate-100">
                  <span>Capacity: <strong class="text-slate-800"><%# Server.HtmlEncode(Eval("Capacity").ToString()) %></strong></span>
                  <span><%# Server.HtmlEncode(Eval("OpenTime").ToString()) %> – <%# Server.HtmlEncode(Eval("CloseTime").ToString()) %></span>
                </div>
              </div>
            </ItemTemplate>
          </asp:Repeater>
        </div>

        <asp:Panel ID="pnlNoBusinesses" runat="server" Visible="false" CssClass="py-10 text-center text-slate-500 text-xs">
          No active businesses found in this category.
        </asp:Panel>
      </div>

      <!-- SIDE-BY-SIDE COMPARISON & RECOMMENDATION (Shown after Compare Selected) -->
      <asp:Panel ID="pnlComparison" runat="server" Visible="false" CssClass="space-y-6">
        <div id="comparisonSection"></div>

        <!-- Best Business Recommendation Card -->
        <div class="bg-slate-900 text-white p-5 sm:p-6 rounded-xl border border-slate-800 shadow-sm">
          <div class="flex flex-col md:flex-row md:items-center justify-between gap-6">
            <div class="space-y-2">
              <div class="flex items-center gap-2 text-teal-400 font-bold text-xs uppercase tracking-wider">
                <span class="w-2 h-2 rounded-full bg-teal-400"></span> Best Business Recommendation
              </div>
              <h2 class="text-xl sm:text-2xl font-bold text-white">
                <asp:Label ID="lblRecBizName" runat="server"></asp:Label>
              </h2>
              <p class="text-xs sm:text-sm text-slate-300 max-w-3xl leading-relaxed">
                <asp:Label ID="lblRecReason" runat="server"></asp:Label>
              </p>
            </div>
            <div class="flex flex-wrap items-center gap-3 shrink-0">
              <asp:HyperLink ID="lnkRecProfile" runat="server" CssClass="qs-btn qs-btn-outline bg-white text-slate-900 text-xs px-4 py-2 rounded-lg font-semibold" Text="View Profile"></asp:HyperLink>
              <asp:HyperLink ID="lnkRecToken" runat="server" CssClass="qs-btn qs-btn-primary text-xs px-4 py-2 rounded-lg font-semibold" Text="Get Digital Token"></asp:HyperLink>
            </div>
          </div>
        </div>

        <!-- Side-by-Side Comparison Matrix -->
        <div class="bg-white rounded-xl border border-slate-200 shadow-sm overflow-hidden">
          <div class="p-4 sm:p-5 border-b border-slate-100 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div>
              <h3 class="font-bold text-base text-slate-900">2. Side-by-Side Comparison</h3>
              <p class="text-xs text-slate-500">Best values in each category are highlighted in green</p>
            </div>
            <div class="flex flex-wrap items-center gap-2">
              <button type="button" onclick="scrollToSelectionCards()" class="qs-btn qs-btn-outline text-xs px-3 py-1.5 rounded-lg font-semibold">
                Change Selected Businesses
              </button>
              <asp:Button ID="btnClearFromTable" runat="server" Text="Clear Selection" OnClick="btnClearSelection_Click"
                OnClientClick="clearAllSelectionsClient(); return true;"
                CssClass="qs-btn bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-200 text-xs px-3 py-1.5 rounded-lg font-semibold cursor-pointer" />
            </div>
          </div>

          <div class="overflow-x-auto">
            <asp:Literal ID="litComparisonTable" runat="server"></asp:Literal>
          </div>
        </div>
      </asp:Panel>

    </main>
  </form>

</asp:Content>

<asp:Content ContentPlaceHolderID="ScriptContent" runat="server">
  <script>
    const hfLatId = '<%= hfUserLat.ClientID %>';
    const hfLngId = '<%= hfUserLng.ClientID %>';
    const hfGeoStatusId = '<%= hfGeoStatus.ClientID %>';
    const hfCompareActiveId = '<%= hfCompareActive.ClientID %>';
    const btnCompareId = '<%= btnCompareSelected.ClientID %>';

    document.addEventListener('DOMContentLoaded', () => {
      getAllCheckboxes().forEach(chk => {
        chk.addEventListener('change', () => handleCardCheckbox(chk));
      });
      updateSelectedUI();
      initGeolocationStatus();

      const hfActive = document.getElementById(hfCompareActiveId);
      if (hfActive && hfActive.value === '1') {
        const target = document.getElementById('comparisonSection');
        if (target) {
          target.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
      }
    });

    function getAllCheckboxes() {
      return Array.from(document.querySelectorAll('.biz-select-chk input[type="checkbox"], input.biz-select-chk[type="checkbox"]'));
    }

    function handleCardCheckbox(el) {
      const checkboxes = getAllCheckboxes();
      const checked = checkboxes.filter(c => c.checked);

      if (checked.length > 3) {
        el.checked = false;
        showClientAlert('Maximum 3 businesses can be selected for comparison.');
      } else {
        hideClientAlert();
      }

      updateSelectedUI();
    }

    function updateSelectedUI() {
      const checkboxes = getAllCheckboxes();
      const checkedCount = checkboxes.filter(c => c.checked).length;

      const badge = document.getElementById('selectedCountBadge');
      if (badge) {
        badge.textContent = 'Selected: ' + checkedCount + ' / 3';
        if (checkedCount >= 2 && checkedCount <= 3) {
          badge.className = 'px-2.5 py-1 rounded-full text-xs font-bold bg-emerald-50 text-emerald-700 border border-emerald-200';
        } else {
          badge.className = 'px-2.5 py-1 rounded-full text-xs font-bold bg-blue-50 text-blue-700 border border-blue-200';
        }
      }

      checkboxes.forEach(chk => {
        const card = chk.closest('.biz-select-card');
        if (!card) return;
        if (chk.checked) {
          card.className = 'biz-select-card rounded-xl border-2 border-blue-600 ring-2 ring-blue-100 bg-blue-50/30 p-4 transition-all flex flex-col justify-between gap-4';
        } else {
          card.className = 'biz-select-card rounded-xl border border-slate-200 bg-white hover:border-blue-300 p-4 transition-all flex flex-col justify-between gap-4';
        }
      });
    }

    function validateBeforeCompare() {
      const checkboxes = getAllCheckboxes();
      const checkedCount = checkboxes.filter(c => c.checked).length;
      if (checkedCount < 2) {
        showClientAlert('Please select at least 2 businesses to compare.');
        return false;
      }
      if (checkedCount > 3) {
        showClientAlert('Please select at most 3 businesses to compare.');
        return false;
      }
      hideClientAlert();
      return true;
    }

    function clearAllSelectionsClient() {
      getAllCheckboxes().forEach(chk => { chk.checked = false; });
      hideClientAlert();
      updateSelectedUI();
    }

    function showClientAlert(msg) {
      const alertBox = document.getElementById('clientSelectionAlert');
      if (alertBox) {
        alertBox.textContent = msg;
        alertBox.classList.remove('hidden');
      }
    }

    function hideClientAlert() {
      const alertBox = document.getElementById('clientSelectionAlert');
      if (alertBox) {
        alertBox.textContent = '';
        alertBox.classList.add('hidden');
      }
    }

    function scrollToSelectionCards() {
      const sec = document.getElementById('selectionSection');
      if (sec) {
        sec.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }
    }

    function initGeolocationStatus() {
      const latVal = (document.getElementById(hfLatId) || {}).value || '';
      const lngVal = (document.getElementById(hfLngId) || {}).value || '';
      const statusVal = (document.getElementById(hfGeoStatusId) || {}).value || 'pending';

      if (latVal !== '' && lngVal !== '' && statusVal === 'ok') {
        setGeoBanner('emerald', 'Your location is active (' + parseFloat(latVal).toFixed(3) + ', ' + parseFloat(lngVal).toFixed(3) + ') — distances will appear in km.');
      } else if (statusVal === 'denied') {
        setGeoBanner('amber', 'Location permission denied — distance unavailable. Queue & rating comparison still works.');
      } else if (statusVal === 'timeout') {
        setGeoBanner('amber', 'Location request timed out — click "Detect Location" to try again.');
      } else if (statusVal === 'unavailable') {
        setGeoBanner('amber', 'Location unavailable — distance will not be shown, but queue comparison works normally.');
      } else if (statusVal === 'unsupported') {
        setGeoBanner('amber', 'Browser Geolocation is not supported — distance cannot be calculated.');
      } else {
        requestUserLocation(false);
      }
    }

    function requestUserLocation(isManualRetry) {
      const statusEl = document.getElementById(hfGeoStatusId);
      const latEl = document.getElementById(hfLatId);
      const lngEl = document.getElementById(hfLngId);

      if (!navigator.geolocation) {
        if (statusEl) statusEl.value = 'unsupported';
        setGeoBanner('amber', 'Browser Geolocation is not supported — distance cannot be calculated.');
        return;
      }

      setGeoBanner('amber', 'Detecting your current location for distance calculation...');

      navigator.geolocation.getCurrentPosition(
        function (pos) {
          if (latEl) latEl.value = pos.coords.latitude.toFixed(6);
          if (lngEl) lngEl.value = pos.coords.longitude.toFixed(6);
          if (statusEl) statusEl.value = 'ok';
          setGeoBanner('emerald', 'Location detected (' + pos.coords.latitude.toFixed(3) + ', ' + pos.coords.longitude.toFixed(3) + ') — distances are calculated in km.');

          const hfActive = document.getElementById(hfCompareActiveId);
          if (isManualRetry && hfActive && hfActive.value === '1') {
            const checkedCount = getAllCheckboxes().filter(c => c.checked).length;
            if (checkedCount >= 2 && checkedCount <= 3) {
              const btn = document.getElementById(btnCompareId);
              if (btn) btn.click();
            }
          }
        },
        function (err) {
          let code = 'unavailable';
          let msg = 'Location unavailable — distance will not be shown, but queue comparison works normally.';
          if (err && err.code === 1) {
            code = 'denied';
            msg = 'Location permission denied — distance unavailable. Queue & rating comparison still works.';
          } else if (err && err.code === 3) {
            code = 'timeout';
            msg = 'Location request timed out — click "Detect Location" to try again.';
          }
          if (latEl) latEl.value = '';
          if (lngEl) lngEl.value = '';
          if (statusEl) statusEl.value = code;
          setGeoBanner('amber', msg);
        },
        { enableHighAccuracy: true, timeout: 8000, maximumAge: 60000 }
      );
    }

    function setGeoBanner(color, message) {
      const dot = document.getElementById('geoStatusDot');
      const txt = document.getElementById('geoStatusText');
      if (dot) {
        dot.className = 'w-2 h-2 rounded-full shrink-0 ' + (color === 'emerald' ? 'bg-emerald-500' : 'bg-amber-400');
      }
      if (txt) {
        txt.textContent = message;
      }
    }
  </script>
</asp:Content>
