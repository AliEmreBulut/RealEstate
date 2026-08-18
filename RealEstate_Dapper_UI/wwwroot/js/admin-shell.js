(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {
        const spinner = document.getElementById("spinner");
        if (spinner) {
            window.setTimeout(function () {
                spinner.classList.remove("show");
            }, 1);
        }

        const toggler = document.querySelector(".sidebar-toggler");
        if (toggler) {
            toggler.addEventListener("click", function (event) {
                event.preventDefault();
                document.querySelector(".sidebar")?.classList.toggle("open");
                document.querySelector(".content")?.classList.toggle("open");
            });
        }

        const backToTop = document.querySelector(".back-to-top");
        if (backToTop) {
            const updateBackToTop = function () {
                backToTop.style.display = window.scrollY > 300 ? "inline-flex" : "none";
            };

            window.addEventListener("scroll", updateBackToTop, { passive: true });
            backToTop.addEventListener("click", function (event) {
                event.preventDefault();
                window.scrollTo({ top: 0, behavior: "smooth" });
            });
            updateBackToTop();
        }
    });

    window.confirmDelete = function (event, formElement) {
        event.preventDefault();

        Swal.fire({
            title: "Bu kaydı silmek istediğinize emin misiniz?",
            text: "Bu işlem geri alınamaz!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d33",
            cancelButtonColor: "#3085d6",
            confirmButtonText: "Evet, Sil!",
            cancelButtonText: "İptal"
        }).then(function (result) {
            if (result.isConfirmed) {
                formElement.submit();
            }
        });

        return false;
    };
})();
