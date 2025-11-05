$(document).ready(function () {
    // Xử lý thay đổi số lượng
    $(".update-quantity").on("change", function () {
        var productId = $(this).data("product-id");
        var quantity = $(this).val();

        if (quantity <= 0) {
            alert("Số lượng phải lớn hơn 0");
            $(this).val(1); // Gán giá trị mặc định
            return;
        }

        // Gửi yêu cầu cập nhật số lượng qua AJAX
        $.ajax({
            url: '/Cart/UpdateCart',
            type: 'POST',
            data: { productId: productId, quantity: quantity },
            success: function (response) {
                // Cập nhật lại giao diện
                updateCartUI(response);
            },
            error: function () {
                alert("Cập nhật thất bại. Vui lòng thử lại.");
            }
        });
    });

    // Hàm cập nhật giao diện sau khi thay đổi
    function updateCartUI(data) {
        // Cập nhật lại thành tiền của sản phẩm
        $.each(data.items, function (index, item) {
            var row = $("tr[data-product-id='" + item.Masp + "']");
            row.find(".thanh-tien").text(item.ThanhTien.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' }));
        });

        // Cập nhật tổng cộng
        $("#total").text(data.total.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' }));
    }
});