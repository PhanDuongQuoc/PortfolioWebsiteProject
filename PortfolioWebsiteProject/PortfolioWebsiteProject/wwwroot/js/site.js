document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll("[data-toggle-password]").forEach(function (button) {
        button.addEventListener("click", function () {
            var wrap = button.closest(".auth-input-wrap");
            if (!wrap) {
                return;
            }
            var input = wrap.querySelector("input");
            if (!input) {
                return;
            }
            var isPassword = input.type === "password";
            input.type = isPassword ? "text" : "password";
            var icon = button.querySelector("i");
            if (icon) {
                icon.classList.toggle("fa-eye", isPassword);
                icon.classList.toggle("fa-eye-slash", !isPassword);
            }
        });
    });

    var themeToggle = document.getElementById("themeToggleBtn");
    if (themeToggle) {
        themeToggle.addEventListener("click", function () {
            document.body.classList.toggle("is-high-contrast");
        });
    }

    document.querySelectorAll("[data-projects-collapse-trigger]").forEach(function (trigger) {
        trigger.addEventListener("click", function () {
            var box = trigger.closest("[data-projects-collapse]");
            if (!box) {
                return;
            }
            var isOpen = box.classList.toggle("is-open");
            trigger.setAttribute("aria-expanded", isOpen ? "true" : "false");
        });
    });
});
