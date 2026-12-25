/**
 * QueueSense — Global Application Shell Initializer
 */

document.addEventListener('DOMContentLoaded', () => {
  const navPlaceholder = document.getElementById('navbar-placeholder');
  if (navPlaceholder && typeof UI !== 'undefined') {
    const active = navPlaceholder.dataset.active || '';
    const root = navPlaceholder.dataset.root || '';
    const user = navPlaceholder.dataset.user || '';
    const role = navPlaceholder.dataset.role || 'user';
    navPlaceholder.innerHTML = UI.renderNavbar(active, root, user, role);
  }

  const footerPlaceholder = document.getElementById('footer-placeholder');
  if (footerPlaceholder && typeof UI !== 'undefined') {
    const root = footerPlaceholder.dataset.root || '';
    footerPlaceholder.innerHTML = UI.renderFooter(root);
  }

  // Mobile navbar menu toggle
  document.addEventListener('click', (e) => {
    if (e.target.closest('#mobileMenuToggle')) {
      const menu = document.getElementById('mobileMenu');
      if (menu) menu.classList.toggle('hidden');
    }
  });
});
