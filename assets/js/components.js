/**
 * QueueSense — Shared Navigation Shell & UI Components
 */

const UI = {
  _esc(val) {
    return String(val == null ? '' : val)
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;')
      .replace(/'/g, '&#39;');
  },

  // --- GLOBAL PUBLIC NAVBAR ---
  renderNavbar(activePage = '', rootPrefix = '', loggedInUser = '', userRole = 'user') {
    const safeUser = UI._esc(loggedInUser);
    const safeInitial = UI._esc(loggedInUser ? loggedInUser.charAt(0).toUpperCase() : '');
    const dashboardHref = userRole === 'admin'
      ? `${rootPrefix}admin/dashboard.aspx`
      : (userRole === 'business' ? `${rootPrefix}business/dashboard.aspx` : `${rootPrefix}user/dashboard.aspx`);

    const navLinks = [
      { id: 'home', label: 'Home', href: `${rootPrefix}index.aspx` },
      { id: 'explore', label: 'Explore', href: `${rootPrefix}explore.aspx` },
      { id: 'compare', label: 'Compare', href: `${rootPrefix}compare.aspx` },
      { id: 'how-it-works', label: 'How It Works', href: `${rootPrefix}how-it-works.aspx` },
      { id: 'about', label: 'About', href: `${rootPrefix}about.aspx` }
    ];

    return `
      <header class="sticky top-0 z-50 glass-nav">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div class="flex items-center justify-between h-16">
            <!-- Brand Logo -->
            <a href="${rootPrefix}index.aspx" class="flex items-center gap-2.5 shrink-0">
              <div class="w-8 h-8 rounded-lg bg-blue-600 flex items-center justify-center text-white">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" />
                </svg>
              </div>
              <span class="qs-heading font-bold text-lg tracking-tight text-slate-900">QueueSense</span>
            </a>

            <!-- Desktop Navigation -->
            <nav class="hidden md:flex items-center gap-1" aria-label="Primary Navigation">
              ${navLinks.map(link => `
                <a href="${link.href}" class="px-3 py-1.5 rounded-lg text-[13px] transition-colors ${activePage === link.id ? 'text-blue-600 bg-blue-50 font-semibold' : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100/80 font-medium'}">${link.label}</a>
              `).join('')}
            </nav>

            <!-- Action Controls -->
            <div class="flex items-center gap-2">
              ${loggedInUser ? `
                <a href="${dashboardHref}" class="hidden sm:inline-flex items-center gap-2 px-3 py-1.5 rounded-lg bg-slate-100 border border-slate-200 text-slate-800 text-xs font-semibold hover:bg-slate-200/70 transition-colors">
                  <span class="w-5 h-5 rounded-md bg-blue-600 text-white flex items-center justify-center font-bold text-[10px]">
                    ${safeInitial}
                  </span>
                  <span class="max-w-[130px] truncate">${safeUser}</span>
                </a>
                <a href="${rootPrefix}login.aspx?action=logout" class="qs-btn qs-btn-outline py-1.5 px-3 text-xs text-rose-600 border-slate-200 hover:bg-rose-50 hover:border-rose-200">Sign Out</a>
              ` : `
                <a href="${rootPrefix}login.aspx" class="hidden sm:inline-flex qs-btn qs-btn-outline py-1.5 px-3.5 text-xs">Sign In</a>
                <a href="${rootPrefix}register.aspx" class="qs-btn qs-btn-primary py-1.5 px-3.5 text-xs">Get Started</a>
              `}

              <button type="button" id="mobileMenuToggle" aria-label="Toggle Menu" class="md:hidden p-2 rounded-lg text-slate-600 hover:bg-slate-100">
                <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" />
                </svg>
              </button>
            </div>
          </div>

          <!-- Mobile Navigation Drawer -->
          <div id="mobileMenu" class="hidden md:hidden pb-4 pt-2 border-t border-slate-200">
            <div class="flex flex-col space-y-1">
              ${navLinks.map(link => `
                <a href="${link.href}" class="px-3 py-2 rounded-lg text-sm ${activePage === link.id ? 'bg-blue-50 text-blue-600 font-semibold' : 'text-slate-700 hover:bg-slate-100 font-medium'}">${link.label}</a>
              `).join('')}
              <div class="pt-3 mt-1 border-t border-slate-100 flex flex-col gap-2">
                ${loggedInUser ? `
                  <a href="${dashboardHref}" class="qs-btn qs-btn-outline py-2 text-xs">Open Dashboard (${safeUser})</a>
                  <a href="${rootPrefix}login.aspx?action=logout" class="qs-btn qs-btn-outline py-2 text-xs text-rose-600">Sign Out</a>
                ` : `
                  <a href="${rootPrefix}login.aspx" class="qs-btn qs-btn-outline py-2 text-xs">Sign In</a>
                  <a href="${rootPrefix}register.aspx" class="qs-btn qs-btn-primary py-2 text-xs">Create Account</a>
                `}
              </div>
            </div>
          </div>
        </div>
      </header>
    `;
  },

  // --- SHARED RESPONSIVE WORKSPACE SIDEBAR ---
  _renderPortalSidebar({ roleLabel, displayName, accentClass, activeItem, navItems, rootPrefix }) {
    const safeName = UI._esc(displayName);
    const safeRole = UI._esc(roleLabel);
    const safeInitial = UI._esc(displayName ? displayName.charAt(0).toUpperCase() : '?');
    return `
      <div id="qsSidebarBackdrop" onclick="UI.closeSidebar()" class="fixed inset-0 bg-slate-950/50 z-40 hidden lg:hidden"></div>
      <aside id="qsSidebarRail" class="fixed inset-y-0 left-0 z-50 w-64 bg-slate-900 text-slate-200 border-r border-slate-800 flex flex-col shrink-0 h-screen -translate-x-full lg:translate-x-0 lg:sticky lg:top-0 transition-transform duration-200 ease-out">
        <!-- Brand Header -->
        <div class="h-16 px-5 border-b border-slate-800 flex items-center justify-between shrink-0">
          <a href="${rootPrefix}index.aspx" class="flex items-center gap-2.5">
            <div class="w-8 h-8 rounded-lg ${accentClass} flex items-center justify-center text-white">
              <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
            </div>
            <div>
              <span class="qs-heading font-bold text-base tracking-tight text-white block leading-none">QueueSense</span>
              <span class="text-[11px] text-slate-400 font-medium block mt-0.5">${safeRole}</span>
            </div>
          </a>
          <button type="button" onclick="UI.closeSidebar()" aria-label="Close sidebar" class="lg:hidden p-1.5 rounded-lg text-slate-400 hover:text-white hover:bg-slate-800">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
          </button>
        </div>

        <!-- Account Summary -->
        <div class="px-4 py-3 mx-3 mt-3 bg-slate-800/60 border border-slate-800 rounded-lg flex items-center gap-3 shrink-0">
          <div class="w-8 h-8 rounded-lg ${accentClass} text-white flex items-center justify-center font-bold text-xs shrink-0">
            ${safeInitial}
          </div>
          <div class="min-w-0">
            <p class="text-[13px] font-semibold text-white truncate">${safeName}</p>
            <p class="text-[11px] text-slate-400 truncate">${safeRole}</p>
          </div>
        </div>

        <!-- Navigation Links -->
        <nav class="flex-1 px-3 py-3 space-y-0.5 overflow-y-auto" aria-label="${roleLabel} Navigation">
          ${navItems.map(item => `
            <a href="${item.href}" class="flex items-center gap-3 px-3 py-2 rounded-lg text-[13px] transition-colors ${activeItem === item.id ? `${accentClass} text-white font-semibold` : 'text-slate-300 hover:text-white hover:bg-slate-800/80 font-medium'}">
              <svg class="w-4 h-4 shrink-0 ${activeItem === item.id ? 'text-white' : 'text-slate-400'}" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="${item.icon}" />
              </svg>
              <span class="truncate">${item.name}</span>
            </a>
          `).join('')}
        </nav>

        <!-- Footer Links -->
        <div class="p-3 border-t border-slate-800 space-y-1 shrink-0">
          <a href="${rootPrefix}index.aspx" class="flex items-center gap-2.5 px-3 py-2 text-xs font-medium text-slate-400 hover:text-white hover:bg-slate-800/70 rounded-lg transition-colors">
            <svg class="w-4 h-4 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" /></svg>
            Public Website
          </a>
          <a href="${rootPrefix}login.aspx?action=logout" class="flex items-center gap-2.5 px-3 py-2 text-xs font-medium text-rose-400 hover:text-rose-300 hover:bg-rose-950/40 rounded-lg transition-colors">
            <svg class="w-4 h-4 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" /></svg>
            Sign Out
          </a>
        </div>
      </aside>
    `;
  },

  toggleSidebar() {
    const rail = document.getElementById('qsSidebarRail');
    const backdrop = document.getElementById('qsSidebarBackdrop');
    if (!rail) return;
    const isClosed = rail.classList.contains('-translate-x-full');
    if (isClosed) {
      rail.classList.remove('-translate-x-full');
      if (backdrop) backdrop.classList.remove('hidden');
    } else {
      rail.classList.add('-translate-x-full');
      if (backdrop) backdrop.classList.add('hidden');
    }
  },

  closeSidebar() {
    const rail = document.getElementById('qsSidebarRail');
    const backdrop = document.getElementById('qsSidebarBackdrop');
    if (rail) rail.classList.add('-translate-x-full');
    if (backdrop) backdrop.classList.add('hidden');
  },

  injectMobileSidebarTrigger() {
    const header = document.querySelector('header');
    const rail = document.getElementById('qsSidebarRail');
    if (!header || !rail || document.getElementById('qsMobileSidebarBtn')) return;

    const btn = document.createElement('button');
    btn.id = 'qsMobileSidebarBtn';
    btn.type = 'button';
    btn.setAttribute('aria-label', 'Open navigation');
    btn.className = 'lg:hidden p-2 mr-2 rounded-lg border border-slate-200 bg-white text-slate-700 hover:bg-slate-50 shrink-0';
    btn.innerHTML = '<svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" /></svg>';
    btn.addEventListener('click', () => UI.toggleSidebar());

    const firstChild = header.firstElementChild;
    if (firstChild) {
      const wrapper = document.createElement('div');
      wrapper.className = 'flex items-center min-w-0';
      header.insertBefore(wrapper, firstChild);
      wrapper.appendChild(btn);
      wrapper.appendChild(firstChild);
    } else {
      header.prepend(btn);
    }
  },

  // --- USER DASHBOARD SIDEBAR ---
  renderUserSidebar(activeItem = 'overview', rootPrefix = '../') {
    const sidebarEl = document.getElementById('userSidebarContainer');
    const sessionUser = (sidebarEl && sidebarEl.dataset.user) ? sidebarEl.dataset.user : '';
    const displayName = sessionUser || 'Member Account';
    const navItems = [
      { id: 'overview', name: 'Dashboard', href: `${rootPrefix}user/dashboard.aspx`, icon: 'M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6' },
      { id: 'my-queue', name: 'Book & Track Queue', href: `${rootPrefix}user/my-queue.aspx`, icon: 'M15 5v2m0 4v2m0 4v2M5 5a2 2 0 00-2 2v3a2 2 0 110 4v3a2 2 0 002 2h14a2 2 0 002-2v-3a2 2 0 110-4V7a2 2 0 00-2-2H5z' },
      { id: 'favorites', name: 'Saved Venues', href: `${rootPrefix}user/favorites.aspx`, icon: 'M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z' },
      { id: 'history', name: 'Visit History', href: `${rootPrefix}user/history.aspx`, icon: 'M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z' },
      { id: 'notifications', name: 'Notifications', href: `${rootPrefix}user/notifications.aspx`, icon: 'M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9' },
      { id: 'complaints', name: 'Support & Complaints', href: `${rootPrefix}user/complaints.aspx`, icon: 'M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z' },
      { id: 'reviews', name: 'Reviews', href: `${rootPrefix}user/reviews.aspx`, icon: 'M11.049 2.927c.3-.921 1.603-.921 1.902 0l1.519 4.674a1 1 0 00.95.69h4.915c.969 0 1.371 1.24.588 1.81l-3.976 2.888a1 1 0 00-.363 1.118l1.518 4.674c.3.922-.755 1.688-1.538 1.118l-3.976-2.888a1 1 0 00-1.176 0l-3.976 2.888c-.783.57-1.838-.197-1.538-1.118l1.518-4.674a1 1 0 00-.363-1.118l-3.976-2.888c-.784-.57-.38-1.81.588-1.81h4.914a1 1 0 00.951-.69l1.519-4.674z' },
      { id: 'profile', name: 'Account Settings', href: `${rootPrefix}user/profile.aspx`, icon: 'M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z' }
    ];

    setTimeout(() => UI.injectMobileSidebarTrigger(), 0);
    return UI._renderPortalSidebar({
      roleLabel: 'Citizen Portal',
      displayName,
      accentClass: 'bg-blue-600',
      activeItem,
      navItems,
      rootPrefix
    });
  },

  // --- BUSINESS OPERATOR SIDEBAR ---
  renderBusinessSidebar(activeItem = 'overview', rootPrefix = '../') {
    const bizSidebarEl = document.getElementById('bizSidebarContainer');
    const sessionBiz = (bizSidebarEl && bizSidebarEl.dataset.user) ? bizSidebarEl.dataset.user : '';
    const bizDisplayName = sessionBiz || 'Business Workspace';
    const navItems = [
      { id: 'overview', name: 'Overview', href: `${rootPrefix}business/dashboard.aspx`, icon: 'M4 5a1 1 0 011-1h14a1 1 0 011 1v2a1 1 0 01-1 1H5a1 1 0 01-1-1V5zM4 13a1 1 0 011-1h6a1 1 0 011 1v6a1 1 0 01-1 1H5a1 1 0 01-1-1v-6zM16 13a1 1 0 011-1h2a1 1 0 011 1v6a1 1 0 01-1 1h-2a1 1 0 01-1-1v-6z' },
      { id: 'queue', name: 'Queue Desk', href: `${rootPrefix}business/queue-management.aspx`, icon: 'M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2' },
      { id: 'crowd', name: 'Crowd & Capacity', href: `${rootPrefix}business/crowd-management.aspx`, icon: 'M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z' },
      { id: 'services', name: 'Services & Counters', href: `${rootPrefix}business/services-counters.aspx`, icon: 'M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10' },
      { id: 'analytics', name: 'Analytics', href: `${rootPrefix}business/analytics.aspx`, icon: 'M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z' },
      { id: 'reviews', name: 'Customer Reviews', href: `${rootPrefix}business/reviews.aspx`, icon: 'M11.049 2.927c.3-.921 1.603-.921 1.902 0l1.519 4.674a1 1 0 00.95.69h4.915c.969 0 1.371 1.24.588 1.81l-3.976 2.888a1 1 0 00-.363 1.118l1.518 4.674c.3.922-.755 1.688-1.538 1.118l-3.976-2.888a1 1 0 00-1.176 0l-3.976 2.888c-.783.57-1.838-.197-1.538-1.118l1.518-4.674a1 1 0 00-.363-1.118l-3.976-2.888c-.784-.57-.38-1.81.588-1.81h4.914a1 1 0 00.951-.69l1.519-4.674z' },
      { id: 'profile', name: 'Business Profile', href: `${rootPrefix}business/profile.aspx`, icon: 'M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4' }
    ];

    setTimeout(() => UI.injectMobileSidebarTrigger(), 0);
    return UI._renderPortalSidebar({
      roleLabel: 'Operations Console',
      displayName: bizDisplayName,
      accentClass: 'bg-teal-600',
      activeItem,
      navItems,
      rootPrefix
    });
  },

  // --- ADMIN SIDEBAR ---
  renderAdminSidebar(activeItem = 'overview', rootPrefix = '../') {
    const navItems = [
      { id: 'overview', name: 'Overview', href: `${rootPrefix}admin/dashboard.aspx`, icon: 'M4 6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2H6a2 2 0 01-2-2V6zM14 6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2V6zM4 16a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2H6a2 2 0 01-2-2v-2zM14 16a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2v-2z' },
      { id: 'users', name: 'Users Directory', href: `${rootPrefix}admin/users.aspx`, icon: 'M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z' },
      { id: 'businesses', name: 'Businesses', href: `${rootPrefix}admin/businesses.aspx`, icon: 'M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4' },
      { id: 'categories', name: 'Categories', href: `${rootPrefix}admin/categories.aspx`, icon: 'M7 7h.01M7 3h5c.512 0 1.024.195 1.414.586l7 7a2 2 0 010 2.828l-7 7a2 2 0 01-2.828 0l-7-7A1.994 1.994 0 013 12V7a4 4 0 014-4z' },
      { id: 'monitoring', name: 'Queue Monitor', href: `${rootPrefix}admin/queue-monitoring.aspx`, icon: 'M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z' },
      { id: 'complaints', name: 'Reviews & Complaints', href: `${rootPrefix}admin/complaints.aspx`, icon: 'M18.364 5.636l-3.536 3.536m0 5.656l3.536 3.536M9.172 9.172L5.636 5.636m3.536 9.192l-3.536 3.536M21 12a9 9 0 11-18 0 9 9 0 0118 0zm-5 0a4 4 0 11-8 0 4 4 0 018 0z' },
      { id: 'settings', name: 'Platform Settings', href: `${rootPrefix}admin/settings.aspx`, icon: 'M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z' }
    ];

    setTimeout(() => UI.injectMobileSidebarTrigger(), 0);
    return UI._renderPortalSidebar({
      roleLabel: 'Platform Admin',
      displayName: 'Superadmin',
      accentClass: 'bg-indigo-600',
      activeItem,
      navItems,
      rootPrefix
    });
  },

  // --- FOOTER ---
  renderFooter(rootPrefix = '') {
    return `
      <footer class="bg-slate-900 text-slate-400 pt-12 pb-10 border-t border-slate-800">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-8 pb-10 border-b border-slate-800">
            <!-- Brand Column -->
            <div class="lg:col-span-2 space-y-3">
              <a href="${rootPrefix}index.aspx" class="flex items-center gap-2.5">
                <div class="w-8 h-8 rounded-lg bg-blue-600 flex items-center justify-center text-white">
                  <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
                </div>
                <span class="qs-heading font-bold text-lg tracking-tight text-white">QueueSense</span>
              </a>
              <p class="text-[13px] text-slate-400 max-w-md leading-relaxed">
                QueueSense helps clinics, service centers, banks, and local businesses manage customer queues, counter throughput, and real-time wait transparency.
              </p>
            </div>

            <!-- Explore -->
            <div>
              <h4 class="text-white font-semibold text-xs uppercase tracking-wider mb-3">Platform</h4>
              <ul class="space-y-2 text-[13px]">
                <li><a href="${rootPrefix}explore.aspx" class="hover:text-white transition-colors">Explore Venues</a></li>
                <li><a href="${rootPrefix}compare.aspx" class="hover:text-white transition-colors">Compare Queues</a></li>
                <li><a href="${rootPrefix}how-it-works.aspx" class="hover:text-white transition-colors">How It Works</a></li>
                <li><a href="${rootPrefix}about.aspx" class="hover:text-white transition-colors">About QueueSense</a></li>
              </ul>
            </div>

            <!-- Portals -->
            <div>
              <h4 class="text-white font-semibold text-xs uppercase tracking-wider mb-3">Access</h4>
              <ul class="space-y-2 text-[13px]">
                <li><a href="${rootPrefix}login.aspx" class="hover:text-white transition-colors">Sign In</a></li>
                <li><a href="${rootPrefix}register.aspx" class="hover:text-white transition-colors">Create Account</a></li>
                <li><a href="${rootPrefix}user/dashboard.aspx" class="hover:text-white transition-colors">Citizen Portal</a></li>
                <li><a href="${rootPrefix}business/dashboard.aspx" class="hover:text-white transition-colors">Business Operations</a></li>
              </ul>
            </div>
          </div>

          <div class="pt-6 flex flex-col sm:flex-row items-center justify-between gap-3 text-xs text-slate-500">
            <p>&copy; 2026 QueueSense. All rights reserved.</p>
            <div class="flex items-center gap-5">
              <a href="${rootPrefix}how-it-works.aspx" class="hover:text-slate-300 transition-colors">Workflow</a>
              <a href="${rootPrefix}about.aspx" class="hover:text-slate-300 transition-colors">About</a>
              <a href="${rootPrefix}compare.aspx" class="hover:text-slate-300 transition-colors">Compare</a>
            </div>
          </div>
        </div>
      </footer>
    `;
  },

  // --- TOAST NOTIFICATION HELPER ---
  showToast(title, message, type = 'info') {
    let container = document.getElementById('toast-container');
    if (!container) {
      container = document.createElement('div');
      container.id = 'toast-container';
      document.body.appendChild(container);
    }

    const toast = document.createElement('div');
    toast.className = `qs-toast toast-${type}`;

    let iconSvg = '<svg class="w-4 h-4 text-blue-600 shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>';
    if (type === 'success') {
      iconSvg = '<svg class="w-4 h-4 text-emerald-600 shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>';
    } else if (type === 'warning') {
      iconSvg = '<svg class="w-4 h-4 text-amber-600 shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" /></svg>';
    } else if (type === 'danger') {
      iconSvg = '<svg class="w-4 h-4 text-rose-600 shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" /></svg>';
    }

    toast.innerHTML = `
      ${iconSvg}
      <div class="flex-1 min-w-0">
        <h5 class="text-[13px] font-semibold text-slate-900">${title}</h5>
        <p class="text-xs text-slate-600 mt-0.5">${message}</p>
      </div>
      <button type="button" onclick="this.parentElement.remove()" class="text-slate-400 hover:text-slate-600">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
      </button>
    `;

    container.appendChild(toast);

    setTimeout(() => {
      if (toast.parentElement) {
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(-6px)';
        setTimeout(() => toast.remove(), 200);
      }
    }, 4000);
  }
};
