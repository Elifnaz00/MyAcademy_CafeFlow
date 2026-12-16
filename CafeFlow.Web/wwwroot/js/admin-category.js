document.addEventListener("DOMContentLoaded", function () {

    const searchInput = document.getElementById("categorySearch");
    const statusFilter = document.getElementById("statusFilter");
    const counter = document.getElementById("resultCounter");
    const empty = document.getElementById("categoryEmpty");

    const rows = document.querySelectorAll("#categoryRows tr");

    function filterCategories() {

        const search = searchInput.value.trim().toLowerCase();
        const status = statusFilter.value;

        let visibleCount = 0;

        rows.forEach(row => {

            const matchesSearch =
                row.dataset.search.toLowerCase().includes(search);

            const matchesStatus =
                status === "all" ||
                row.dataset.status === status;

            const visible = matchesSearch && matchesStatus;

            row.classList.toggle("d-none", !visible);

            if (visible) {
                visibleCount++;
            }

        });

        counter.textContent =
            `Showing ${visibleCount} categories`;

        empty.classList.toggle("d-none", visibleCount !== 0);

    }

    searchInput.addEventListener("input", filterCategories);
    statusFilter.addEventListener("change", filterCategories);

});