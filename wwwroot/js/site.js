(() => {
    const body = document.body;
    const menuButton = document.querySelector(".menu-toggle");
    const sideNav = document.getElementById("site-navigation");
    const navScrim = document.querySelector(".nav-scrim");

    const closeMenu = () => {
        body.classList.remove("nav-open");
        menuButton?.setAttribute("aria-expanded", "false");
        menuButton?.setAttribute("aria-label", "Open navigation");
    };

    menuButton?.addEventListener("click", () => {
        const isOpen = body.classList.toggle("nav-open");
        menuButton.setAttribute("aria-expanded", String(isOpen));
        menuButton.setAttribute("aria-label", isOpen ? "Close navigation" : "Open navigation");
    });

    navScrim?.addEventListener("click", closeMenu);
    sideNav?.querySelectorAll("a").forEach((link) => link.addEventListener("click", closeMenu));

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") {
            closeMenu();
        }

        const search = document.getElementById("student-search");
        if (event.key === "/" && search && document.activeElement !== search && !event.ctrlKey && !event.metaKey) {
            event.preventDefault();
            search.focus();
        }
    });

    const search = document.getElementById("student-search");
    const rows = Array.from(document.querySelectorAll(".student-row"));
    const emptyState = document.getElementById("student-empty");
    const visibleCount = document.getElementById("visible-student-count");

    search?.addEventListener("input", () => {
        const query = search.value.trim().toLocaleLowerCase();
        let visible = 0;

        rows.forEach((row) => {
            const matches = row.textContent.toLocaleLowerCase().includes(query);
            row.hidden = !matches;
            if (matches) visible += 1;
        });

        if (visibleCount) visibleCount.textContent = String(visible);
        if (emptyState) emptyState.hidden = visible !== 0;
    });
})();
