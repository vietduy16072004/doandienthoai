document.querySelectorAll('.thumbnail-image').forEach((thumbnail, index) => {
    thumbnail.addEventListener('click', function () {
        document.querySelector('.thumbnail-image.active').classList.remove('active');
        this.classList.add('active');
    });
});
// Kiểm tra nếu người dùng chưa đăng nhập
function checkLoginAndProceed(action) {
    var userLoggedIn = '@ViewBag.UserName'; // Kiểm tra trạng thái đăng nhập của người dùng

    if (!userLoggedIn) {
        // Hiển thị thông báo và chuyển hướng đến trang đăng nhập
        alert('Bạn hãy đăng nhập để mua hàng!');
        window.location.href = '@Url.Action("DangNhap", "Home")'; // Chuyển hướng đến trang đăng nhập
    } else {
        action(); // Nếu đã đăng nhập, thực hiện hành động (Thêm vào giỏ hàng hoặc mua ngay)
    }
}

document.querySelector('.buy-now-btn').addEventListener("click", function () {
    checkLoginAndProceed(function () {
        // Lấy số lượng và ID sản phẩm
        var quantity = document.getElementById("txtSoluong").value;
        var productId = @Model.SanPham.IdSanpham; // Lấy ID sản phẩm từ model

        // Gửi yêu cầu POST đến action MuaNgay
        fetch('@Url.Action("MuaNgay", "Cart")', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                productId: productId,
                quantity: quantity
            })
        })
            .then(response => {
                if (response.ok) {
                    window.location.href = '@Url.Action("ThanhToan", "Thanhtoan")'; // Chuyển đến trang thanh toán
                } else {
                    console.error('Error with the purchase process');
                }
            })
            .catch(error => {
                console.error('Request failed', error);
            });
    });
});
// Thêm sự kiện cho nút "Thêm vào giỏ hàng"
document.querySelector('.add-to-cart-btn').addEventListener("click", function () {
    checkLoginAndProceed(function () {
        // Lấy số lượng từ input
        var quantity = document.getElementById("txtSoluong").value;
        var productId = @Model.SanPham.IdSanpham;

        // Gửi yêu cầu đến server để thêm sản phẩm vào giỏ hàng
        fetch('@Url.Action("AddToCart", "Cart")', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                productId: productId,
                quantity: quantity
            })
        })
            .then(response => {
                if (response.ok) {
                    window.location.href = '@Url.Action("Index", "Cart")'; // Chuyển đến giỏ hàng
                } else {
                    console.error('Error adding to cart');
                }
            })
            .catch(error => {
                console.error('Request failed', error);
            });
    });
});