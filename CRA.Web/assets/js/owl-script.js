$(document).ready(function() {
    $("#news-carousel").owlCarousel({
        loop: false,
        autoplay: false,
        autoplayTimeout: 2500,
        margin: 30,
        nav: true,
        dots: true,
        responsive: {
            0: {
                items: 1
            }
        }
    });

    $("#footer-carousel").owlCarousel({
        loop: false,
        autoplay: false,
        autoplayTimeout: 2500,
        margin: 30,
        nav: true,
        dots: false,
        navText: [$('.footer-prev'), $('.footer-next')],
        responsive: {
            0: {
                items: 2
            },
            768: {
                items: 4
            },
            1200: {
                items: 4
            }
        }
    });
    $("#org-carousel").owlCarousel({
        loop: true,
        autoplay: true,
        autoplayTimeout: 2500,
        margin: 0,
        nav: false,
        dots: true,
        navText: [$('.org-prev'), $('.org-next')],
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
    $("#services-carousel").owlCarousel({
        loop: true,
        autoplay: true,
        autoplayTimeout: 2500,
        margin: 30,
        nav: true,
        dots: false,
        navText: [$('.serv-prev1'), $('.serv-next1')],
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
    $("#services-carousel1").owlCarousel({
        loop: true,
        autoplay: true,
        autoplayTimeout: 3000,
        margin: 30,
        nav: true,
        dots: false,
        navText: [$('.serv-prev2'), $('.serv-next2')],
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
});