$(document).ready(function () {

    $("#registerForm").on("submit", function (e) {
        e.preventDefault();
        userRegister();
    });

    // Enter tuşu ile kayıt
    $("#tbFirstName, #tbLastName, #tbEmail, #tbPhone, #tbPassword, #tbPasswordRepeat").on("keypress", function (e) {
        if (e.which === 13) {
            e.preventDefault();
            userRegister();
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
    $("#tbFirstName").on("blur", function () {
        validateFirstName();
    });

    $("#tbLastName").on("blur", function () {
        validateLastName();
    });

    $("#tbEmail").on("blur", function () {
        validateEmail();
    });

    $("#tbPhone").on("blur", function () {
        validatePhone();
    });

    $("#tbPassword").on("blur", function () {
        validatePassword();
    });

    $("#tbPasswordRepeat").on("blur", function () {
        validatePasswordRepeat();
    });
});

function userRegister() {

    if (!validateForm()) {
        return false;
    }

    var firstName = $("#tbFirstName").val().trim();
    var lastName = $("#tbLastName").val().trim();
    var email = $("#tbEmail").val().trim();
    var phone = $("#tbPhone").val().trim();
    var password = $("#tbPassword").val().trim();
    var acceptedUserAgreement = $("#cbUserAgreement").is(":checked");
    var acceptedPrivacyPolicy = $("#cbPrivacyPolicy").is(":checked");

    toggleLoadingState(true);
    hideAlerts();

    $.ajax({
        url: '/Register/UserRegister',
        type: 'POST',
        dataType: 'json',
        data: {
            "firstName": firstName,
            "lastName": lastName,
            "email": email,
            "phone": phone,
            "password": password,
            "acceptedUserAgreement": acceptedUserAgreement,
            "acceptedPrivacyPolicy": acceptedPrivacyPolicy
        },
        success: function (data) {
            toggleLoadingState(false);

            if (data.status) {
                showSuccess("Kayıt işlemi başarılı! Giriş sayfasına yönlendiriliyorsunuz...");


                setTimeout(function () {
                    window.location.href = "/Login/Index";
                }, 2000);
            } else {
                showError(data.message || "Kayıt işlemi sırasında bir hata oluştu.");
            }
        },
        error: function (xhr, status, error) {
            toggleLoadingState(false);

            let errorMessage = "Bir hata oluştu. Lütfen tekrar deneyin.";

            if (xhr.status === 400) {
                errorMessage = "Girmiş olduğunuz bilgileri kontrol ederek tekrar deneyiniz.";
            } else if (xhr.status === 500) {
                errorMessage = "Sunucu hatası. Lütfen daha sonra tekrar deneyin.";
            } else if (xhr.status === 0) {
                errorMessage = "Bağlantı hatası. İnternet bağlantınızı kontrol edin.";
            }

            showError(errorMessage);
        },
        timeout: 15000
    });
}

// Doğrulama Fonksiyonları 
function validateForm() {
    let isValid = true;


    if (!validateFirstName()) {
        isValid = false;
    }
    if (!validateLastName()) {
        isValid = false;
    }
    if (!validateEmail()) {
        isValid = false;
    }
    // Telefon alanı boş bırakılabilir, bu yüzden validatePhone() false döndürmezse sorun yok.
    validatePhone();

    if (!validatePassword()) {
        isValid = false;
    }
    if (!validatePasswordRepeat()) {
        isValid = false;
    }
    if (!validateAgreements()) {
        isValid = false;
    }
    if (!validateRecaptcha()) {
        isValid = false;
    }

    return isValid;
}

function validateFirstName() {
    const firstName = $("#tbFirstName").val().trim();
    const firstNameField = $("#tbFirstName");

    if (!firstName) {
        setFieldError(firstNameField, "Ad alanı boş bırakılamaz.");
        return false;
    }
    if (firstName.length < 2) {
        setFieldError(firstNameField, "Ad en az 2 karakter olmalıdır.");
        return false;
    }
    if (!/^[a-zA-ZğüşıöçĞÜŞIÖÇ\s]+$/.test(firstName)) {
        setFieldError(firstNameField, "Ad alanında sadece harf kullanabilirsiniz.");
        return false;
    }

    setFieldSuccess(firstNameField);
    return true;
}

function validateLastName() {
    const lastName = $("#tbLastName").val().trim();
    const lastNameField = $("#tbLastName");

    if (!lastName) {
        setFieldError(lastNameField, "Soyad alanı boş bırakılamaz.");
        return false;
    }
    if (lastName.length < 2) {
        setFieldError(lastNameField, "Soyad en az 2 karakter olmalıdır.");
        return false;
    }
    if (!/^[a-zA-ZğüşıöçĞÜŞIÖÇ\s]+$/.test(lastName)) {
        setFieldError(lastNameField, "Soyad alanında sadece harf kullanabilirsiniz.");
        return false;
    }

    setFieldSuccess(lastNameField);
    return true;
}

function validateEmail() {
    const email = $("#tbEmail").val().trim();
    const emailField = $("#tbEmail");

    if (!email) {
        setFieldError(emailField, "E-posta adresi boş bırakılamaz.");
        return false;
    }
    const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    if (!emailRegex.test(email)) {
        setFieldError(emailField, "Geçerli bir e-posta adresi giriniz.");
        return false;
    }

    setFieldSuccess(emailField);
    return true;
}

function validatePhone() {
    const phone = $("#tbPhone").val().trim();
    const phoneField = $("#tbPhone");

    if (phone && phone.length > 0) {
        const phoneRegex = /^[0-9\s\-\+\(\)]+$/;
        if (!phoneRegex.test(phone)) {
            setFieldError(phoneField, "Geçerli bir telefon numarası giriniz.");
            return false;
        }
        if (phone.replace(/[\s\-\+\(\)]/g, '').length < 10) {
            setFieldError(phoneField, "Telefon numarası en az 10 haneli olmalıdır.");
            return false;
        }
    }
    // Telefon alanı boş bırakılabilir, geçerliyse veya boşsa true döner.
    setFieldSuccess(phoneField);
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
    if (password.length > 50) {
        setFieldError(passwordField, "Şifre en fazla 50 karakter olmalıdır.");
        return false;
    }

    setFieldSuccess(passwordField);
    return true;
}

function validatePasswordRepeat() {
    const password = $("#tbPassword").val().trim();
    const passwordRepeat = $("#tbPasswordRepeat").val().trim();
    const passwordRepeatField = $("#tbPasswordRepeat");

    if (!passwordRepeat) {
        setFieldError(passwordRepeatField, "Şifre tekrar alanı boş bırakılamaz.");
        return false;
    }
    if (password !== passwordRepeat) {
        setFieldError(passwordRepeatField, "Şifreler eşleşmiyor.");
        return false;
    }

    setFieldSuccess(passwordRepeatField);
    return true;
}

function validateAgreements() {
    const userAgreement = $("#cbUserAgreement").is(":checked");
    const privacyPolicy = $("#cbPrivacyPolicy").is(":checked");

    if (!userAgreement) {
        showError("Kullanıcı sözleşmesini kabul etmelisiniz.");
        return false;
    }
    if (!privacyPolicy) {
        showError("Aydınlatma metnini kabul etmelisiniz.");
        return false;
    }
    return true;
}

function validateRecaptcha() {
    const recaptcha = $("#cbRecaptcha").is(":checked");

    if (!recaptcha) {
        showError("Lütfen robot olmadığınızı doğrulayın.");
        return false;
    }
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
    const btnRegister = $("#btnRegister");
    const btnText = $("#btnText");
    const btnSpinner = $("#btnSpinner");

    if (isLoading) {
        btnRegister.prop("disabled", true);
        btnText.text("Kayıt yapılıyor...");
        btnSpinner.removeClass("d-none");
    } else {
        btnRegister.prop("disabled", false);
        btnText.text("Üye Ol");
        btnSpinner.addClass("d-none");
    }
}

function showError(message) {
    $("#errorMessage").text(message);
    $("#errorAlert").removeClass("d-none");
    $("#successAlert").addClass("d-none");


    $('html, body').animate({ scrollTop: 0 }, 300);


    setTimeout(hideAlerts, 7000);
}

function showSuccess(message) {
    $("#successMessage").text(message);
    $("#successAlert").removeClass("d-none");
    $("#errorAlert").addClass("d-none");

    $('html, body').animate({ scrollTop: 0 }, 300);
}

function hideAlerts() {
    $("#errorAlert").addClass("d-none");
    $("#successAlert").addClass("d-none");
}

function googleRegister() {
    // Google OAuth implementasyonu buraya eklenecek!!
    alert("Google ile kayıt özelliği henüz aktif değil.");
}