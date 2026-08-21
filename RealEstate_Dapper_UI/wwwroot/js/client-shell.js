(function ($) {
    "use strict";

    const favoriteButtonSelector = "[data-favorite-product-id]";

    function getAntiForgeryToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value || "";
    }

    function setFavoriteButtonState(buttonElement, isFavorite) {
        const icon = buttonElement.querySelector(".property-card__fav-icon");
        if (!icon) return;

        icon.classList.toggle("fas", isFavorite);
        icon.classList.toggle("far", !isFavorite);
        icon.classList.toggle("text-danger", isFavorite);

        const label = isFavorite ? "Favorilerden çıkar" : "Favorilere ekle";
        buttonElement.setAttribute("aria-pressed", String(isFavorite));
        buttonElement.setAttribute("aria-label", label);
        buttonElement.setAttribute("title", label);
    }

    function animateFavoriteButton(buttonElement) {
        buttonElement.classList.remove("is-animating");
        void buttonElement.offsetWidth;
        buttonElement.classList.add("is-animating");
        buttonElement.addEventListener("animationend", function () {
            buttonElement.classList.remove("is-animating");
        }, { once: true });
    }

    function setFavoriteStateForProduct(productId, isFavorite, animate) {
        document.querySelectorAll(`${favoriteButtonSelector}[data-favorite-product-id="${productId}"]`)
            .forEach(function (button) {
                setFavoriteButtonState(button, isFavorite);
                if (animate) animateFavoriteButton(button);
            });
    }

    async function hydrateFavoriteStates() {
        const buttons = document.querySelectorAll(favoriteButtonSelector);
        if (!buttons.length) return;

        try {
            const response = await fetch("/Favorite/Ids", {
                method: "GET",
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            if (response.status === 401) return;
            if (!response.ok) throw new Error("Favori durumları alınamadı.");

            const data = await response.json();
            const favoriteIds = new Set((data.productIds || []).map(Number));

            buttons.forEach(function (button) {
                const productId = Number(button.dataset.favoriteProductId);
                setFavoriteButtonState(button, favoriteIds.has(productId));
            });
        } catch (error) {
            console.warn(error.message);
        }
    }

    function showFavoriteToast(isFavorite) {
        Swal.fire({
            toast: true,
            position: "top-end",
            icon: "success",
            title: isFavorite ? "Favorilere eklendi" : "Favorilerden çıkarıldı",
            showConfirmButton: false,
            timer: 1600,
            timerProgressBar: true
        });
    }

    function redirectToLogin() {
        Swal.fire({
            icon: "warning",
            title: "Giriş yapmalısınız",
            text: "Favorilere eklemek için giriş yapmalısınız",
            confirmButtonText: "Giriş Yap"
        }).then(function () {
            window.location.href = "/Login/Index";
        });
    }

    function removeFavoritePageItem(buttonElement) {
        const profileItem = buttonElement.closest(".profile-fav-grid-item");
        if (profileItem) {
            profileItem.remove();
            return;
        }

        const item = buttonElement.closest(".favorite-page-item");
        if (!item) return;

        item.remove();
        const list = document.getElementById("favorite-page-list");
        if (list && !list.querySelector(".favorite-page-item")) {
            window.location.reload();
        }
    }

    $(function () {
        if ($.fn.countUp && $(".counter").length) {
            $(".counter").countUp();
        }

        if ($.fn.owlCarousel) {
            if ($(".owl-blog").length) {
                $(".owl-blog").owlCarousel({
                    loop: true,
                    margin: 30,
                    nav: false,
                    responsiveClass: true,
                    autoplay: false,
                    autoplayTimeout: 5000,
                    autoplaySpeed: 1000,
                    autoplayHoverPause: false,
                    responsive: {
                        0: { items: 1, nav: true },
                        480: { items: 1, nav: true },
                        700: { items: 1, nav: true },
                        1090: { items: 1, nav: true }
                    }
                });
            }

            if ($("#owl-demo1").length) {
                $("#owl-demo1").owlCarousel({
                    loop: true,
                    nav: false,
                    margin: 50,
                    responsiveClass: true,
                    responsive: {
                        0: { items: 1, nav: false },
                        736: { items: 1, nav: false }
                    }
                });
            }

            const carouselOptions = {
                loop: true,
                nav: true,
                navText: ["<span class='fa fa-angle-left'></span>", "<span class='fa fa-angle-right'></span>"],
                responsiveClass: true,
                autoplay: true,
                autoplayTimeout: 3000,
                autoplaySpeed: 1000,
                autoplayHoverPause: true
            };

            if ($("#owl-property").length) {
                $("#owl-property").owlCarousel({
                    ...carouselOptions,
                    margin: 30,
                    responsive: {
                        0: { items: 1, nav: true },
                        480: { items: 2, nav: true },
                        768: { items: 3, nav: true },
                        1024: { items: 4, nav: true }
                    }
                });
            }

            if ($("#owl-employees").length) {
                $("#owl-employees").owlCarousel({
                    ...carouselOptions,
                    dots: true,
                    margin: 20,
                    responsive: {
                        0: { items: 1 },
                        576: { items: 2 },
                        992: { items: 3 },
                        1200: { items: 4 }
                    }
                });
            }

            if ($("#owl-bottom-grid").length) {
                $("#owl-bottom-grid").owlCarousel({
                    ...carouselOptions,
                    dots: false,
                    margin: 30,
                    nav: true,
                    responsive: {
                        0: { items: 1, nav: true },
                        480: { items: 2, nav: true },
                        768: { items: 3, nav: true },
                        1024: { items: 3, nav: true }
                    }
                });
            }
        }

        if ($.fn.magnificPopup) {
            $(".popup-with-zoom-anim").magnificPopup({
                type: "inline",
                fixedContentPos: false,
                fixedBgPos: true,
                overflowY: "auto",
                closeBtnInside: true,
                preloader: false,
                midClick: true,
                removalDelay: 300,
                mainClass: "my-mfp-zoom-in"
            });

            $(".popup-with-move-anim").magnificPopup({
                type: "inline",
                fixedContentPos: false,
                fixedBgPos: true,
                overflowY: "auto",
                closeBtnInside: true,
                preloader: false,
                midClick: true,
                removalDelay: 300,
                mainClass: "my-mfp-slide-bottom"
            });
        }

        if ($.fn.select2 && !document.querySelector(".listing-filter-bar")) {
            $(".locations-1 select.form-control").select2({
                width: "100%",
                minimumResultsForSearch: 5
            });
        }

        $(".navbar-toggler").on("click", function () {
            $("body").toggleClass("noscroll");
            $("header").toggleClass("active");
        });

        $(".demo a").on("click", function (event) {
            const target = document.querySelector(this.hash);
            if (!target) return;
            event.preventDefault();
            target.scrollIntoView({ behavior: "smooth" });
        });

        hydrateFavoriteStates();

        document.querySelectorAll("[data-profile-menu]").forEach(function (menu) {
            const toggle = menu.querySelector(".header-profile-toggle");
            let closeTimer;
            const open = function () {
                window.clearTimeout(closeTimer);
                menu.classList.add("is-open");
                toggle.setAttribute("aria-expanded", "true");
            };
            const close = function () {
                menu.classList.remove("is-open");
                toggle.setAttribute("aria-expanded", "false");
            };
            toggle.addEventListener("click", function (event) {
                event.stopPropagation();
                menu.classList.contains("is-open") ? close() : open();
            });
            menu.addEventListener("mouseenter", function () {
                if (window.matchMedia("(min-width: 992px)").matches) open();
            });
            menu.addEventListener("mouseleave", function () {
                if (window.matchMedia("(min-width: 992px)").matches)
                    closeTimer = window.setTimeout(close, 220);
            });
            document.addEventListener("click", function (event) {
                if (!menu.contains(event.target)) close();
            });
            document.addEventListener("keydown", function (event) {
                if (event.key === "Escape") { close(); toggle.focus(); }
            });
        });

        const activateProfileTabFromHash = function () {
            if (!window.location.pathname.toLowerCase().includes("/profile") || !window.location.hash) return;
            const tab = document.querySelector('#v-pills-tab a[href="' + window.location.hash + '"]');
            if (tab && $.fn.tab) $(tab).tab("show");
        };

        document.querySelectorAll('.header-profile-dropdown a[href*="#v-pills-"]').forEach(function (link) {
            link.addEventListener("click", function (event) {
                const targetUrl = new URL(link.href, window.location.origin);
                const currentPath = window.location.pathname.replace(/\/$/, "").toLowerCase();
                const targetPath = targetUrl.pathname.replace(/\/$/, "").toLowerCase();
                if (currentPath !== targetPath) return;

                event.preventDefault();
                window.history.pushState(null, "", targetUrl.hash);
                activateProfileTabFromHash();
                const menu = link.closest("[data-profile-menu]");
                menu?.classList.remove("is-open");
                menu?.querySelector(".header-profile-toggle")?.setAttribute("aria-expanded", "false");
            });
        });

        $('#v-pills-tab a[data-toggle="pill"]').on("shown.bs.tab", function (event) {
            const hash = event.target.getAttribute("href");
            if (hash && window.location.hash !== hash) window.history.replaceState(null, "", hash);
        });

        window.addEventListener("hashchange", activateProfileTabFromHash);
        activateProfileTabFromHash();
    });

    $(window).on("scroll", function () {
        $("#site-header").toggleClass("nav-fixed", $(window).scrollTop() >= 80);

        const moveTop = document.getElementById("movetop");
        if (moveTop) {
            moveTop.style.display = window.scrollY > 20 ? "block" : "none";
        }
    });

    $(window).on("resize", function () {
        if ($(window).width() > 991) {
            $("header").removeClass("active");
        }
    });

    window.removeFavoriteWithConfirm = async function (event, buttonElement, productId) {
        event.preventDefault();

        const result = await Swal.fire({
            title: "Favorilerden çıkarmak istiyor musunuz?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Evet, Çıkar!",
            cancelButtonText: "Vazgeç"
        });

        if (result.isConfirmed) {
            await window.toggleFavorite(event, buttonElement, productId);
        }
    };

    window.toggleFavorite = async function (event, buttonElement, productId) {
        event.preventDefault();
        event.stopPropagation();

        if (buttonElement.disabled) return;
        buttonElement.disabled = true;

        try {
            const response = await fetch("/Favorite/Toggle", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": getAntiForgeryToken(),
                    "X-Requested-With": "XMLHttpRequest"
                },
                body: JSON.stringify({ productId: productId })
            });

            if (response.status === 401) {
                redirectToLogin();
                return;
            }

            const data = await response.json().catch(function () { return {}; });
            if (!response.ok) {
                throw new Error(data.message || "Favori işlemi tamamlanamadı.");
            }

            setFavoriteStateForProduct(productId, data.isFavorite, true);
            showFavoriteToast(data.isFavorite);

            if (!data.isFavorite) {
                window.setTimeout(function () {
                    removeFavoritePageItem(buttonElement);
                }, 260);
            }
        } catch (error) {
            Swal.fire("Hata", error.message || "Bir hata oluştu.", "error");
        } finally {
            buttonElement.disabled = false;
        }
    };

    window.topFunction = function () {
        window.scrollTo({ top: 0, behavior: "smooth" });
    };
})(jQuery);
