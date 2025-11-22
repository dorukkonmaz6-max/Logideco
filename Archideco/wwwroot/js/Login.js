$(document).ready(function () {
    // Form submit event'i
    $("#loginForm").on("submit", function (e) {
        e.preventDefault();
        userLogin();
    });

    // Enter tuşu ile giriş
    $("#tbEmail, #tbPassword").on("keypress", function (e) {
        if (e.which === 13) {
            e.preventDefault();
            userLogin();
        }
    });

    // Şifre göster/gizle
    $("#togglePassword").on("click", function () {
        const passwordField = $("#tbPassword");
        const toggleIcon = $("#togglePasswordIcon");

        if (passwordField.attr("type") === "password") {
            passwordField.attr("type", "text");
            toggleIcon.removeClass("fa-eye").addClass("fa-eye-slash");
        } else {
            passwordField.attr("type", "password");
            toggleIcon.removeClass("fa-eye-slash").addClass("fa-eye");
        }
    });

    // Input validation
    $("#tbEmail").on("blur", function () {
        validateEmail();
    });

    $("#tbPassword").on("blur", function () {
        validatePassword();
    });

    // Sayfa yüklendiğinde hatırlanan e-postayı yükle
    const rememberedEmail = localStorage.getItem("rememberedEmail");
    if (rememberedEmail) {
        $("#tbEmail").val(rememberedEmail);
        $("#rememberMe").prop("checked", true);
    }
});

function userLogin() {
    // Validasyon kontrolü
    if (!validateForm()) {
        return false;
    }

    var _userName = $("#tbEmail").val().trim();
    var _password = $("#tbPassword").val().trim();

    // Loading durumu başlat
    toggleLoadingState(true);
    hideAlerts();

    $.ajax({
        url: '/Login/UserLogin',
        type: 'POST',
        dataType: 'json',
        data: {
            "_userName": _userName,
            "_password": _password
        },
        success: function (data) {
            toggleLoadingState(false);

            if (data.status) {
                showSuccess("Giriş başarılı! Ana sayfaya yönlendiriliyorsunuz...");

                // Remember me kontrolü
                if ($("#rememberMe").is(":checked")) {
                    localStorage.setItem("rememberedEmail", _userName);
                } else {
                    localStorage.removeItem("rememberedEmail");
                }

                // 1.5 saniye sonra Home/Index'e yönlendir
                setTimeout(function () {
                    window.location.href = "/Home/Index";
                }, 1500);
            } else {
                showError(data.message || "Giriş yapılırken bir hata oluştu.");
            }
        },
        error: function (xhr, status, error) {
            toggleLoadingState(false);

            let errorMessage = "Bir hata oluştu. Lütfen tekrar deneyin.";

            if (xhr.status === 400) {
                errorMessage = "Kullanıcı bilgilerinizi kontrol ederek tekrar deneyiniz.";
            } else if (xhr.status === 500) {
                errorMessage = "Sunucu hatası. Lütfen daha sonra tekrar deneyin.";
            } else if (xhr.status === 0) {
                errorMessage = "Bağlantı hatası. İnternet bağlantınızı kontrol edin.";
            }

            showError(errorMessage);
        },
        timeout: 10000
    });
}

function validateForm() {
    let isValid = true;

    if (!validateEmail()) {
        isValid = false;
    }

    if (!validatePassword()) {
        isValid = false;
    }

    return isValid;
}

function validateEmail() {
    const email = $("#tbEmail").val().trim();
    const emailField = $("#tbEmail");

    if (!email) {
        setFieldError(emailField, "E-posta adresi boş bırakılamaz.");
        return false;
    }

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(email)) {
        setFieldError(emailField, "Geçerli bir e-posta adresi giriniz.");
        return false;
    }

    setFieldSuccess(emailField);
    return true;
}

function validatePassword() {
    const password = $("#tbPassword").val().trim();
    const passwordField = $("#tbPassword");

    if (!password) {
        setFieldError(passwordField, "Şifre alanı boş bırakılamaz.");
        return false;
    }

    if (password.length < 6) {
        setFieldError(passwordField, "Şifre en az 6 karakter olmalıdır.");
        return false;
    }

    setFieldSuccess(passwordField);
    return true;
}

function setFieldError(field, message) {
    field.removeClass("is-valid").addClass("is-invalid");
    field.siblings(".invalid-feedback").text(message);
}

function setFieldSuccess(field) {
    field.removeClass("is-invalid");
}

function toggleLoadingState(isLoading) {
    const btnLogin = $("#btnLogin");
    const btnText = $("#btnText");
    const btnSpinner = $("#btnSpinner");

    if (isLoading) {
        btnLogin.prop("disabled", true);
        btnText.text("Giriş yapılıyor...");
        btnSpinner.removeClass("d-none");
    } else {
        btnLogin.prop("disabled", false);
        btnText.text("Giriş Yap");
        btnSpinner.addClass("d-none");
    }
}

function showError(message) {
    $("#errorMessage").text(message);
    $("#errorAlert").removeClass("d-none");
    $("#successAlert").addClass("d-none");


    setTimeout(hideAlerts, 5000);
}

function showSuccess(message) {
    $("#successMessage").text(message);
    $("#successAlert").removeClass("d-none");
    $("#errorAlert").addClass("d-none");
}

function hideAlerts() {
    $("#errorAlert").addClass("d-none");
    $("#successAlert").addClass("d-none");
}

function googleLogin() {
    // Google OAuth implementasyonu buraya eklenecek!!!
    alert("Google ile giriş özelliği henüz aktif değil.");
}