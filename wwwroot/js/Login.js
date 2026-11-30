// =========================================================
// Restaurant POS — Login Page JavaScript
// Scope for this stage: Show/Hide password + basic UI-only
// validation. NO real authentication logic here.
// =========================================================

document.addEventListener('DOMContentLoaded', function () {

    // ---------- Show / Hide Password ----------
    const toggleBtn = document.getElementById('togglePassword');
    const passwordInput = document.getElementById('password');
    const toggleIcon = document.getElementById('toggleIcon');

    if (toggleBtn && passwordInput && toggleIcon) {
        toggleBtn.addEventListener('click', function () {
            const isHidden = passwordInput.type === 'password';

            passwordInput.type = isHidden ? 'text' : 'password';

            toggleIcon.classList.toggle('bi-eye', !isHidden);
            toggleIcon.classList.toggle('bi-eye-slash', isHidden);

            toggleBtn.setAttribute(
                'aria-label',
                isHidden ? 'Hide password' : 'Show password'
            );
        });
    }

    // ---------- Basic client-side validation (UI only) ----------
    // This just gives immediate visual feedback. Real
    // authentication/validation will happen server-side
    // once the backend stage is implemented.
    const form = document.getElementById('loginForm');
    const usernameInput = document.getElementById('username');

    if (form) {
        form.addEventListener('submit', function (e) {
            e.preventDefault();

            let isValid = true;

            isValid = validateField(usernameInput) && isValid;
            isValid = validateField(passwordInput) && isValid;

            if (isValid) {
                // Placeholder only — actual login submission
                // will be wired up once AccountController has
                // a real POST /Account/Login action.
                console.log('Login form is valid. Ready to submit to backend.');
            }
        });

        // clear error state as the user types
        [usernameInput, passwordInput].forEach(function (input) {
            if (!input) return;
            input.addEventListener('input', function () {
                if (input.value.trim() !== '') {
                    input.closest('.form-group').classList.remove('has-error');
                }
            });
        });
    }

    function validateField(input) {
        if (!input) return true;
        const group = input.closest('.form-group');
        const isEmpty = input.value.trim() === '';

        if (isEmpty) {
            group.classList.add('has-error');
        } else {
            group.classList.remove('has-error');
        }

        return !isEmpty;
    }
});