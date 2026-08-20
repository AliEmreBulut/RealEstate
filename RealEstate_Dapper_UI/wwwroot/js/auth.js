(function () {
    "use strict";

    window.toggleAuthPassword = function (btn) {
        var input = btn.parentElement.querySelector("input");
        var icon = btn.querySelector("i");
        if (!input || !icon) return;

        if (input.type === "password") {
            input.type = "text";
            icon.classList.replace("fa-eye", "fa-eye-slash");
            btn.setAttribute("aria-label", "Şifreyi gizle");
        } else {
            input.type = "password";
            icon.classList.replace("fa-eye-slash", "fa-eye");
            btn.setAttribute("aria-label", "Şifreyi göster");
        }
    };
})();
