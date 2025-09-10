$(document).ready(function() {

    $("#org-carousel-1").owlCarousel({
        loop: true,
        rtl: true,
        autoplay: true,
        autoplayTimeout: 2500,
        margin: 0,
        nav: true,
        dots: true,
        navText: [$('.op-1'), $('.on-1')],
        responsive: {
            0: {
                items: 1
            },
            768: {
                items: 1
            },
            1200: {
                items: 2
            }
        }
    });

    $("#org-carousel-2").owlCarousel({
        loop: true,
        rtl: true,
        autoplay: true,
        autoplayTimeout: 2500,
        margin: 0,
        nav: true,
        dots: false,
        navText: [$('.op-2'), $('.on-2')],
        responsive: {
            0: {
                items: 1
            },
            768: {
                items: 3
            },
            1200: {
                items: 4
            }
        }
    });

    $("#org-carousel-3").owlCarousel({
        loop: true,
        rtl: true,
        autoplay: true,
        autoplayTimeout: 2500,
        margin: 0,
        nav: true,
        dots: false,
        navText: [$('.op-3'), $('.on-3')],
        responsive: {
            0: {
                items: 1
            },
            768: {
                items: 3
            },
            1200: {
                items: 4
            }
        }
    });

});