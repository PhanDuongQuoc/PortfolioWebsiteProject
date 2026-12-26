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
            input.type = input.type === "password" ? "text" : "password";
        });
    });

    var themeToggle = document.getElementById("themeToggleBtn");
    if (themeToggle) {
        themeToggle.addEventListener("click", function () {
            document.body.classList.toggle("is-high-contrast");
        });
    }

    function setItemState(item, open) {
        item.classList.toggle("is-open", open);
        var trigger = item.querySelector("[data-collapse-trigger]");
        if (trigger) {
            trigger.setAttribute("aria-expanded", open ? "true" : "false");
        }
    }

    function syncExpandAllLabel() {
        var toggleAllBtn = document.querySelector("[data-collapse-all]");
        if (!toggleAllBtn) {
            return;
        }
        var items = Array.from(document.querySelectorAll("[data-collapse-item]"));
        var allOpen = items.length > 0 && items.every(function (item) {
            return item.classList.contains("is-open");
        });
        toggleAllBtn.textContent = allOpen ? "Collapse all" : "Expand all";
    }

    document.querySelectorAll("[data-collapse-trigger]").forEach(function (trigger) {
        trigger.addEventListener("click", function () {
            var item = trigger.closest("[data-collapse-item]");
            if (!item) {
                return;
            }
            var willOpen = !item.classList.contains("is-open");
            setItemState(item, willOpen);
            syncExpandAllLabel();
        });
    });

    var toggleAllBtn = document.querySelector("[data-collapse-all]");
    if (toggleAllBtn) {
        syncExpandAllLabel();
        toggleAllBtn.addEventListener("click", function () {
            var items = Array.from(document.querySelectorAll("[data-collapse-item]"));
            var allOpen = items.every(function (item) {
                return item.classList.contains("is-open");
            });
            items.forEach(function (item) {
                setItemState(item, !allOpen);
            });
            syncExpandAllLabel();
        });
    }
});
