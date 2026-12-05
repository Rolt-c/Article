// Site-wide scripts. Page-specific scripts go in @section Scripts.
(function () {
    'use strict';

    // Public header: soft shadow once the page is scrolled.
    var header = document.getElementById('siteHeader');
    if (header) {
        var onScroll = function () { header.classList.toggle('is-scrolled', window.scrollY > 8); };
        onScroll();
        window.addEventListener('scroll', onScroll, { passive: true });
    }

    // Public mobile menu.
    document.querySelectorAll('[data-nav-toggle]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var target = document.querySelector(btn.getAttribute('data-nav-toggle'));
            if (!target) { return; }
            var open = target.classList.toggle('show');
            btn.setAttribute('aria-expanded', open ? 'true' : 'false');
        });
    });

    // Admin sidebar (off-canvas on small screens).
    document.querySelectorAll('[data-sidebar-toggle]').forEach(function (el) {
        el.addEventListener('click', function () { document.body.classList.toggle('sidebar-open'); });
    });
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') { document.body.classList.remove('sidebar-open'); }
    });

    // Live preview for image uploads: <input type="file" data-preview="#box">
    document.querySelectorAll('input[type=file][data-preview]').forEach(function (input) {
        input.addEventListener('change', function () {
            var box = document.querySelector(input.getAttribute('data-preview'));
            var file = input.files && input.files[0];
            if (!box || !file || !/^image\//.test(file.type)) { return; }
            var img = box.querySelector('img');
            if (!img) { img = document.createElement('img'); img.alt = ''; box.appendChild(img); }
            img.src = URL.createObjectURL(file);
            box.classList.add('has-image');
        });
    });
})();
