
document.addEventListener("DOMContentLoaded", function () {

    // Automatically close the mobile navigation
    // after a navigation link is selected.

    const navigationLinks = document.querySelectorAll(
        "#mainNavigation .nav-link"
    );

    const navigationMenu = document.getElementById(
        "mainNavigation"
    );

    navigationLinks.forEach(function (link) {

        link.addEventListener("click", function () {

            if (
                window.innerWidth < 992 &&
                navigationMenu.classList.contains("show")
            ) {
                const collapse = bootstrap.Collapse
                    .getOrCreateInstance(navigationMenu);

                collapse.hide();
            }

        });

    });

    // Display the current year in the footer.
    const yearElement = document.getElementById("currentYear");

    if (yearElement) {
        yearElement.textContent = new Date().getFullYear();
    }

});
