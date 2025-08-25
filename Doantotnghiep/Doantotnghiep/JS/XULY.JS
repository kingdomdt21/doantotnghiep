document.addEventListener("DOMContentLoaded", function () {
    const searchInput = document.getElementById("timKiemTu");
    const table = document.getElementById("bangDaHoc");
    const rows = table.getElementsByTagName("tr");

    searchInput.addEventListener("keyup", function () {
        const filter = searchInput.value.toLowerCase();

        // Bắt đầu từ hàng thứ 1 để bỏ qua tiêu đề
        for (let i = 1; i < rows.length; i++) {
            const cells = rows[i].getElementsByTagName("td");
            let rowContainsSearchTerm = false;

            // Kiểm tra từng ô trong hàng
            for (let j = 0; j < cells.length; j++) {
                const cell = cells[j];
                if (cell) {
                    const cellText = cell.textContent || cell.innerText;
                    if (cellText.toLowerCase().indexOf(filter) > -1) {
                        rowContainsSearchTerm = true;
                        break; // Nếu tìm thấy, không cần kiểm tra các ô còn lại
                    }
                }
            }

            // Hiện hoặc ẩn hàng dựa trên kết quả tìm kiếm
            if (rowContainsSearchTerm) {
                rows[i].style.display = ""; // Hiện hàng
            } else {
                rows[i].style.display = "none"; // Ẩn hàng
            }
        }
    });
});

document.addEventListener("DOMContentLoaded", function () {
    // Lắng nghe sự kiện click cho tất cả các nút xóa
    document.querySelectorAll(".reset").forEach(function (button) {
        button.addEventListener("click", function () {
            const ghiChuId = button.getAttribute("data-id"); // Lấy ID của GhiChuTuVung từ data-id
            const action = button.getAttribute("data-action"); // Lấy action từ data-action

            // Xác nhận với người dùng trước khi xóa
            if (confirm("Bạn có chắc chắn muốn xóa ghi chú này không?")) {
                const url = `/GhiChu/${action}/${ghiChuId}`; // Xác định URL


                // Gửi yêu cầu xóa đến Controller
                fetch(url, {
                    method: "POST"
                })
                    .then(response => {
                        if (response.ok) {
                            // Nếu xóa thành công, xóa dòng khỏi bảng
                            button.closest('tr').remove();
                            alert("✅ Ghi chú đã được xóa!");
                        } else {
                            throw new Error("Lỗi khi xóa ghi chú.");
                        }
                    })
                    .catch(err => {
                        console.error("❌ Lỗi:", err);
                        alert("❌ Có lỗi xảy ra khi xóa ghi chú.");
                    });
            }
        });
    });
});
