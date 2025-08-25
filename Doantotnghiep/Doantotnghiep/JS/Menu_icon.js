function clickIconRight() {
    document.getElementById("userDropdown").classList.toggle("show");
}
document.addEventListener("click", function (event) {
    var dropdown = document.getElementById("userDropdown");
    var avatar = document.querySelector(".avatar");

    if (!avatar.contains(event.target) && !dropdown.contains(event.target)) {
        dropdown.classList.remove("show");
    }
});

//Nội dung menu bên trái

function contentleft(event) {
    event.preventDefault();
    const clickedItem = event.currentTarget;
    const subMenu = clickedItem.nextElementSibling;

    // Ẩn tất cả các submenu khác
    document.querySelectorAll(".sub-menu").forEach(menu => {
        if (menu !== subMenu) menu.classList.add("hidden");
    });

    // Toggle submenu được click
    subMenu.classList.toggle("hidden");

    // Đảo chiều mũi tên
    const arrow = clickedItem.querySelector(".arrow");
    if (arrow) {
        arrow.style.transform = subMenu.classList.contains("hidden")
            ? "rotate(0deg)"
            : "rotate(180deg)";
    }
}


function toggleMenuLeft() {
    const menu = document.querySelector('.menu-left');
    menu.classList.toggle('collapsed');
}


/* kéo xuống khi ấn khám phá */
function scrollToExplore() {
    const exploreSection = document.getElementById('exploreSection'); // Lấy phần tử với id="exploreSection"
    window.scrollTo({
        top: exploreSection.offsetTop, // Cuộn đến vị trí của div khám phá
        behavior: 'smooth' // Hiệu ứng cuộn mượt mà
    });
}
function toggleMenuLeft() {
    const menu = document.querySelector('.menu-left');
    menu.classList.toggle('collapsed');
}