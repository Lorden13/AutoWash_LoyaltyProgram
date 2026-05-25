// AutoWash Pro - Custom Client-side Scripts

$(document).ready(function () {
    // 1. Transparent to Solid header transition on scroll
    const navbar = $('#main-navbar');
    
    function checkScroll() {
        if ($(window).scrollTop() > 30) {
            navbar.addClass('scrolled');
        } else {
            navbar.removeClass('scrolled');
        }
    }

    // Run once on load and bind to window scroll event
    checkScroll();
    $(window).scroll(function () {
        checkScroll();
    });

    // 2. Active Route Navigation Link highlighting
    const currentPath = window.location.pathname.toLowerCase();
    $('.navbar-nav .nav-link').each(function () {
        const linkPath = $(this).attr('href').toLowerCase();
        if (currentPath === linkPath || 
            (currentPath.includes('/home/index') && linkPath === '/') || 
            (currentPath === '/' && linkPath.includes('/home/index'))) {
            $('.navbar-nav .nav-link').removeClass('active');
            $(this).addClass('active');
        }
    });

    // 3. Automated notification toast dismissals
    setTimeout(function () {
        $('.toast').each(function () {
            const toastInstance = bootstrap.Toast.getOrCreateInstance(this);
            toastInstance.hide();
        });
    }, 4500);
});
