// Sidebar toggle & responsive shell
const sidebarToggle = document.getElementById("sidebar-toggle");
const sidebarBackdrop = document.getElementById("sidebar-backdrop");

function setSidebarOpen(isOpen) {
    document.body.classList.toggle("sidebar-open", isOpen);
    sidebarToggle?.setAttribute("aria-expanded", String(isOpen));
    sidebarToggle?.setAttribute("aria-label", isOpen ? "Cerrar menú" : "Abrir menú");
}

sidebarToggle?.addEventListener("click", () => {
    setSidebarOpen(!document.body.classList.contains("sidebar-open"));
});

sidebarBackdrop?.addEventListener("click", () => setSidebarOpen(false));

document.addEventListener("keydown", event => {
    if (event.key === "Escape") {
        setSidebarOpen(false);
    }
});

// Reusable client-side table search & status filter
function initErpTableFilters() {
    document.querySelectorAll("[data-filter-table]").forEach(table => {
        const tableId = table.getAttribute("data-filter-table");
        const searchInput = document.querySelector(`[data-table-search="${tableId}"]`);
        const statusSelect = document.querySelector(`[data-table-status="${tableId}"]`);
        const countOutput = document.querySelector(`[data-filter-count="${tableId}"]`);
        const emptyRow = table.querySelector("[data-filter-empty]");
        const rows = Array.from(table.querySelectorAll("tbody tr[data-row]"));

        function applyFilters() {
            const query = (searchInput?.value || "").trim().toLowerCase();
            const status = (statusSelect?.value || "").trim().toLowerCase();
            let visibleCount = 0;

            rows.forEach(row => {
                const text = row.textContent.toLowerCase();
                const rowStatus = (row.getAttribute("data-status") || "").toLowerCase();
                const matchesQuery = !query || text.includes(query);
                const matchesStatus = !status || rowStatus === status;
                const show = matchesQuery && matchesStatus;
                row.hidden = !show;
                if (show) visibleCount++;
            });

            if (countOutput) {
                countOutput.textContent = `${visibleCount} de ${rows.length}`;
            }

            if (emptyRow) {
                emptyRow.hidden = rows.length === 0 || visibleCount > 0;
            }
        }

        searchInput?.addEventListener("input", applyFilters);
        statusSelect?.addEventListener("change", applyFilters);
        applyFilters();
    });
}

document.addEventListener("DOMContentLoaded", initErpTableFilters);
