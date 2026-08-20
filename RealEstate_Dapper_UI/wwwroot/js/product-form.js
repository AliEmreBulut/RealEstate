(function ($) {
    "use strict";

    function toggleProductFields() {
        var categoryText = $("#CategoryID option:selected").text().trim().toLowerCase();

        $(".dynamic-field").hide().find("input, select").prop("disabled", true);

        if (categoryText.includes("daire") || categoryText.includes("konut")) {
            $(".house-field").show().find("input, select").prop("disabled", false);
            $("#lblRoomCount").text("Oda Sayısı");
        } else if (categoryText.includes("arsa")) {
            $(".land-field").show().find("input, select").prop("disabled", false);
        } else if (categoryText.includes("villa")) {
            $(".villa-field").show().find("input, select").prop("disabled", false);
            $("#lblRoomCount").text("Oda Sayısı");
        } else if (categoryText.includes("iş yeri") || categoryText.includes("is yeri") || categoryText.includes("ticari")) {
            $(".commercial-field").show().find("input, select").prop("disabled", false);
            $("#lblRoomCount").text("Bölüm Sayısı");
        } else {
            $(".house-field").show().find("input, select").prop("disabled", false);
        }
    }

    function bindGalleryPreview() {
        $("#GalleryImages").on("change", function () {
            var container = $("#gallery-preview-container");
            container.empty();
            var files = this.files;
            if (!files || files.length === 0) return;

            for (var i = 0; i < files.length; i++) {
                (function (file) {
                    if (!file.type.startsWith("image/")) return;
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var card = $('<div class="position-relative border rounded overflow-hidden" style="width:100px;height:100px;">' +
                            '<img src="' + e.target.result + '" class="w-100 h-100" style="object-fit:cover;" />' +
                            '<span class="position-absolute bottom-0 start-0 end-0 bg-dark bg-opacity-50 text-white text-center small text-truncate px-1">' + file.name + '</span>' +
                            '</div>');
                        container.append(card);
                    };
                    reader.readAsDataURL(file);
                })(files[i]);
            }
        });
    }

    function bindCoverPreview() {
        $("#CoverImageFile").on("change", function () {
            var preview = $("#cover-preview");
            preview.empty();
            var file = this.files[0];
            if (!file || !file.type.startsWith("image/")) return;
            var reader = new FileReader();
            reader.onload = function (e) {
                preview.html('<div class="border rounded overflow-hidden d-inline-block" style="width:120px;height:120px;">' +
                    '<img src="' + e.target.result + '" class="w-100 h-100" style="object-fit:cover;" />' +
                    '</div>');
            };
            reader.readAsDataURL(file);
        });
    }

    window.initProductForm = function (options) {
        options = options || {};

        $("#CategoryID").on("change", toggleProductFields);
        toggleProductFields();
        bindGalleryPreview();
        bindCoverPreview();

        if (options.enableExistingImageRemoval) {
            $(document).on("click", ".btn-remove-existing", function () {
                $(this).closest(".existing-image-card").fadeOut(200, function () { $(this).remove(); });
            });
        }
    };

    $(function () {
        if (document.querySelector("[data-product-form]")) {
            window.initProductForm({
                enableExistingImageRemoval: document.querySelector("[data-product-form='update']") !== null
            });
        }
    });
})(jQuery);
