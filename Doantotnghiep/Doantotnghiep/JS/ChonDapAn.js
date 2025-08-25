let dapAnDaChon = null;
let currentQuestionIndex = 0;
let countdown = null;

let danhSachDaHoc = [];
let soCauHoanThanh = 0;

// Khi trang tải
window.onload = function () {
    const timeContainer = document.querySelector('[data-time]');
    const totalSeconds = parseInt(timeContainer.getAttribute('data-time'));
    const timeRemainingEl = document.getElementById("timeRemaining");
    const timerFill = document.getElementById("timerFill");

    let secondsLeft = totalSeconds;

    countdown = setInterval(() => {
        secondsLeft--;

        // Cập nhật phần trăm độ dài thanh thời gian
        const percent = ((totalSeconds - secondsLeft) / totalSeconds) * 100;
        timerFill.style.width = percent + "%";
        if (percent < 33) {
            timerFill.style.backgroundColor = "#4caf50"; // xanh
        } else if (percent < 66) {
            timerFill.style.backgroundColor = "#ffc107"; // vàng
        } else if (percent < 99) {
            timerFill.style.backgroundColor = "#ff9800"; // cam
        } else {
            timerFill.style.backgroundColor = "#f44336"; // đỏ
        }

        // Cập nhật thời gian dạng mm:ss
        const minutes = Math.floor(secondsLeft / 60);
        const seconds = secondsLeft % 60;
        const formattedTime = `${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
        timeRemainingEl.innerHTML = `<span>${formattedTime}</span>`;

        // Hết giờ
        if (secondsLeft <= 0) {
            clearInterval(countdown);
            document.querySelectorAll('.cauHoiItem').forEach(item => item.style.display = 'none');
            document.getElementById("timer").style.display = 'none';
            timeRemainingEl.innerHTML = '<h3>Hết giờ</h3>';
            hienThiDanhSachDaHoc();
        }
    }, 1000);
};

// Chọn đáp án
function ChonDapAn(el, value, questionIndex) {
    document.querySelectorAll(`.cauHoiItem[data-index="${questionIndex}"] .CauTraLoi-Box`).forEach(box => {
        box.classList.remove('selected', 'dung', 'sai');
    });

    el.classList.add('selected');
    dapAnDaChon = value;

    const ketQuaEl = document.getElementById(`ketQuaDapAn-${questionIndex}`);
    ketQuaEl.textContent = '';
    ketQuaEl.className = 'KetQua';
}

// Kiểm tra đáp án
function kiemTraDapAn(correctAnswer, questionIndex) {
    if (!dapAnDaChon) {
        const ketQuaEl = document.getElementById(`ketQuaDapAn-${questionIndex}`);
        ketQuaEl.textContent = '⚠️ Vui lòng chọn một đáp án!';
        ketQuaEl.className = 'KetQua sai';
        return;
    }

    const ketQuaEl = document.getElementById(`ketQuaDapAn-${questionIndex}`);
    if (dapAnDaChon === correctAnswer) {
        congKinhNghiem(10,questionIndex);
        ketQuaEl.textContent = '✅ Chính xác!';
        ketQuaEl.className = 'KetQua dung';
    } else {
        ketQuaEl.textContent = '❌ Sai rồi! Đáp án đúng: ' + correctAnswer;
        ketQuaEl.className = 'KetQua sai';
    }

    document.querySelectorAll(`.cauHoiItem[data-index="${questionIndex}"] .CauTraLoi-Box`).forEach(box => {
        if (box.textContent.trim() === correctAnswer.trim()) {
            box.classList.add('dung');
        } else if (box.classList.contains('selected')) {
            box.classList.add('sai');
        }
        box.onclick = null;
    });

    const viDuBox = document.getElementById(`ViDuBox-${questionIndex}`);
    if (viDuBox) viDuBox.style.display = 'block';

    lockAnswerBoxes(questionIndex);
    luuTuDaHoc(questionIndex, correctAnswer);
    document.getElementById(`btnTiep-${questionIndex}`).disabled = false;
}

// Hiện câu tiếp theo
function hienCauTiepTheo(currentIndex) {
    const current = document.querySelector(`.cauHoiItem[data-index="${currentIndex}"]`);
    if (current) current.style.display = 'none';

    currentQuestionIndex = currentIndex + 1;
    const next = document.querySelector(`.cauHoiItem[data-index="${currentQuestionIndex}"]`);
    if (!next) {
        clearInterval(countdown);
        document.getElementById("thoigian").style.display = 'none';
        return;
    }

    next.style.display = 'block';
    dapAnDaChon = null;

    document.getElementById(`ketQuaDapAn-${currentQuestionIndex}`).textContent = '';
    document.querySelectorAll(`.cauHoiItem[data-index="${currentQuestionIndex}"] .CauTraLoi-Box`).forEach(box => {
        box.classList.remove('selected', 'dung', 'sai');
    });

    unlockAnswerBoxes(currentQuestionIndex);

    const viDuCu = document.getElementById(`ViDuBox-${currentIndex}`);
    if (viDuCu) viDuCu.style.display = 'none';
}

// Lưu từ đã học
function luuTuDaHoc(questionIndex, correctAnswer) {
    const item = document.querySelector(`.cauHoiItem[data-index="${questionIndex}"]`);
    const id = item.getAttribute("data-id");
    const tenTuVung = item.querySelector(".TenTuVung")?.textContent.trim() || correctAnswer;
    const nghiaTuVung = item.querySelector(".NghiaTuVung")?.textContent.trim() || "Chưa rõ";

    if (!danhSachDaHoc.some(x => x.id === parseInt(id))) {
        danhSachDaHoc.push({ id: parseInt(id), ten: tenTuVung, nghia: nghiaTuVung });
    }

    soCauHoanThanh++;
    const tongSoCau = document.querySelectorAll(".cauHoiItem").length;

    if (soCauHoanThanh === tongSoCau) {
        hienThiDanhSachDaHoc();
    }
}

// Hiển thị từ đã học
function hienThiDanhSachDaHoc() {
    const box = document.getElementById("danhSachDaHocBox");
    box.innerHTML = "<h3>✅ Danh sách từ vựng đã học:</h3>";

    const table = document.createElement("table");
    table.style.width = "100%";
    table.style.borderCollapse = "collapse";

    const headerRow = document.createElement("tr");
    ["Từ vựng", "Nghĩa"].forEach(text => {
        const th = document.createElement("th");
        th.textContent = text;
        th.style.border = "1px solid #ccc";
        th.style.padding = "8px";
        th.style.backgroundColor = "#f0f0f0";
        headerRow.appendChild(th);
    });
    table.appendChild(headerRow);

    danhSachDaHoc.forEach(item => {
        const row = document.createElement("tr");

        const tuCell = document.createElement("td");
        tuCell.textContent = item.ten;
        tuCell.style.border = "1px solid #ccc";
        tuCell.style.padding = "8px";

        const nghiaCell = document.createElement("td");
        nghiaCell.textContent = item.nghia || "Chưa có nghĩa";
        nghiaCell.style.border = "1px solid #ccc";
        nghiaCell.style.padding = "8px";

        row.appendChild(tuCell);
        row.appendChild(nghiaCell);
        table.appendChild(row);
    });

    box.appendChild(table);
    document.getElementById("btnLuuTuDaHoc").style.display = "inline-block";
}

// Gửi từ đã học lên server
function guiTuDaHocLenServer(btn) {
    const idList = danhSachDaHoc.map(x => x.id);
    const controller = btn.getAttribute('data-controller');

    fetch(`/${controller}/LuuDaHoc`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(idList)
    })
        .then(res => {
            if (res.redirected) {
                window.location.href = res.url;
            } else {
                alert("✅ Đã lưu từ vựng!");
            }
        })
        .catch(err => console.error("❌ Lỗi khi lưu từ đã học:", err));
}

// Khóa đáp án
function lockAnswerBoxes(questionIndex) {
    document.querySelectorAll(`.cauHoiItem[data-index="${questionIndex}"] .CauTraLoi-Box`)
        .forEach(box => box.style.pointerEvents = 'none');
}

// Mở khóa đáp án
function unlockAnswerBoxes(questionIndex) {
    document.querySelectorAll(`.cauHoiItem[data-index="${questionIndex}"] .CauTraLoi-Box`)
        .forEach(box => {
            box.style.pointerEvents = 'auto';
            box.classList.remove('selected', 'dung', 'sai');
            box.onclick = () => ChonDapAn(box, box.textContent.trim(), questionIndex);
        });
}

document.addEventListener("DOMContentLoaded", () => {
    // Lắng nghe tất cả các button có id bắt đầu bằng 'ghiChuBtn-'
    const buttons = document.querySelectorAll("button[id^='ghiChuBtn-']");

    buttons.forEach((button) => {
        button.addEventListener("click", handleGhiChuClick);
    });

    // Hàm xử lý khi người dùng nhấn Ghi chú
    function handleGhiChuClick(event) {
        const button = event.target;
        const controller = button.getAttribute("data-controller"); // Controller (ví dụ: "TuVungIT")
        const index = button.getAttribute("data-id"); // ID của phần tử
        const input = document.getElementById("ghiChuInput-" + index); // Lấy input ghi chú
        const content = input.value.trim(); // Lấy nội dung ghi chú

        // Kiểm tra xem người dùng đã nhập nội dung chưa
        if (!content) {
            alert("Vui lòng nhập nội dung ghi chú.");
            return;
        }

        // Tạo dữ liệu để gửi (form data)
        const formData = new URLSearchParams();
        formData.append("questionindex", index);
        formData.append("content", content);

        // Gửi dữ liệu qua fetch
        fetch(`/${controller}/Note`, {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded"
            },
            body: formData.toString() // Dữ liệu gửi đi
        })
            .then((response) => {
                if (response.ok) {
                    return response.text();
                }
                throw new Error("Lỗi khi gửi ghi chú.");
            })
            .then((msg) => {
                alert("✅ Ghi chú thành công!"); // Thông báo thành công
                input.value = ""; // Xóa nội dung ghi chú trong input
            })
            .catch((err) => {
                console.error("❌", err);
                alert("❌ Có lỗi xảy ra khi gửi ghi chú.");
            });
    }

});
function congKinhNghiem(soDiem,index) {
    // Gửi điểm lên server để lưu vào database
    fetch('/Trangchu/CapNhatKinhNghiem', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ diem: soDiem })
    })
        .then(response => response.json())  // Chuyển đổi phản hồi thành JSON
        .then(data => {
            if (data.success) {  // Kiểm tra nếu response từ server có success = true
                hienHieuUngKinhNghiem(`+${soDiem} XP`,index);
            } else {
                // Nếu success là false, hiển thị thông báo lỗi từ server
                alert("Cộng điểm kinh nghiệm thất bại: " + (data.message || "Không có chi tiết"));
            }
        })
        .catch(error => {
            console.error("Lỗi khi cộng kinh nghiệm:", error);
        });
}

function hienHieuUngKinhNghiem(text,index) {
    const container = document.getElementById("expEffectContainer-"+index);
    const bubble = document.createElement("div");
    bubble.className = "exp-bubble";
    bubble.innerText = text;

    // Đặt vị trí ngẫu nhiên một chút để đẹp hơn (tuỳ chọn)
    bubble.style.left = Math.floor(Math.random() * 40 + 30) + "%";

    container.appendChild(bubble);

    // Xóa sau khi hiệu ứng kết thúc
    setTimeout(() => {
        container.removeChild(bubble);
    }, 1600); // 1.5s + buffer
}


