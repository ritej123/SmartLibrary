(() => {
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll(".rose-nav-link").forEach((link) => {
        const href = (link.getAttribute("href") ?? "").toLowerCase();
        if (!href) {
            return;
        }
        const isHome = href === "/" || href === "/home" || href === "/home/index";
        const matches = isHome
            ? currentPath === "/" || currentPath === "/home" || currentPath === "/home/index"
            : currentPath === href || currentPath.startsWith(`${href}/`);
        link.classList.toggle("is-active", matches);
    });

    const scopes = document.querySelectorAll("[data-filter-scope]");

    scopes.forEach((scope) => {
        const searchInput = scope.querySelector("[data-live-search]");
        const filterPills = scope.querySelectorAll("[data-status-filter]");
        const viewButtons = scope.querySelectorAll("[data-view-mode]");
        const viewPanels = scope.querySelectorAll("[data-view-panel]");
        const countBadge = scope.querySelector("[data-result-count]");
        const emptyMessage = scope.querySelector("[data-empty-filter]");

        let activeStatus = "all";
        let activeView = "grid";

        const applyFilters = () => {
            const query = (searchInput?.value ?? "").trim().toLowerCase();
            const items = scope.querySelectorAll("[data-filter-item]");
            const visibleByPanel = new Map();

            items.forEach((item) => {
                const status = item.dataset.status ?? "all";
                const haystack = item.dataset.search ?? "";
                const matchesStatus = activeStatus === "all" || status === activeStatus;
                const matchesQuery = query.length === 0 || haystack.includes(query);
                const isVisible = matchesStatus && matchesQuery;

                item.classList.toggle("d-none", !isVisible);

                const panel = item.closest("[data-view-panel]")?.dataset.viewPanel ?? "default";
                visibleByPanel.set(panel, (visibleByPanel.get(panel) ?? 0) + (isVisible ? 1 : 0));
            });

            const activePanelCount = visibleByPanel.has(activeView)
                ? visibleByPanel.get(activeView)
                : (visibleByPanel.get("default") ?? 0);

            if (countBadge) {
                countBadge.textContent = String(activePanelCount);
            }
            if (emptyMessage) {
                emptyMessage.classList.toggle("d-none", activePanelCount > 0);
            }
        };

        searchInput?.addEventListener("input", applyFilters);

        filterPills.forEach((pill) => {
            pill.addEventListener("click", () => {
                activeStatus = pill.dataset.statusFilter ?? "all";
                filterPills.forEach((btn) => btn.classList.toggle("is-active", btn === pill));
                applyFilters();
            });
        });

        viewButtons.forEach((btn) => {
            btn.addEventListener("click", () => {
                activeView = btn.dataset.viewMode ?? "grid";
                viewButtons.forEach((b) => b.classList.toggle("is-active", b === btn));
                viewPanels.forEach((panel) => {
                    panel.classList.toggle("d-none", panel.dataset.viewPanel !== activeView);
                });
                applyFilters();
            });
        });
    });
})();
