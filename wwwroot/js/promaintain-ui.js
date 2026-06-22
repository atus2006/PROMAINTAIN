(function () {
    'use strict';

    /* ── Sidebar toggle ── */
    var sidebarToggle = document.querySelector('[data-sidebar-toggle]');
    var sidebar = document.getElementById('sidebar');
    if (sidebarToggle && sidebar) {
        sidebarToggle.addEventListener('click', function () {
            sidebar.classList.toggle('is-collapsed');
        });
    }

    /* ── Theme toggle ── */
    var themeToggle = document.querySelector('[data-theme-toggle]');
    var storedTheme = localStorage.getItem('pm-theme');
    if (storedTheme === 'dark') {
        document.body.classList.add('dark-mode');
    }
    if (themeToggle) {
        themeToggle.addEventListener('click', function () {
            document.body.classList.toggle('dark-mode');
            localStorage.setItem('pm-theme', document.body.classList.contains('dark-mode') ? 'dark' : 'light');
            themeToggle.textContent = document.body.classList.contains('dark-mode') ? '☀' : '◑';
        });
        /* Set initial icon */
        themeToggle.textContent = document.body.classList.contains('dark-mode') ? '☀' : '◑';
    }

    /* ── Counter animation ── */
    var counters = document.querySelectorAll('.counter[data-count]');
    Array.prototype.forEach.call(counters, function (counter) {
        var target = parseInt(counter.getAttribute('data-count'), 10);
        if (isNaN(target)) return;
        var current = 0;
        var step = Math.max(1, Math.ceil(target / 36));
        var timer = setInterval(function () {
            current += step;
            if (current >= target) { current = target; clearInterval(timer); }
            counter.textContent = current;
        }, 20);
    });

    /* ── Tab system ── */
    var tabButtons = document.querySelectorAll('[data-tab-target]');
    Array.prototype.forEach.call(tabButtons, function (button) {
        button.addEventListener('click', function () {
            var target = button.getAttribute('data-tab-target');
            var group  = button.getAttribute('data-tab-group');
            var panels  = document.querySelectorAll('[data-tab-panel][data-tab-group="' + group + '"]');
            var buttons = document.querySelectorAll('[data-tab-target][data-tab-group="' + group + '"]');
            Array.prototype.forEach.call(panels,  function (p) { p.style.display = 'none'; });
            Array.prototype.forEach.call(buttons, function (b) { b.classList.remove('active'); });
            var selected = document.querySelector('[data-tab-panel="' + target + '"][data-tab-group="' + group + '"]');
            if (selected) selected.style.display = '';
            button.classList.add('active');
        });
    });

    /* ── 3-D tilt on metric cards (pointer events) ── */
    var metricCards = document.querySelectorAll('.metric-card');
    Array.prototype.forEach.call(metricCards, function (card) {
        card.addEventListener('mousemove', function (e) {
            var rect = card.getBoundingClientRect();
            var cx = rect.left + rect.width  / 2;
            var cy = rect.top  + rect.height / 2;
            var dx = (e.clientX - cx) / (rect.width  / 2);
            var dy = (e.clientY - cy) / (rect.height / 2);
            card.style.transform = 'perspective(600px) rotateX(' + (-dy * 6) + 'deg) rotateY(' + (dx * 6) + 'deg) translateY(-4px)';
        });
        card.addEventListener('mouseleave', function () {
            card.style.transform = '';
        });
    });

    /* ── Animate bars on intersection ── */
    if ('IntersectionObserver' in window) {
        var barObserver = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.style.animationPlayState = 'running';
                    barObserver.unobserve(entry.target);
                }
            });
        }, { threshold: 0.2 });
        document.querySelectorAll('.bar-fill').forEach(function (el) {
            el.style.animationPlayState = 'paused';
            barObserver.observe(el);
        });
    }

    /* ── Scroll-reveal for panels ── */
    if ('IntersectionObserver' in window) {
        var revealObserver = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.style.opacity = '1';
                    entry.target.style.transform = 'translateY(0) scale(1)';
                    revealObserver.unobserve(entry.target);
                }
            });
        }, { threshold: 0.08 });

        document.querySelectorAll('.panel, .metric-card, .glass-card').forEach(function (el) {
            el.style.opacity = '0';
            el.style.transform = 'translateY(14px) scale(.98)';
            el.style.transition = 'opacity .4s cubic-bezier(.34,1.56,.64,1), transform .4s cubic-bezier(.34,1.56,.64,1)';
            revealObserver.observe(el);
        });
    }

    /* ── Login panel 3-D mouse parallax ── */
    var loginPanel = document.querySelector('.auth-shell .login-panel');
    if (loginPanel) {
        document.addEventListener('mousemove', function (e) {
            var cx = window.innerWidth  / 2;
            var cy = window.innerHeight / 2;
            var dx = (e.clientX - cx) / cx;
            var dy = (e.clientY - cy) / cy;
            loginPanel.style.transform =
                'perspective(1000px) rotateX(' + (-dy * 4) + 'deg) rotateY(' + (dx * 4) + 'deg) translateY(-2px)';
        });
        loginPanel.addEventListener('mouseleave', function () {
            loginPanel.style.transform = '';
        });
    }

})();
