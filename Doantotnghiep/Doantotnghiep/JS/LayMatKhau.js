document.addEventListener("DOMContentLoaded", function () {
    document.querySelector("form").addEventListener("submit", function (e) {
        const emailInput = document.getElementById("email");
        const errorSpan = document.getElementById("errorEmail");
        if (emailInput.value.trim() === "") {
            e.preventDefault(); // Ngăn không cho gửi form
            errorSpan.textContent = "Bạn chưa nhập email.";
        } else {
            errorSpan.textContent = ""; // Xóa thông báo nếu đã nhập
        }
    });
    function containsVietnamese(str) {
        const vietnameseRegex = /[àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ]/;
        return vietnameseRegex.test(str);
    }
    function isValidEmail(email) {
        const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return regex.test(email);
    }

    document.getElementById('email').addEventListener('input', async function () {
        const mail = this.value;
        const resultContainer = document.getElementById('errorEmail');
        if (mail.length == 0) {
            resultContainer.textContent = "";
            resultContainer.className = 'availability-message error';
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
                const response = await checkmailAvailability(mail);
                if (response.isAvailable) {
                    resultContainer.textContent = response.message;  // "Tên đăng nhập có sẵn"
                    resultContainer.className = 'availability-message error'; // Hiển thị thông báo thành công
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
});
async function checkmailAvailability(mail) {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: '/MatKhau/KiemTraEmail',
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