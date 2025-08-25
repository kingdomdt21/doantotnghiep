document.getElementById('btn-DangKi').addEventListener('click', function (event) {
    var tenDangNhap = document.getElementById('user').value;
    var matKhau = document.getElementById('pass').value;
    var email = document.getElementById('email').value;
    var hoten = document.getElementById('hoten').value;
    var ngaySinh = document.getElementById('day').value;
    var dieuKien = document.getElementById('DieuKien').checked;

    // Reset thông báo lỗi
    document.getElementById('errorTenDangNhap').innerHTML = '';
    document.getElementById('errorEmail').innerHTML = '';
    document.getElementById('errorMatKhau').innerHTML = '';
    document.getElementById('errorHoten').innerHTML = '';
    document.getElementById('errorNgaySinh').innerHTML = '';
    document.getElementById('errorDieuKien').innerHTML = '';

    var hasError = false;

    // Kiểm tra trường tên đăng nhập
    if (tenDangNhap === '') {
        document.getElementById('errorTenDangNhap').innerHTML = 'Vui lòng nhập tên đăng nhập.';
        document.getElementById('errorTenDangNhap').classList.add('show');
        hasError = true;
    }

    // Kiểm tra mật khẩu
    if (matKhau === '') {
        document.getElementById('errorMatKhau').innerHTML = 'Vui lòng nhập mật khẩu.';
        document.getElementById('errorMatKhau').classList.add('show');
        hasError = true;
    }

    // Kiểm tra email
    if (email === '') {
        document.getElementById('errorEmail').innerHTML = 'Vui lòng nhập email.';
        document.getElementById('errorEmail').classList.add('show');
        hasError = true;
    }

    // Kiểm tra ngày sinh
    if (ngaySinh === '') {
        document.getElementById('errorNgaySinh').innerHTML = 'Vui lòng nhập ngày sinh.';
        document.getElementById('errorNgaySinh').classList.add('show');
        hasError = true;
    }

    // Kiểm tra họ tên
    if (hoten === '') {
        document.getElementById('errorHoten').innerHTML = 'Vui lòng nhập họ tên.';
        document.getElementById('errorHoten').classList.add('show');
        hasError = true;
    }

    // Kiểm tra đồng ý điều khoản
    if (!dieuKien) {
        document.getElementById('errorDieuKien').innerHTML = 'Bạn phải đồng ý với Điều khoản sử dụng và chính sách bảo mật.';
        document.getElementById('errorDieuKien').classList.add('show');
        hasError = true;
    }

    // Nếu có lỗi, ngừng việc đăng ký
    if (hasError) {
        event.preventDefault();  // Ngừng hành động đăng ký nếu có lỗi
        return; // Dừng việc tiếp tục kiểm tra
    }
});
function previewImage(event) {
    const file = event.target.files[0];
    const reader = new FileReader();

    reader.onload = function (e) {
        const previewImg = document.getElementById('preview');
        previewImg.src = e.target.result;
        previewImg.style.display = 'block';
    };

    if (file) {
        reader.readAsDataURL(file);
    }
}
function containsVietnamese(str) {
    const vietnameseRegex = /[àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ]/;
    return vietnameseRegex.test(str);
}
document.getElementById('user').addEventListener('input', async function () {
    const username = this.value;
    const resultContainer = document.getElementById('errorTenDangNhap');

    if (containsVietnamese(username)) {
        resultContainer.textContent = "Tên đăng nhập không được phép chứa tiếng Việt";
        resultContainer.className = 'availability-message error';
        return;
    }

    if (username.length > 0) {
        try {
            const response = await checkUsernameAvailability(username);
            if (response.isAvailable) {
                resultContainer.textContent = response.message;  // "Tên đăng nhập có sẵn"
                resultContainer.className = 'availability-message success'; // Hiển thị thông báo thành công
            } else {
                resultContainer.textContent = response.message;  // "Tên đăng nhập đã tồn tại"
                resultContainer.className = 'availability-message error'; // Hiển thị thông báo lỗi
            }
        } catch (error) {
            resultContainer.textContent = "Lỗi khi kiểm tra tên đăng nhập";
            resultContainer.className = 'availability-message error';
        }
    } else {
        resultContainer.textContent = ""; // Xóa thông báo khi ô nhập rỗng
        resultContainer.className = 'availability-message error';
    }
});

// Hàm kiểm tra tên đăng nhập qua Ajax
async function checkUsernameAvailability(username) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/Signup/KiemTraTenDangNhap',
            type: 'POST',
            data: { tendangnhap: username },
            success: function (response) {
                resolve(response);
            },
            error: function () {
                reject(false);  // Nếu có lỗi, trả về false
            }
        });
    });
}
function isValidEmail(email) {
    const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return regex.test(email);
}

document.getElementById('email').addEventListener('input', async function () {
    const mail = this.value;
    const resultContainer = document.getElementById('errorEmail');

    if (containsVietnamese(mail)) {
        resultContainer.textContent = "Email không được phép chứa tiếng Việt";
        resultContainer.className = 'availability-message error';
        return;
    }

    if (!isValidEmail(mail)) {
        resultContainer.textContent = "Email không hợp lệ";  // "Tên đăng nhập đã tồn tại"
        resultContainer.className = 'availability-message error';
    }

    else if (mail.length > 0) {
        try {
            const response = await checkmailAvailability(mail);
            if (response.isAvailable) {
                resultContainer.textContent = response.message;  // "Tên đăng nhập có sẵn"
                resultContainer.className = 'availability-message success'; // Hiển thị thông báo thành công
            } else {
                resultContainer.textContent = response.message;  // "Tên đăng nhập đã tồn tại"
                resultContainer.className = 'availability-message error'; // Hiển thị thông báo lỗi
            }
        } catch (error) {
            resultContainer.textContent = "Lỗi khi kiểm tra email";
            resultContainer.className = 'availability-message error';
        }
    } else {
        resultContainer.textContent = "";
        resultContainer.className = 'availability-message error';
    }
});

// Hàm kiểm tra tên đăng nhập qua Ajax
async function checkmailAvailability(mail) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/Signup/KiemTraEmail',
            type: 'POST',
            data: { email: mail },
            success: function (response) {
                resolve(response);
            },
            error: function () {
                reject(false);  // Nếu có lỗi, trả về false
            }
        });
    });
}
document.addEventListener("DOMContentLoaded", function () {
    const input = document.getElementById('pass');
    const icon = document.getElementById('eye-icon');

    if (input && icon) {
        icon.addEventListener("click", function () {
            const isPassword = input.type === "password";
            input.type = isPassword ? "text" : "password";

            // Đổi icon
            icon.classList.toggle("fa-eye");
            icon.classList.toggle("fa-eye-slash");
        });
    }
});