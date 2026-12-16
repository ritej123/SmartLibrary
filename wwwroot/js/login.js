(() => {
    const toggle = document.querySelector("[data-password-toggle]");
    const password = document.querySelector("input[name='Password']");

    if (toggle && password) {
        toggle.addEventListener("click", () => {
            const shouldShow = password.type === "password";
            password.type = shouldShow ? "text" : "password";
            toggle.setAttribute("aria-label", shouldShow ? "Masquer le mot de passe" : "Afficher le mot de passe");
            const icon = toggle.querySelector("i");
            if (icon) {
                icon.classList.toggle("ph-eye", !shouldShow);
                icon.classList.toggle("ph-eye-slash", shouldShow);
            }
        });
    }

    const form = document.querySelector(".login-form");
    const submitButton = form?.querySelector(".login-submit-button");
    if (form && submitButton) {
        form.addEventListener("submit", () => {
            if (!form.checkValidity()) {
                return;
            }

            submitButton.classList.add("is-loading");
            submitButton.disabled = true;
            submitButton.setAttribute("aria-busy", "true");
        });
    }
})();
