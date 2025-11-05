document.addEventListener("DOMContentLoaded", function () {
    // Sự kiện khi nhấn tăng hoặc giảm số lượng
    document.addEventListener("click", function (e) {
        if (e.target.classList.contains("increase") || e.target.classList.contains("decrease")) {
            const row = e.target.closest(".row.main"); // Lấy dòng chứa sản phẩm
            const quantityElem = row.querySelector(".quantity"); // Phần tử số lượng
            const priceElem = row.querySelector(".price"); // Phần tử giá
            const pricePerItem = parseInt(priceElem.getAttribute("data-price-per-item")); // Giá mỗi sản phẩm

            let quantity = parseInt(quantityElem.textContent); // Số lượng hiện tại

            // Kiểm tra tăng hoặc giảm
            if (e.target.classList.contains("increase")) {
                quantity++;
            } else if (e.target.classList.contains("decrease") && quantity > 1) {
                quantity--;
            }

            // Cập nhật số lượng hiển thị
            quantityElem.textContent = quantity;

            // Cập nhật giá sản phẩm
            priceElem.textContent = (pricePerItem * quantity).toLocaleString() + "₫";

            // Cập nhật tổng tiền
            updateTotalPrice();
        }
    });
});
// Sự kiện khi nhấn nút xóa sản phẩm
document.addEventListener("click", function (e) {
    if (e.target.classList.contains("close")) {
        const row = e.target.closest(".row.border-top.border-bottom"); // Lấy dòng sản phẩm
        row.remove(); // Xóa dòng sản phẩm khỏi giao diện

        // Cập nhật tổng tiền
        updateTotalPrice();
    }
});
function updateTotalPrice() {
    const prices = document.querySelectorAll(".price"); // Lấy tất cả phần tử giá
    let totalPrice = 0;

    prices.forEach((priceElem) => {
        const priceText = priceElem.textContent.replace(/\D/g, ""); // Chỉ lấy giá trị số
        totalPrice += parseInt(priceText); // Cộng dồn vào tổng tiền
    });

    // Cập nhật tổng tiền vào giao diện
    document.getElementById("final-total-price").textContent = totalPrice.toLocaleString() + "₫";
}