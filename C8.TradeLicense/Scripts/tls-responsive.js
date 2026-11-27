/* tls-responsive.js - wrap wide tables so they scroll inside their own box 
   Skips tables already in .table-responsive / .dataTables_wrapper / .tls-table-wrap,
   nested tables, and any table with class tls-no-wrap. */
(function () {
    'use strict';

    var SKIP = '.table-responsive, .tls-table-wrap, .dataTables_wrapper, .dataTables_scroll';

    function wrap(table) {
        if (!table.closest || table.classList.contains('tls-no-wrap')) { return; }
        if (table.closest(SKIP)) { return; }
        var parent = table.parentNode;
        if (!parent || (parent.closest && parent.closest('table'))) { return; }
        var box = document.createElement('div');
        box.className = 'tls-table-wrap';
        parent.insertBefore(box, table);
        box.appendChild(table);
    }

    function run() {
        var tables = document.querySelectorAll('#content table');
        for (var i = 0; i < tables.length; i++) { wrap(tables[i]); }
    }

    function init() {
        run();
        var content = document.getElementById('content');
        if (content && window.MutationObserver) {
            var queued = false;
            new MutationObserver(function () {
                if (queued) { return; }
                queued = true;
                window.requestAnimationFrame(function () { queued = false; run(); });
            }).observe(content, { childList: true, subtree: true });
        }
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();

/* tls-stack - label cells so tables can show as cards on phones 
   Skips nested tables, DataTables, tables with class tls-no-wrap, and tables with fewer than 4 columns. */
(function () {
    'use strict';

    function text(el) { return (el.textContent || '').replace(/\s+/g, ' ').trim(); }

    function allTh(row) {
        var c = row.children;
        if (!c.length) { return false; }
        for (var i = 0; i < c.length; i++) { if (c[i].tagName !== 'TH') { return false; } }
        return true;
    }

    function stack(table) {
        if (table.classList.contains('tls-stack') || table.classList.contains('tls-no-wrap')) { return; }
        if (table.closest('.dataTables_wrapper') || table.closest('table table')) { return; }
        if (table.querySelector('table')) { return; }

        var rows = table.querySelectorAll('tr');
        if (!rows.length) { return; }
        var head = null;
        for (var i = 0; i < rows.length; i++) { if (allTh(rows[i])) { head = rows[i]; break; } }
        if (!head || head.children.length < 4) { return; }

        var names = [];
        for (var h = 0; h < head.children.length; h++) { names.push(text(head.children[h])); }

        for (var r = 0; r < rows.length; r++) {
            var row = rows[r];
            if (row === head) { row.classList.add('tls-head-row'); continue; }
            for (var c = 0; c < row.children.length; c++) {
                if (!row.children[c].hasAttribute('data-label') && names[c]) {
                    row.children[c].setAttribute('data-label', names[c]);
                }
            }
        }
        table.classList.add('tls-stack');
    }

    function run() {
        var tables = document.querySelectorAll('#content table');
        for (var i = 0; i < tables.length; i++) { stack(tables[i]); }
    }

    if (document.readyState === 'loading') { document.addEventListener('DOMContentLoaded', run); }
    else { run(); }
})();