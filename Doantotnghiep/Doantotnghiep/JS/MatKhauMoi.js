document.addEventListener("DOMContentLoaded", function () {
    document.getElementById("btn-CapNhatPass").addEventListener("click", function (e) {
        let isValid = true;

        const oldPass = document.getElementById("oldpass");
        const newPass = document.getElementById("pass");
        const confirmPass = document.getElementById("XacNhanPass");

        const errorOld = document.getElementById("errorOldPass");
        const errorNew = document.getElementById("errorNewPass");
        const errorConfirm = document.getElementById("errorXacNhanPass");

        // Xóa lỗi cũ
        if (errorOld) errorOld.textContent = "";
        if (errorNew) errorNew.textContent = "";
        if (errorConfirm) errorConfirm.textContent = "";

        if (oldPass.value.trim() === "") {
            if (errorOld) errorOld.textContent = "Bạn chưa nhập mật khẩu cũ";
            isValid = false;
        }

        if (newPass.value.trim() === "") {
            if (errorNew) errorNew.textContent = "Bạn chưa nhập mật khẩu mới";
            isValid = false;
        }

        if (confirmPass.value.trim() === "") {
            if (errorConfirm) errorConfirm.textContent = "Bạn chưa xác nhận mật khẩu";
            isValid = false;
        } else if (newPass.value !== confirmPass.value) {
            if (errorConfirm) errorConfirm.textContent = "Mật khẩu xác nhận không khớp";
            isValid = false;
        }

        if (!isValid) {
            e.preventDefault(); // Ngăn submit nếu có lỗi
        }
    });
    document.getElementById("oldpass").addEventListener('input', async function () {
        const pass = this.value;
        const resultContainer = document.getElementById('errorOldPass');
        const id = document.getElementById('user-id')?.value || 0;
        if (pass.length > 0) {
            try {
                const response = await checkPassAvailability(id, pass);
                if (response.isAvailable) {
                    resultContainer.textContent = response.message;  
                    resultContainer.className = 'availability-message success'; 
                } else {
                    resultContainer.textContent = response.message;  // "Tên đăng nhập đã tồn tại"
                    resultContainer.className = 'availability-message error'; // Hiển thị thông báo lỗi
                }
            }
            catch (error) {
                resultContainer.textContent = "Lỗi khi kiểm tra mật khẩu";
                resultContainer.className = 'availability-message error';
            }
        } else {
            resultContainer.textContent = "Nhập thông tin tên đăng nhập"; // Xóa thông báo khi ô nhập rỗng
            resultContainer.className = 'availability-message error';
        }
    });
    document.getElementById("XacNhanPass").addEventListener('input', async function () {
        const passxn = this.value;
        const newpass = document.getElementById("pass").value;
        const resultContainer = document.getElementById('errorXacNhanPass');
        if (newpass.length > 0 && passxn.length > 0) {
            if (passxn === newpass) {
                resultContainer.textContent = "Xác nhận mật khẩu trùng khớp";
                resultContainer.className = 'availability-message success';
            } else {
                resultContainer.textContent = "Xác nhận mật khẩu không trùng khớp";
                resultContainer.className = 'availability-message error';
            }
        } else {
            resultContainer.textContent = "";
            resultContainer.className = 'availability-message error';
        }
    });
    function togglePassword(inputId, iconId) {
        const input = document.getElementById(inputId);
        const icon = document.getElementById(iconId);

        icon.addEventListener("click", function () {
            const isPassword = input.type === "password";
            input.type = isPassword ? "text" : "password";

            // Đổi icon
            icon.classList.toggle("fa-eye");
            icon.classList.toggle("fa-eye-slash");
        });
    }

    togglePassword("oldpass", "eye-icon-old");
    togglePassword("pass", "eye-icon-new");
    togglePassword("XacNhanPass", "eye-icon-renew");

});
async function checkPassAvailability(id, pass) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/MatKhau/KiemTraMatKhau',
            type: 'POST',
            data: { id: id, matkhau: pass },
            success: function (response) {
                resolve(response);
            },
            error: function () {
                reject(false);  // Nếu có lỗi, trả về false
            }
        });
    });
}
