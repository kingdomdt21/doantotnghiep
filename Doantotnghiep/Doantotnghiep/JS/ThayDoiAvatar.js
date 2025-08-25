function previewImage(event) {
    const file = event.target.files[0];
    const reader = new FileReader();

    reader.onload = function(e) {
        const profileImg = document.getElementById('profile-img');
        profileImg.src = e.target.result;
    }

    reader.readAsDataURL(file);
}
document.addEventListener("DOMContentLoaded", function () {
    const originalUsername = document.getElementById('user').value; // Lưu giá trị ban đầu của tên đăng nhập
    const originalEmail = document.getElementById('email').value;
    function containsVietnamese(str) {
        const vietnameseRegex = /[àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ]/;
        return vietnameseRegex.test(str);
    }
    // Kiểm tra tên đăng nhập
    document.getElementById('user').addEventListener('input', async function () {
        const username = this.value;
        const resultContainer = document.getElementById('errorTenDangNhap');
        const id = document.getElementById('user-id')?.value || 0;

        if (username === originalUsername) {
            resultContainer.textContent = ""; // Không hiển thị gì nếu không thay đổi
            resultContainer.className = '';  // Không thay đổi kiểu
            return;
        }

        if (containsVietnamese(username)) {
            resultContainer.textContent = "Tên đăng nhập không được phép chứa tiếng Việt";
            resultContainer.className = 'availability-message error';
            return;
        }

        if (username.length > 0) {
            try {
                const response = await checkUsernameAvailability(id, username);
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
            resultContainer.textContent = "Nhập thông tin tên đăng nhập"; // Xóa thông báo khi ô nhập rỗng
            resultContainer.className = 'availability-message error';
        }
    });

    // Kiểm tra email
    document.getElementById('email').addEventListener('input', async function () {
        const mail = this.value;
        const resultContainer = document.getElementById('errorEmail');
        const id = document.getElementById('user-id')?.value || 0; // giả sử có input hidden tên user-id

        if (mail === originalEmail) {
            resultContainer.textContent = ""; // Không hiển thị gì nếu không thay đổi
            resultContainer.className = '';  // Không thay đổi kiểu
            return;
        }

        if (containsVietnamese(mail)) {
            resultContainer.textContent = "Email không được phép chứa tiếng Việt";
            resultContainer.className = 'availability-message error';
            return;
        }

        if (!isValidEmail(mail)) {
            resultContainer.textContent = "Email không hợp lệ";
            resultContainer.className = 'availability-message error';
        }
        else if (mail.length > 0) {
            try {
                const response = await checkmailAvailability(id, mail);
                if (response.isAvailable) {
                    resultContainer.textContent = response.message;
                    resultContainer.className = 'availability-message success';
                } else {
                    resultContainer.textContent = response.message;
                    resultContainer.className = 'availability-message error';
                }
            } catch (error) {
                resultContainer.textContent = "Lỗi khi kiểm tra email";
                resultContainer.className = 'availability-message error';
            }
        } else {
            resultContainer.textContent = "Nhập thông tin email";
            resultContainer.className = 'availability-message error';
        }
    });
});

    // Hàm kiểm tra tên đăng nhập qua Ajax
    async function checkUsernameAvailability(id, username) {
        return new Promise((resolve, reject) => {
            $.ajax({
                url: '/Trangchu/KiemTraTenDangNhap',
                type: 'POST',
                data: { id: id, tendangnhap: username },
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
    async function checkmailAvailability(id, mail) {
        return new Promise((resolve, reject) => {
            $.ajax({
                url: '/Trangchu/KiemTraEmail',
                type: 'POST',
                data: { id: id, email: mail },
                success: function (response) {
                    resolve(response);
                },
                error: function () {
                    reject(false);
                }
            });
        });
    }
