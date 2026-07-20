'use strict';

document.addEventListener('DOMContentLoaded', function () {
    initHeader();
    initMenuSection();
    initBookTable();
});

/* ============================================================
   HEADER: scroll effect, mobile menu, smooth-scroll nav
============================================================ */
function initHeader() {
    var header = document.getElementById('site-header');
    var mobileToggle = document.getElementById('mobile-toggle-btn');
    var mobileMenu = document.getElementById('mobile-menu');
    if (!header) return; // not on a page with the public header

    var mobileOpen = false;
    if (mobileToggle) {
        mobileToggle.addEventListener('click', function () {
            mobileOpen = !mobileOpen;
            mobileMenu.classList.toggle('open', mobileOpen);
        });
    }

    window.addEventListener('scroll', function () {
        if (window.scrollY > 100) header.classList.add('scrolled');
        else header.classList.remove('scrolled');
    });

    document.querySelectorAll('[data-scroll]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            mobileOpen = false;
            if (mobileMenu) mobileMenu.classList.remove('open');
            var id = btn.getAttribute('data-scroll');
            var el = document.getElementById(id);
            if (el) el.scrollIntoView({ behavior: 'smooth' });
        });
    });
}

/* ============================================================
   MENU: AJAX filter + pagination + details modal
============================================================ */
var MenuState = { category: 'all', page: 1 };

function initMenuSection() {
    var container = document.getElementById('menu-grid-container');
    if (!container) return;

    document.querySelectorAll('#menu-filter-list [data-filter]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            document.querySelectorAll('#menu-filter-list [data-filter]').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            MenuState.category = btn.getAttribute('data-filter');
            MenuState.page = 1;
            loadMenuGrid();
        });
    });

    loadMenuGrid();
}

function loadMenuGrid() {
    var container = document.getElementById('menu-grid-container');
    var url = container.getAttribute('data-menu-url') + '?category=' + encodeURIComponent(MenuState.category) + '&page=' + MenuState.page;

    fetch(url)
        .then(function (res) { return res.text(); })
        .then(function (html) {
            container.innerHTML = html;
            bindMenuPagination();
            bindMenuItemClicks();
        });
}

function bindMenuPagination() {
    document.querySelectorAll('[data-page-nav]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var page = parseInt(btn.getAttribute('data-page'), 10);
            if (isNaN(page) || page < 1) return;
            MenuState.page = page;
            loadMenuGrid();
        });
    });
}

function bindMenuItemClicks() {
    document.querySelectorAll('#menu-grid .menu-item').forEach(function (el) {
        el.addEventListener('click', function () {
            var id = el.getAttribute('data-id');
            var container = document.getElementById('menu-grid-container');
            var detailsUrl = container.getAttribute('data-details-url') + '?id=' + id;
            fetch(detailsUrl)
                .then(function (res) { return res.text(); })
                .then(function (html) {
                    var root = document.getElementById('menu-modal-root');
                    if (!root) {
                        root = document.createElement('div');
                        root.id = 'menu-modal-root';
                        document.body.appendChild(root);
                    }
                    root.innerHTML = html;
                    var overlay = document.getElementById('menu-modal-overlay');
                    overlay.addEventListener('click', function (e) {
                        if (e.target.id === 'menu-modal-overlay') closeMenuModal();
                    });
                    document.getElementById('menu-modal-close').addEventListener('click', closeMenuModal);
                    var bookBtn = document.getElementById('menu-detail-book-btn');
                    if (bookBtn) {
                        bookBtn.addEventListener('click', function () {
                            closeMenuModal();
                            var target = document.getElementById('book-a-table');
                            if (target) target.scrollIntoView({ behavior: 'smooth' });
                        });
                    }
                });
        });
    });
}

function closeMenuModal() {
    var root = document.getElementById('menu-modal-root');
    if (root) root.innerHTML = '';
}

/* ============================================================
   BOOK TABLE: preorder mode, qty controls, deposit calculation
============================================================ */
var PreOrderItems = {}; // { menuItemId: quantity }

function initBookTable() {
    var form = document.getElementById('book-form');
    if (!form) return;

    var guestsInput = document.getElementById('bt-guests');
    var depositEl = document.getElementById('deposit-amount');
    var rate = parseFloat(depositEl.getAttribute('data-rate')) || 200000;

    function updateDeposit() {
        var guests = parseInt(guestsInput.value, 10) || 0;
        var amount = guests * rate;
        depositEl.textContent = amount.toLocaleString('vi-VN') + ' VND';
    }
    guestsInput.addEventListener('input', updateDeposit);
    updateDeposit();

    var modeInput = document.getElementById('bt-preorder-mode');
    var preorderList = document.getElementById('preorder-list');
    document.querySelectorAll('.preorder-btn').forEach(function (btn) {
        btn.addEventListener('click', function () {
            document.querySelectorAll('.preorder-btn').forEach(b => b.classList.toggle('active', b === btn));
            var mode = btn.getAttribute('data-mode');
            modeInput.value = mode;
            preorderList.classList.toggle('hidden', mode !== 'preorder');
        });
    });

    preorderList.querySelectorAll('.preorder-row').forEach(function (row) {
        var id = row.getAttribute('data-id');
        var qtyEl = row.querySelector('.qty-value');
        row.querySelector('[data-action="dec"]').addEventListener('click', function () {
            var q = Math.max(0, (PreOrderItems[id] || 0) - 1);
            PreOrderItems[id] = q;
            qtyEl.textContent = q;
            syncPreOrderRaw();
        });
        row.querySelector('[data-action="inc"]').addEventListener('click', function () {
            var q = (PreOrderItems[id] || 0) + 1;
            PreOrderItems[id] = q;
            qtyEl.textContent = q;
            syncPreOrderRaw();
        });
    });

    function syncPreOrderRaw() {
        var parts = [];
        Object.keys(PreOrderItems).forEach(function (id) {
            if (PreOrderItems[id] > 0) parts.push(id + ':' + PreOrderItems[id]);
        });
        document.getElementById('bt-preorder-raw').value = parts.join(',');
    }

    form.addEventListener('submit', function () {
        updateDeposit();
    });
}
