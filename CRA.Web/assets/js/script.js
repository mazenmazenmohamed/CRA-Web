
$(document).ready(function () {
    $('.map-callout h5, .map-callout p').each(function() {
        if ($(this).text().trim().length == 0) {
            $(this).remove()
        }
    });
    $( '.map-callout h5:empty, .map-callout p:empty, .breadcrumb-section .breadcrumb .breadcrumb-item:empty, .breadcrumb-section .breadcrumb .breadcrumb-item a:empty' ).remove();

    $('.gal-container .box img[alt=""]').each(function(){
        $(this).attr("alt", 'Gallery Image');
    });

    $(".nav-pills .tab-btn").click(function () {
        var tabpanid = $(this).attr("aria-controls");
        var tabpan = $("#" + tabpanid);
        tabpan.find(".tab-form-content p").attr("tabindex", -1).focus();
    });

    /* Search Toggle */
    $(".searchAnchor, .searchFieldClose").on("click", function () {
        $(".searchBlock").toggleClass("active");
    });
    $(".searchAnchor").on("click", function () {
        $(".searchBlock input").focus();
    });

    /* Accessibility text */
    $(".skipLink").on("click", function () {
        $("body").find("#mainContent").attr("tabindex", "0");
        $("#mainContent").focus();
    });

    var $affectedElements = $("html");

    $affectedElements.each(function () {
        var $this = $(this);
        $this.data("orig-size", $this.css("font-size"));
    });

    $("#txtPlus").click(function () {
        changeFontSize(1);
    });

    $("#txtMinus").click(function () {
        changeFontSize(-1);
    });

    $("#txtReset").click(function () {
        $affectedElements.each(function () {
            var $this = $(this);
            $this.css("font-size", $this.data("orig-size"));
        });
    });

    function changeFontSize(direction) {
        $affectedElements.each(function () {
            var $this = $(this);
            $this.css("font-size", parseInt($this.css("font-size")) + direction);
        });
    }
    /*
    $(document).on("click", ".bright", function (e) {
        $(this).parent().toggleClass("active");
    });
    $("#bright-on").click(function () {
        $("link#blind").removeAttr("disabled");
    });
    $("#bright-off").click(function () {
        $("link#blind").attr("disabled", "disabled");
    });
    */



    $(document).click(function (event) {
        if ($(event.target).parents(".navbar-collapse").length < 1) {
            var clickover = $(event.target);
            var opened = $(".navbar-collapse").hasClass("collapse show");
            if (opened === true && !clickover.hasClass("navbar-toggler")) {
                $("button.navbar-toggler").click();
            }
        }
    });

    /* accessibility */
    $("body").find(".owl-prev").attr("aria-label", "Previous button");
    $("body").find(".owl-next").attr("aria-label", "Next button");

    $("body").find(".owl-dots .owl-dot").attr("aria-label", "Click to slide");

    $("body").find("#faqAccordion .accordion-button img").attr("alt", "");

    $("body").find(".innerpage .main-heading h2, .homepage-body-content .main-heading h2, .homepage-media .main-heading h2, .council-section .main-heading h2, .innerpage .main-heading h3").attr("tabindex", "0");

    $("body").find(".nav-item.with-dropdown").attr("aria-haspopup", "true");
    $("body").find(".nav-item.with-dropdown > a.nav-link").append('<span class="visually-hidden">(Focus the link to toggle submenu.)</span>');

    $("body").find(".emailLink>a").prepend('<span class="visually-hidden" aria-label="Email ID: ">Email ID: </span>');
    
    $('body').find('.footer-menu-block a[href="mailto:info@shura.gov.qa"]').prepend('<span class="visually-hidden" aria-label="Email ID: ">Email ID: </span>');

    /* accessibility End */

    $("#carouselPlayBtn").hide();
    $("#carouselPauseBtn").on("click", function () {
        $("#homepageMainCarouselSlider").carousel("pause");

        $(this).hide();
        $("#carouselPlayBtn").show();
    });
    $("#carouselPlayBtn").on("click", function () {
        $("#homepageMainCarouselSlider").carousel("cycle");
        $(this).hide();
        $("#carouselPauseBtn").show();
    });

    $("#homepageMembersCarousel .serv-text a").focus(function () {
            $("#homepageMembersCarousel").carousel("pause");
        }).blur(function () {
            $("#homepageMembersCarousel").carousel("cycle");
    });
    
    $("#homepageMainCarouselSlider .bannerTxtBg a").focus(function () {
            $("#homepageMainCarouselSlider").carousel("pause");
        }).blur(function () {
            $("#homepageMainCarouselSlider").carousel("cycle");
    });

    $(".map-img").hover(
        function (e) {
            $(this).siblings(".map-img").addClass("inactive");
            $(this).siblings(".map-img").removeClass("active");
            $(this).addClass("active");
        },
        function (e) {
            $(this).siblings(".map-img").removeClass("inactive");
            $(this).removeClass("active");
            $(this).removeClass("inactive");
        }
    );

    $("#map-1-select").on("change", function () {
        var val = $(this).find("option:selected").val();
        $("#map-1 .map-img-list").find(".map-img").removeClass("active");
        $("#map-1 .map-img-list").find(".map-img").addClass("inactive");
        $("#map-1 .map-img-list").find(".map-img-" + val).addClass("active");
        $("#map-1 .map-img-list").find(".map-img-" + val).children( ".map-callout").attr("tabindex", "0");
        $("#map-1 .map-img-list").find(".map-img-" + val).children( ".map-callout").focus();
        
        if ($(this).val() == "0") {
            $("#map-1 .map-img-list").find(".map-img").removeClass("active, inactive");
            $("#map-1 .map-img-list").find(".map-img").removeAttr("tabindex", "0");
        }
    });

    $("#map-2-select").on("change", function () {
        var val = $(this).find("option:selected").val();
        $("#map-2 .map-img-list").find(".map-img").removeClass("active");
        $("#map-2 .map-img-list").find(".map-img").addClass("inactive");
        $("#map-2 .map-img-list").find(".map-img-" + val).addClass("active");
        $("#map-2 .map-img-list").find(".map-img-" + val).children( ".map-callout").attr("tabindex", "0");
        $("#map-2 .map-img-list").find(".map-img-" + val).children( ".map-callout").focus();
        if ($(this).val() == "0") {
            $("#map-2 .map-img-list").find(".map-img").removeClass("active, inactive");
            $("#map-2 .map-img-list").find(".map-img").removeAttr("tabindex", "0");
        }
    });
    $("#map-1 .map-img-list .map-img").blur(function () {
            $(".map-body").find("#map-1-select").focus();
    });
    $("#map-2 .map-img-list .map-img").blur(function () {
            $(".map-body").find("#map-2-select").focus();
    });

    setTimeout(function () {
        $(".banner-overlay-carousel").addClass("show");
    }, 500);
    $(".closeBannerOverlayCarousel").on("click", function () {
        $(".banner-overlay-carousel").removeClass("show");
        //$('.banner-overlay-carousel').hide();
    });
    $(".openBannerOverlayCarousel").on("click", function () {
        $(".banner-overlay-carousel").addClass("show");
    });

    var level2Link = $(".main-menu .nav-item.with-dropdown");
    var level3Link = $(".main-menu .nav-item .nav-dropdown li.with-dropdown");
    var Responsive_Size = 1023;

    level2Link.attr("aria-expanded", "false");
    level3Link.attr("aria-expanded", "false");

    //if ($(window).width() <= Responsive_Size) {
    $(level2Link).on("click", function () {
        var navDD = $(".main-menu .nav-item.with-dropdown .nav-dropdown");
        navDD.toggleClass("showSubMenu");
        $(this).siblings(".with-dropdown").find(".nav-dropdown").removeClass("showSubMenu");
        //$(this).attr("aria-expanded","true");
        $(this).siblings(".with-dropdown").attr("aria-expanded", "false");

        $(this).attr("aria-expanded", function (i, val) {
            return val == "false" ? true : false;
        });
    });

    $(level3Link).on("click", function () {
        $(this).find(".nav-dropdown").toggleClass("showSubMenu");
        $(this).siblings().find(".nav-dropdown").removeClass("showSubMenu");
        $(this).attr("aria-expanded", "true");
        $(this).siblings().attr("aria-expanded", "false");
        $(this).attr("aria-expanded", function (i, val) {
            return val == "false" ? true : false;
        });
    });
    //}

    $(document).click(function (event) {
        if ($(event.target).parents(".navbar-collapse").length < 1) {
            var clickover = $(event.target);
            var opened = $(".navbar-collapse").hasClass("collapse show");
            if (opened === true && !clickover.hasClass("navbar-toggler")) {
                $("button.navbar-toggler").click();
            }
        }
    });

    /* Animation init */
    AOS.init({
        once: true,
        mirror: true,
    });
    /* Animation init end */
});
var btn = $('#page-scroll');

$(window).scroll(function() {
  if ($(window).scrollTop() > 300) {
    btn.addClass('show');
  } else {
    btn.removeClass('show');
  }
});

btn.on('click', function(e) {
  e.preventDefault();
  $('html, body').animate({scrollTop:0}, '300');
});


