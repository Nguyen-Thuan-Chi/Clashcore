// CLASHCORE site scripts
document.addEventListener('DOMContentLoaded', function () {
    // Auto-dismiss alerts after 5s
    document.querySelectorAll('.alert-dismissible').forEach(function (el) {
        setTimeout(function () {
            el.style.transition = 'opacity 300ms';
            el.style.opacity = '0';
            setTimeout(function () { el.remove(); }, 300);
        }, 5000);
    });

    // ── User Menu Dropdown ──
    var btn = document.getElementById('userMenuBtn');
    var panel = document.getElementById('userMenuPanel');
    var chevron = document.getElementById('userMenuChevron');

    if (btn && panel) {
        var open = false;

        function show() {
            open = true;
            panel.style.display = 'block';
            // Force reflow so transition works
            panel.offsetHeight;
            panel.style.opacity = '1';
            panel.style.transform = 'scale(1)';
            if (chevron) chevron.style.transform = 'rotate(180deg)';
        }

        function hide() {
            open = false;
            panel.style.opacity = '0';
            panel.style.transform = 'scale(0.95)';
            if (chevron) chevron.style.transform = 'rotate(0deg)';
            setTimeout(function () {
                if (!open) panel.style.display = 'none';
            }, 150);
        }

        // Init hidden state
        panel.style.opacity = '0';
        panel.style.transform = 'scale(0.95)';
        panel.style.transformOrigin = 'top right';
        panel.style.transition = 'opacity 150ms ease, transform 150ms ease';

        btn.addEventListener('click', function (e) {
            e.stopPropagation();
            open ? hide() : show();
        });

        document.addEventListener('click', function (e) {
            if (open && !panel.contains(e.target) && !btn.contains(e.target)) hide();
        });

        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && open) hide();
        });
    }

    // ── Search & Filter ──
    var searchInput = document.getElementById('ccSearchInput');
    var filterSelect = document.getElementById('ccFilterSelect');
    var cards = document.querySelectorAll('[data-searchable]');

    function applyFilter() {
        if (!cards.length) return;
        var q = (searchInput ? searchInput.value : '').toLowerCase();
        var f = filterSelect ? filterSelect.value : 'all';

        cards.forEach(function (card) {
            var name = (card.getAttribute('data-name') || '').toLowerCase();
            var status = (card.getAttribute('data-status') || '').toLowerCase();
            var matchesSearch = !q || name.indexOf(q) !== -1;
            var matchesFilter = f === 'all' || status === f;
            card.style.display = (matchesSearch && matchesFilter) ? '' : 'none';
        });
    }

    if (searchInput) searchInput.addEventListener('input', applyFilter);
    if (filterSelect) filterSelect.addEventListener('change', applyFilter);
});
