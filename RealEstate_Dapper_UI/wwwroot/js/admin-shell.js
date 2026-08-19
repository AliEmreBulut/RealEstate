(() => {
    "use strict";

    document.addEventListener("DOMContentLoaded", () => {
        document.getElementById("spinner")?.classList.remove("show");

        document.querySelector(".sidebar-toggler")?.addEventListener("click", (e) => {
            e.preventDefault();
            document.querySelector(".sidebar")?.classList.toggle("open");
            document.querySelector(".content")?.classList.toggle("open");
        });

        const backToTop = document.querySelector(".back-to-top");
        if (backToTop) {
            const toggleBtn = () => { backToTop.style.display = window.scrollY > 300 ? "inline-flex" : "none"; };
            window.addEventListener("scroll", toggleBtn, { passive: true });
            backToTop.addEventListener("click", (e) => { e.preventDefault(); window.scrollTo({ top: 0, behavior: "smooth" }); });
            toggleBtn();
        }
    });

    const cleanTooltips = () => document.querySelectorAll('.tooltip').forEach(el => el.remove());

    window.confirmAction = async (e, form, title, text = '', icon = 'warning', confirmText = 'Evet, Devam Et') => {
        e.preventDefault();
        cleanTooltips();

        const { isConfirmed } = await Swal.fire({
            title: title,
            text: text,
            icon: icon,
            showCancelButton: true,
            confirmButtonColor: icon === 'warning' ? '#ffc107' : '#198754',
            cancelButtonColor: '#6c757d',
            confirmButtonText: confirmText,
            cancelButtonText: 'İptal'
        });

        if (isConfirmed) form.submit();
        return false;
    };

    window.confirmDelete = async (e, form) => {
        e.preventDefault();
        cleanTooltips();

        const { isConfirmed } = await Swal.fire({
            title: "Bu kaydı silmek istediğinize emin misiniz?",
            text: "Bu işlem geri alınamaz!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d33",
            cancelButtonColor: "#6c757d",
            confirmButtonText: "Evet, Sil!",
            cancelButtonText: "İptal"
        });

        if (isConfirmed) form.submit();
        return false;
    };

    window.toggleProductApproval = async (e, form) => {
        e.preventDefault();
        cleanTooltips();

        const input = form.querySelector('input[name="isApproved"]');
        const willApprove = input?.value?.toLowerCase() === 'true';

        const { isConfirmed } = await Swal.fire({
            title: willApprove ? "İlanı yayına almak istiyor musunuz?" : "İlanı yayından kaldırmak istiyor musunuz?",
            icon: willApprove ? "question" : "warning",
            showCancelButton: true,
            confirmButtonColor: willApprove ? "#198754" : "#ffc107",
            cancelButtonColor: "#6c757d",
            confirmButtonText: willApprove ? "Evet, Yayınla" : "Evet, Kaldır",
            cancelButtonText: "Vazgeç"
        });

        if (!isConfirmed) return false;

        const btn = form.querySelector('button[type="submit"]');
        const row = form.closest('tr');
        const prevHtml = btn?.innerHTML;

        try {
            if (btn) {
                btn.disabled = true;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm" role="status"></span>';
            }

            const res = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const data = await res.json();

            if (data?.success) {
                const isApproved = data.isApproved;
                if (input) input.value = (!isApproved).toString();

                const badge = row?.querySelector('.product-status-badge');
                if (badge) {
                    badge.className = `badge product-status-badge ${isApproved ? 'badge-soft-success' : 'badge-soft-secondary'}`;
                    badge.textContent = isApproved ? 'Yayında' : 'Onay bekliyor';
                }

                if (btn) {
                    btn.className = `btn btn-sm btn-action-status ${isApproved ? 'btn-outline-warning' : 'btn-outline-success'}`;
                    btn.title = isApproved ? 'Yayından kaldır' : 'Onayla ve yayınla';
                    btn.innerHTML = `<i class="fa ${isApproved ? 'fa-pause' : 'fa-check'} me-1"></i><span>${isApproved ? 'Kaldır' : 'Yayınla'}</span>`;
                }

                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'success',
                    title: data.message,
                    showConfirmButton: false,
                    timer: 2500,
                    timerProgressBar: true
                });
            } else {
                throw new Error(data?.message || 'İşlem başarısız.');
            }
        } catch (err) {
            if (btn) btn.innerHTML = prevHtml;
            Swal.fire({ icon: 'error', title: 'Hata', text: err.message });
        } finally {
            if (btn) btn.disabled = false;
        }

        return false;
    };
})();

