(function () {
    "use strict";

    let pollingTimer = null;
    let isPollingActive = true;
    let isFetching = false;
    const POLL_INTERVAL_MS = 45000;

    function getAntiForgeryToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value || "";
    }

    function formatTimeAgo(dateStr) {
        if (!dateStr) return "";
        try {
            const date = new Date(dateStr);
            const now = new Date();
            const diffSeconds = Math.floor((now - date) / 1000);
            if (diffSeconds < 60) return "Az önce";
            const diffMinutes = Math.floor(diffSeconds / 60);
            if (diffMinutes < 60) return `${diffMinutes} dk önce`;
            const diffHours = Math.floor(diffMinutes / 60);
            if (diffHours < 24) return `${diffHours} saat önce`;
            const diffDays = Math.floor(diffHours / 24);
            if (diffDays < 30) return `${diffDays} gün önce`;
            return date.toLocaleDateString("tr-TR");
        } catch (e) {
            return "";
        }
    }

    function getIconForType(type) {
        switch (type) {
            case "PropertyRequestCreated":
                return { icon: "fa fa-paper-plane", color: "text-primary", bg: "bg-primary-subtle text-primary" };
            case "PropertyRequestAssigned":
                return { icon: "fa fa-user-check", color: "text-info", bg: "bg-info-subtle text-info" };
            case "ProductReassigned":
                return { icon: "fa fa-exchange-alt", color: "text-warning", bg: "bg-warning-subtle text-warning" };
            case "PropertyRequestStatusChanged":
                return { icon: "fa fa-sync-alt", color: "text-success", bg: "bg-success-subtle text-success" };
            case "ProductPriceDropped":
                return { icon: "fa fa-tag", color: "text-danger", bg: "bg-danger-subtle text-danger" };
            default:
                return { icon: "fa fa-bell", color: "text-secondary", bg: "bg-light text-secondary" };
        }
    }

    function updateBadgeElements(unreadCount) {
        const count = Math.max(0, Number(unreadCount) || 0);
        const displayCount = count > 99 ? "99+" : count.toString();

        document.querySelectorAll("[data-notification-badge]").forEach(function (badge) {
            if (count > 0) {
                badge.textContent = displayCount;
                badge.classList.remove("d-none");
                badge.classList.add("has-unread");
            } else {
                badge.textContent = "0";
                badge.classList.add("d-none");
                badge.classList.remove("has-unread");
            }
        });

        document.querySelectorAll("[data-notification-header-badge]").forEach(function (badge) {
            if (count > 0) {
                badge.textContent = `${displayCount} Yeni`;
                badge.classList.remove("d-none");
            } else {
                badge.classList.add("d-none");
            }
        });
    }

    async function fetchUnreadCount() {
        if (!isPollingActive || isFetching) return;
        isFetching = true;

        try {
            const res = await fetch("/Notification/unread-count", {
                method: "GET",
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            if (res.status === 401) {
                stopPolling();
                return;
            }

            if (res.ok) {
                const data = await res.json();
                updateBadgeElements(data.unreadCount);
            }
        } catch (err) {
            // Sessiz hata toleransi
        } finally {
            isFetching = false;
        }
    }

    async function fetchLatestNotifications() {
        const listContainers = document.querySelectorAll("[data-notification-list]");
        if (!listContainers.length) return;

        try {
            const res = await fetch("/Notification/Latest", {
                method: "GET",
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            if (res.status === 401) {
                stopPolling();
                return;
            }

            if (res.ok) {
                const data = await res.json();
                updateBadgeElements(data.unreadCount);
                renderNotificationList(data.items || []);
            }
        } catch (err) {
            listContainers.forEach(function (c) {
                c.innerHTML = '<div class="p-3 text-center text-muted small"><i class="fa fa-exclamation-circle me-1"></i>Bildirimler yüklenemedi.</div>';
            });
        }
    }

    function renderNotificationList(items) {
        const listContainers = document.querySelectorAll("[data-notification-list]");

        listContainers.forEach(function (container) {
            if (!items.length) {
                container.innerHTML = `
                    <div class="notification-empty py-4 px-3 text-center text-muted">
                        <i class="fa fa-bell-slash mb-2" style="font-size: 1.8rem; opacity: 0.5;"></i>
                        <div class="small fw-semibold">Henüz bildiriminiz yok</div>
                        <div class="text-muted" style="font-size: 0.75rem;">Yeni gelişmeler olduğunda burada görebilirsiniz.</div>
                    </div>`;
                return;
            }

            let html = '<div class="list-group list-group-flush">';
            items.forEach(function (item) {
                const timeAgo = formatTimeAgo(item.createdAt);
                const iconMeta = getIconForType(item.type);
                const unreadClass = item.isRead ? "" : "notification-item-unread";
                const safeUrl = sanitizeActionUrl(item.actionUrl);

                html += `
                    <a href="${escapeAttr(safeUrl)}" class="list-group-item list-group-item-action p-3 notification-dropdown-item ${unreadClass}"
                       data-notification-item-id="${item.notificationId}">
                        <div class="d-flex align-items-start gap-2">
                            <div class="notification-avatar flex-shrink-0 mt-1">
                                <span class="badge rounded-circle p-2 ${iconMeta.bg}" style="width: 32px; height: 32px; display: inline-flex; align-items: center; justify-content: center;">
                                    <i class="${iconMeta.icon}" style="font-size: 0.85rem;"></i>
                                </span>
                            </div>
                            <div class="flex-grow-1 min-w-0">
                                <div class="d-flex align-items-center justify-content-between gap-1 mb-1">
                                    <strong class="small text-dark text-truncate d-block" style="max-width: 190px;">${escapeHtml(item.title)}</strong>
                                    <span class="text-muted" style="font-size: 0.7rem;">${timeAgo}</span>
                                </div>
                                <p class="mb-0 text-muted small text-break notification-message-clamp">${escapeHtml(item.message)}</p>
                            </div>
                            ${!item.isRead ? '<span class="notification-unread-dot flex-shrink-0"></span>' : ''}
                        </div>
                    </a>`;
            });
            html += '</div>';
            container.innerHTML = html;

            // Tiklama: once okundu bekle, sonra hedefe yonlendir
            container.querySelectorAll("[data-notification-item-id]").forEach(function (el) {
                el.addEventListener("click", async function (e) {
                    e.preventDefault();
                    var id = el.getAttribute("data-notification-item-id");
                    var targetUrl = el.getAttribute("href");

                    if (id) {
                        try { await markNotificationAsRead(id); } catch (_) { /* sessiz */ }
                    }

                    if (targetUrl && targetUrl !== "javascript:void(0);") {
                        window.location.href = targetUrl;
                    }
                });
            });
        });
    }

    async function markNotificationAsRead(id) {
        try {
            await fetch(`/Notification/read/${id}`, {
                method: "POST",
                headers: {
                    "RequestVerificationToken": getAntiForgeryToken(),
                    "X-Requested-With": "XMLHttpRequest"
                }
            });
            fetchUnreadCount();
        } catch (e) {
            // Sessiz tolerans
        }
    }

    async function markAllAsRead() {
        try {
            updateBadgeElements(0);
            document.querySelectorAll(".notification-dropdown-item, .notification-unread").forEach(function (el) {
                el.classList.remove("notification-item-unread", "notification-unread");
                el.querySelector(".notification-unread-dot")?.remove();
            });

            await fetch("/Notification/read-all", {
                method: "POST",
                headers: {
                    "RequestVerificationToken": getAntiForgeryToken(),
                    "X-Requested-With": "XMLHttpRequest"
                }
            });

            fetchLatestNotifications();
        } catch (e) {
            // Sessiz tolerans
        }
    }

    function escapeHtml(text) {
        if (!text) return "";
        const div = document.createElement("div");
        div.textContent = text;
        return div.innerHTML;
    }

    function escapeAttr(text) {
        if (!text) return "";
        return text.replace(/&/g, "&amp;").replace(/"/g, "&quot;").replace(/'/g, "&#39;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
    }

    function sanitizeActionUrl(url) {
        if (!url || typeof url !== "string") return "javascript:void(0);";
        var trimmed = url.trim();
        if (trimmed.startsWith("/")) return trimmed;
        return "javascript:void(0);";
    }

    function startPolling() {
        stopPolling();
        isPollingActive = true;
        fetchUnreadCount();
        pollingTimer = window.setInterval(function () {
            if (document.visibilityState === "visible") {
                fetchUnreadCount();
            }
        }, POLL_INTERVAL_MS);
    }

    function stopPolling() {
        isPollingActive = false;
        if (pollingTimer) {
            window.clearInterval(pollingTimer);
            pollingTimer = null;
        }
    }

    document.addEventListener("DOMContentLoaded", function () {
        const hubContainers = document.querySelectorAll("[data-notification-hub]");
        if (!hubContainers.length && !document.querySelector(".notification-page-list")) {
            return;
        }

        startPolling();

        // Page Visibility API - Tab arka plandayken gereksiz istekleri durdur, on plana gecince hemen guncelle
        document.addEventListener("visibilitychange", function () {
            if (document.visibilityState === "visible") {
                isPollingActive = true;
                fetchUnreadCount();
            }
        });

        // Dropdown acildiginda son bildirimleri getir
        hubContainers.forEach(function (hub) {
            const toggle = hub.querySelector(".notification-hub-toggle");
            if (toggle) {
                toggle.addEventListener("click", function () {
                    fetchLatestNotifications();
                });
            }

            const readAllBtn = hub.querySelector("[data-notification-read-all]");
            if (readAllBtn) {
                readAllBtn.addEventListener("click", function (e) {
                    e.preventDefault();
                    e.stopPropagation();
                    markAllAsRead();
                });
            }
        });

        // Bildirimler Sayfasi (Index) Butonlari
        document.getElementById("page-mark-all-read-btn")?.addEventListener("click", function (e) {
            e.preventDefault();
            markAllAsRead().then(function () {
                window.location.reload();
            });
        });

        document.querySelectorAll(".page-mark-single-read-btn").forEach(function (btn) {
            btn.addEventListener("click", async function (e) {
                e.preventDefault();
                const id = btn.getAttribute("data-single-read-id");
                if (!id) return;
                btn.disabled = true;
                await markNotificationAsRead(id);
                const item = btn.closest(".list-group-item");
                if (item) {
                    item.classList.remove("notification-unread", "bg-light");
                    item.classList.add("bg-white");
                    item.querySelector(".badge.bg-danger")?.remove();
                    btn.remove();
                }
            });
        });

        document.querySelectorAll(".notification-action-link").forEach(function (link) {
            link.addEventListener("click", function (e) {
                const id = link.getAttribute("data-id");
                if (id) {
                    markNotificationAsRead(id);
                }
            });
        });
    });
})();
