document.addEventListener("DOMContentLoaded", function () {

    const toggle = document.getElementById("sidebarToggle");
    const backdrop = document.getElementById("admBackdrop");

    toggle?.addEventListener("click", function () {

        if (window.innerWidth < 992) {
            document.body.classList.toggle("adm-mobile-open");
        } else {
            document.body.classList.toggle("adm-collapsed");
        }

    });

    backdrop?.addEventListener("click", function () {

        document.body.classList.remove("adm-mobile-open");

    });

});