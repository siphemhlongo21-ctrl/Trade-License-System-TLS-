/* tls-sidebar.js - sidebar hide/show for all screen sizes 
   State classes live on <html>:
     desktop (>=992px): open by default; html.tls-sidebar-collapsed hides it (remembered).
     phone/tablet (<992px): closed by default; html.tls-sidebar-open shows it.
   The saved desktop state is applied before first paint by a small script in the
   <head> of _Layout.cshtml, so paging through records never makes the sidebar flicker.
   CSS for all states lives in Content/tls-responsive.css. */
(function () {
    'use strict';

    var BREAKPOINT = 992;
    var STORE_KEY = 'tls.sidebar.collapsed';
    var TOGGLE_SELECTOR = '.pmd-sidebar-toggle, .tls-sidebar-toggle';
    var root = document.documentElement;

    var PANEL_ICON = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" ' +
                     'stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' +
                     '<rect x="3" y="4" width="18" height="16" rx="3"></rect>' +
                     '<line x1="9" y1="4" x2="9" y2="20"></line></svg>';

    var LOGOUT_ICON = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" ' +
                      'stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' +
                      '<path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path>' +
                      '<polyline points="16 17 21 12 16 7"></polyline>' +
                      '<line x1="21" y1="12" x2="9" y2="12"></line></svg>';

    var mq = window.matchMedia ? window.matchMedia('(max-width: ' + (BREAKPOINT - 1) + 'px)') : null;

    function isMobile() {
        return mq ? mq.matches : window.innerWidth < BREAKPOINT;
    }

    function isOpen() {
        return isMobile()
            ? root.classList.contains('tls-sidebar-open')
            : !root.classList.contains('tls-sidebar-collapsed');
    }

    function remember(collapsed) {
        try { window.localStorage.setItem(STORE_KEY, collapsed ? '1' : '0'); } catch (e) { /* storage may be blocked */ }
    }

    function recall() {
        try { return window.localStorage.getItem(STORE_KEY) === '1'; } catch (e) { return false; }
    }

    function syncAria() {
        var toggles = document.querySelectorAll(TOGGLE_SELECTOR);
        for (var i = 0; i < toggles.length; i++) {
            toggles[i].setAttribute('aria-expanded', isOpen() ? 'true' : 'false');
            toggles[i].setAttribute('aria-controls', 'basicSidebar');
        }
    }

    function setOpen(open) {
        if (isMobile()) {
            if (open) { root.classList.add('tls-sidebar-open'); }
            else { root.classList.remove('tls-sidebar-open'); }
        } else {
            if (open) { root.classList.remove('tls-sidebar-collapsed'); }
            else { root.classList.add('tls-sidebar-collapsed'); }
            remember(!open);
        }
        syncAria();
    }

    function decorate() {
        // panel icon on the header button
        var toggles = document.querySelectorAll('.pmd-sidebar-toggle');
        for (var i = 0; i < toggles.length; i++) {
            toggles[i].innerHTML = PANEL_ICON;
            toggles[i].setAttribute('title', 'Show or hide sidebar');
            toggles[i].setAttribute('aria-label', 'Show or hide sidebar');
        }

        var side = document.getElementById('basicSidebar');
        if (!side) { return; }

        // close button inside the sidebar (shown on phones and tablets)
        if (!side.querySelector('.tls-sidebar-close')) {
            var btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'tls-sidebar-toggle tls-sidebar-close';
            btn.setAttribute('title', 'Hide sidebar');
            btn.setAttribute('aria-label', 'Hide sidebar');
            btn.innerHTML = PANEL_ICON;
            side.insertBefore(btn, side.firstChild);
        }

        // logout in the header, top right (mirror of the sidebar toggle); only if the page has the logout form
        var nav = document.querySelector('nav.pmd-navbar');
        if (nav && document.getElementById('logoutForm') && !nav.querySelector('.tls-header-logout')) {
            if (window.getComputedStyle(nav).position === 'static') { nav.style.position = 'relative'; }
            var out = document.createElement('a');
            out.href = '#';
            out.className = 'tls-logout tls-header-logout';
            out.setAttribute('title', 'Log out');
            out.setAttribute('aria-label', 'Log out');
            out.innerHTML = LOGOUT_ICON + '<span>Logout</span>';
            nav.appendChild(out);
        }
    }

    function init() {
        decorate();

        // fallback for layouts without the early <head> script
        if (!isMobile() && recall()) {
            root.classList.add('tls-sidebar-collapsed');
        }

        document.addEventListener('click', function (e) {
            var t = e.target;
            if (!t || !t.closest) { return; }

            if (t.closest('.tls-logout')) {
                e.preventDefault();
                var form = document.getElementById('logoutForm');
                if (form) { form.submit(); }
                return;
            }

            if (t.closest(TOGGLE_SELECTOR)) {
                e.preventDefault();
                setOpen(!isOpen());
                return;
            }

            if (!isMobile()) { return; }

            if (t.closest('.pmd-sidebar-overlay')) {
                setOpen(false);
                return;
            }

            var link = t.closest('#basicSidebar a[href]');
            if (link && !link.classList.contains('menu-toggle')) {
                var href = link.getAttribute('href') || '';
                if (href.charAt(0) !== '#' && href.indexOf('javascript') !== 0) {
                    setOpen(false);
                }
            }
        });

        document.addEventListener('keydown', function (e) {
            if ((e.key === 'Escape' || e.keyCode === 27) && isMobile() && isOpen()) {
                setOpen(false);
            }
        });

        function onBreakpointChange() {
            if (isMobile()) {
                root.classList.remove('tls-sidebar-open');
            } else if (recall()) {
                root.classList.add('tls-sidebar-collapsed');
            } else {
                root.classList.remove('tls-sidebar-collapsed');
            }
            syncAria();
        }
        if (mq) {
            if (mq.addEventListener) { mq.addEventListener('change', onBreakpointChange); }
            else if (mq.addListener) { mq.addListener(onBreakpointChange); }
        } else {
            window.addEventListener('resize', onBreakpointChange);
        }

        syncAria();

        // allow the slide animation only after the first paint
        window.requestAnimationFrame(function () {
            window.requestAnimationFrame(function () { root.classList.add('tls-ready'); });
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();