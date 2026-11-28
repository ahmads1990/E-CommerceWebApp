// Oyatsu storefront behaviour: theme toggle, gallery switcher, and add-to-cart from shelf tags.
(function () {
    "use strict";

    // ---------- Theme toggle ----------
    var root = document.documentElement;
    var toggle = document.querySelector("[data-theme-toggle]");

    function currentTheme() {
        if (root.dataset.theme) return root.dataset.theme;
        return window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
    }

    function syncToggle() {
        if (!toggle) return;
        var dark = currentTheme() === "dark";
        toggle.setAttribute("aria-label", dark ? toggle.dataset.labelLight : toggle.dataset.labelDark);
        toggle.querySelector(".bi").className = dark ? "bi bi-sun" : "bi bi-moon";
    }

    if (toggle) {
        toggle.addEventListener("click", function () {
            var next = currentTheme() === "dark" ? "light" : "dark";
            root.dataset.theme = next;
            try { localStorage.setItem("oy-theme", next); } catch (e) { }
            syncToggle();
        });
        syncToggle();
    }

    // ---------- Confirm destructive admin actions ----------
    document.addEventListener("submit", function (event) {
        var form = event.target.closest("form[data-confirm]");
        if (form && !window.confirm(form.dataset.confirm)) event.preventDefault();
    });

    // ---------- Product photo preview (admin form) ----------
    var photoInput = document.querySelector('input[type="file"][name="Photo"]');
    var photoPreview = document.querySelector("[data-photo-preview]");
    if (photoInput && photoPreview) {
        photoInput.addEventListener("change", function () {
            var file = photoInput.files && photoInput.files[0];
            if (!file) return;
            var img = document.createElement("img");
            img.alt = "";
            img.src = URL.createObjectURL(file);
            photoPreview.replaceChildren(img);
        });
    }

    // ---------- PDP Gallery Thumbnails ----------
    document.addEventListener("click", function (event) {
        var thumb = event.target.closest("[data-gallery-thumb]");
        if (!thumb) return;
        var mainImg = document.getElementById("pdp-main-img");
        if (!mainImg) return;
        mainImg.src = thumb.dataset.galleryThumb;
        var container = thumb.closest(".pdp__thumbs");
        if (container) {
            container.querySelectorAll("[data-gallery-thumb]").forEach(function (btn) {
                btn.setAttribute("aria-current", btn === thumb ? "true" : "false");
            });
        }
    });

    // ---------- Add to cart ----------
    var cartCount = document.querySelector("[data-cart-count]");
    var loginUrl = "/Identity/Account/Login";

    function bumpCount() {
        if (!cartCount) return;
        cartCount.textContent = String((parseInt(cartCount.textContent, 10) || 0) + 1);
        var link = cartCount.closest("a");
        if (link && link.dataset.labelTemplate) link.setAttribute("aria-label", link.dataset.labelTemplate.replace("{0}", cartCount.textContent));
        cartCount.classList.add("is-bumped");
        setTimeout(function () { cartCount.classList.remove("is-bumped"); }, 280);
    }

    document.addEventListener("click", function (event) {
        var key = event.target.closest("[data-add-to-cart]");
        if (!key || key.classList.contains("is-busy")) return;

        key.classList.remove("is-added", "is-error");
        key.classList.add("is-busy");

        fetch(key.dataset.addToCart, {
            method: "POST",
            headers: { "X-Requested-With": "XMLHttpRequest", "Accept": "application/json" },
            credentials: "same-origin"
        })
            .then(function (response) {
                // not signed in: cookie auth answers ajax with 401 (or a redirect to the login page)
                if (response.status === 401 || (response.redirected && response.url.indexOf(loginUrl) !== -1)) {
                    window.location.href = loginUrl + "?ReturnUrl=" + encodeURIComponent(window.location.pathname + window.location.search);
                    return null;
                }
                var type = response.headers.get("content-type") || "";
                if (!response.ok || type.indexOf("application/json") === -1) throw new Error("Unexpected response");
                return response.json();
            })
            .then(function (result) {
                if (result === null) return;
                key.classList.remove("is-busy");
                if (result && result.success) {
                    key.classList.add("is-added");
                    bumpCount();
                    setTimeout(function () { key.classList.remove("is-added"); }, 2200);
                } else {
                    throw new Error("Not added");
                }
            })
            .catch(function () {
                key.classList.remove("is-busy");
                key.classList.add("is-error");
                setTimeout(function () { key.classList.remove("is-error"); }, 2600);
            });
    });
})();
