// =========================================================
// Restaurant POS — Dashboard JavaScript
// Scope for this stage: sidebar open/close on small screens.
// Module links are placeholders (#) until each module's
// controller/view is built in later stages.
// =========================================================

document.addEventListener('DOMContentLoaded', function () {

    const sidebar = document.getElementById('sidebar');
    const toggleBtn = document.getElementById('sidebarToggle');

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener('click', function () {
            sidebar.classList.toggle('open');
        });

        // close sidebar when clicking outside it (mobile only)
        document.addEventListener('click', function (e) {
            const isSmallScreen = window.innerWidth <= 900;
            if (!isSmallScreen) return;

            const clickedInsideSidebar = sidebar.contains(e.target);
            const clickedToggle = toggleBtn.contains(e.target);

            if (!clickedInsideSidebar && !clickedToggle) {
                sidebar.classList.remove('open');
            }
        });
    }

});