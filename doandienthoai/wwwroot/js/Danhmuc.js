
        // Hàm để định dạng số với dấu phân cách (ví dụ: 1,000,000)
    function formatCurrency(value) {
            return value.toLocaleString('vi-VN');
        }

    // Hiển thị bộ lọc giá khi nhấn vào nút bộ lọc giá
    document.getElementById('priceFilterButton').addEventListener('click', function () {
            var priceFilter = document.getElementById('priceRangeFilter');
    // Toggle hiển thị bộ lọc giá
    priceFilter.style.visibility = (priceFilter.style.visibility === 'visible') ? 'hidden' : 'visible';
        });

    // Cập nhật giá trị khi người dùng thay đổi giá trị thanh trượt min
    document.getElementById('minPrice').addEventListener('input', function () {
            var minValue = this.value;
    document.getElementById('minPriceValue').textContent = formatCurrency(minValue);
        });

    // Cập nhật giá trị khi người dùng thay đổi giá trị thanh trượt max
    document.getElementById('maxPrice').addEventListener('input', function () {
            var maxValue = this.value;
    document.getElementById('maxPriceValue').textContent = formatCurrency(maxValue);
        });

    // Thiết lập giá trị ban đầu khi trang tải
    window.onload = function () {
            var minValue = document.getElementById('minPrice').value;
    var maxValue = document.getElementById('maxPrice').value;

    // Định dạng giá trị ban đầu của min và max
    document.getElementById('minPriceValue').textContent = formatCurrency(minValue);
    document.getElementById('maxPriceValue').textContent = formatCurrency(maxValue);
        };


    // Lắng nghe sự kiện áp dụng bộ lọc giá
    document.getElementById('applyPriceFilter').addEventListener('click', function () {
            var minPrice = parseFloat(document.getElementById('minPrice').value);  // Đảm bảo giá trị là số
    var maxPrice = parseFloat(document.getElementById('maxPrice').value);  // Đảm bảo giá trị là số
    var categoryId = document.getElementById('categoryId').value;

    // Kiểm tra giá trị minPrice, maxPrice và categoryId
    console.log(`Min Price: ${minPrice}, Max Price: ${maxPrice}, Category ID: ${categoryId}`);

    // Gọi AJAX để lấy sản phẩm từ server theo khoảng giá và danh mục
    fetch(`/Home/GetProductsByCategoryAndPriceRange?categoryId=${categoryId}&minPrice=${minPrice}&maxPrice=${maxPrice}`)
                .then(response => response.json())
                .then(data => {
        console.log('Sản phẩm nhận được:', data);
    updateProductList(data);
                })
                .catch(error => {
        console.error('Lỗi khi lấy sản phẩm:', error);
                });
        });

    // Đóng bộ lọc
    document.getElementById('closePriceFilter').addEventListener('click', function () {
            var priceRangeFilter = document.getElementById('priceRangeFilter');
    priceRangeFilter.style.visibility = 'hidden';  // Ẩn bộ lọc
        });

    // Cập nhật danh sách sản phẩm trên giao diện
    function updateProductList(products) {
            var container = document.getElementById('container');
    container.innerHTML = '';  // Xóa các sản phẩm cũ

            products.forEach(product => {
                // Kiểm tra giá khuyến mãi và giá bán
                var priceHTML = '';
    var discountPrice = product.giakhuyenmai ? product.giakhuyenmai.toLocaleString() : '';
    var originalPrice = product.price ? product.price.toLocaleString() : '';

    if (discountPrice) {
        // Nếu có giá khuyến mãi, hiển thị giá khuyến mãi và giá bán cũ
        priceHTML = `
                        <span style="color: red; font-weight: bold;">${discountPrice}</span>
                        <span style="color: gray; text-decoration: line-through; margin-left: 10px;">
                            ${originalPrice}
                        </span>`;
                } else {
        // Nếu không có giá khuyến mãi, chỉ hiển thị giá bán
        priceHTML = `<span style="color: red; font-weight: bold;">${originalPrice}</span>`;
                }

    var productElement = `
    <a class="product-element text-decoration-none" href="/Home/ChiTietSanPham/${product.id}" id="${product.id}">
        <div class="card text-center">
            <img src="${product.imageUrl}" class="card-img-top" alt="${product.name}">
                <div class="card-body">
                    <p class="card-text truncate"><b>${product.name}</b></p>
                    <p class="card-text">
                        ${priceHTML}
                    </p>
                </div>
        </div>
    </a>`;

    container.innerHTML += productElement;
            });
        }



    // Lắng nghe sự kiện click vào nút bộ lọc bộ nhớ
    document.getElementById('memoryFilterButton').addEventListener('click', function () {
            var memoryFilter = document.getElementById('memoryRangeFilter');
    // Toggle hiển thị bộ lọc bộ nhớ trong
    memoryFilter.style.visibility = (memoryFilter.style.visibility === 'visible') ? 'hidden' : 'visible';
        });

        // Lắng nghe sự kiện khi người dùng chọn bộ nhớ trong
        document.querySelectorAll('.memory-option').forEach(button => {
        button.addEventListener('click', function () {
            var memorySize = this.getAttribute('data-memory');  // Lấy giá trị bộ nhớ được chọn (ví dụ: "32")
            var categoryId = document.getElementById('categoryId').value; // Lấy danh mục hiện tại từ hidden input hoặc DOM

            // Đóng menu bộ nhớ
            document.getElementById('memoryRangeFilter').style.visibility = 'hidden';

            // Gọi API để lấy sản phẩm có bộ nhớ đã chọn và thuộc danh mục hiện tại
            fetch(`/Home/GetProductsByMemoryAndCategory?memorySize=${memorySize}&categoryId=${categoryId}`)
                .then(response => response.json())
                .then(products => {
                    // Hiển thị các sản phẩm
                    displayProducts(products);
                })
                .catch(error => {
                    console.error('Error fetching products:', error);
                });
        });
        });

    // Hàm hiển thị sản phẩm
    function displayProducts(products) {
            const container = document.getElementById('productContainer');  // Thay đổi id thành 'productContainer' nếu cần
    container.innerHTML = '';  // Xóa danh sách sản phẩm cũ

            products.forEach(product => {
        // Kiểm tra giá khuyến mãi và giá bán
        let priceHTML = '';
    const discountPrice = product.discountPrice ? product.discountPrice.toLocaleString() : '';
    const originalPrice = product.price ? product.price.toLocaleString() : '';

    if (discountPrice) {
        // Nếu có giá khuyến mãi, hiển thị giá khuyến mãi và giá bán cũ
        priceHTML = `
                        <span style="color: red; font-weight: bold;">${discountPrice}</span>
                        <span style="color: gray; text-decoration: line-through; margin-left: 10px;">
                            ${originalPrice}
                        </span>`;
                } else {
        // Nếu không có giá khuyến mãi, chỉ hiển thị giá bán
        priceHTML = `<span style="color: red; font-weight: bold;">${originalPrice}</span>`;
                }

    const productElement = `
    <a class="product-element text-decoration-none" href="/Home/ChiTietSanPham/${product.id}" id="${product.id}">
        <div class="card text-center">
            <img src="${product.imageUrl}" class="card-img-top" alt="${product.name}">
                <div class="card-body">
                    <p class="card-text truncate"><b>${product.name}</b></p>
                    <p class="card-text">
                        ${priceHTML}
                    </p>
                </div>
        </div>
    </a>`;

    container.innerHTML += productElement; // Thêm sản phẩm vào container
            });
        }



    document.getElementById('ramFilterButton').addEventListener('click', function () {
            var ramFilter = document.getElementById('ramRangeFilter');
    // Toggle hiển thị bộ lọc RAM
    ramFilter.style.visibility = (ramFilter.style.visibility === 'visible') ? 'hidden' : 'visible';
        });

        // Lắng nghe sự kiện khi người dùng chọn bộ nhớ trong
        document.querySelectorAll('.memory-option').forEach(button => {
        button.addEventListener('click', function () {
            var memorySize = this.getAttribute('data-memory');  // Lấy giá trị bộ nhớ được chọn (ví dụ: "4")
            var categoryId = document.getElementById('categoryId').value; // Lấy danh mục hiện tại

            // Đóng menu bộ nhớ
            document.getElementById('memoryRangeFilter').style.visibility = 'hidden';

            // Gọi API để lấy sản phẩm có bộ nhớ đã chọn và thuộc danh mục hiện tại
            fetch(`/Home/GetProductsByRamAndCategory?ramSize=${memorySize}&categoryId=${categoryId}`)
                .then(response => response.json())
                .then(products => {
                    // Hiển thị các sản phẩm
                    displayProducts(products);
                })
                .catch(error => {
                    console.error('Error fetching products:', error);
                });
        });
        });

        // Lắng nghe sự kiện khi người dùng chọn RAM
        document.querySelectorAll('.ram-option').forEach(button => {
        button.addEventListener('click', function () {
            var ramSize = this.getAttribute('data-ram');  // Lấy giá trị RAM được chọn (ví dụ: "4")
            var categoryId = document.getElementById('categoryId').value; // Lấy danh mục hiện tại

            // Đóng menu RAM
            document.getElementById('ramRangeFilter').style.visibility = 'hidden';

            // Gọi API để lấy sản phẩm có RAM đã chọn và thuộc danh mục hiện tại
            fetch(`/Home/GetProductsByRamAndCategory?ramSize=${ramSize}&categoryId=${categoryId}`)
                .then(response => response.json())
                .then(products => {
                    // Hiển thị các sản phẩm
                    displayProducts(products);
                })
                .catch(error => {
                    console.error('Error fetching products:', error);
                });
        });
        });

    // Hàm hiển thị sản phẩm
    function displayProducts(products) {
            const container = document.getElementById('productContainer');  // Chọn nơi để hiển thị sản phẩm
    container.innerHTML = '';  // Xóa danh sách sản phẩm cũ

            products.forEach(product => {
        let priceHTML = '';
    const discountPrice = product.discountPrice ? product.discountPrice.toLocaleString() : '';
    const originalPrice = product.price ? product.price.toLocaleString() : '';

    if (discountPrice) {
        priceHTML = `
                        <span style="color: red; font-weight: bold;">${discountPrice}</span>
                        <span style="color: gray; text-decoration: line-through; margin-left: 10px;">
                            ${originalPrice}
                        </span>`;
                } else {
        priceHTML = `<span style="color: red; font-weight: bold;">${originalPrice}</span>`;
                }

    const productElement = `
    <a class="product-element text-decoration-none" href="/Home/ChiTietSanPham/${product.id}" id="${product.id}">
        <div class="card text-center">
            <img src="${product.imageUrl}" class="card-img-top" alt="${product.name}">
                <div class="card-body">
                    <p class="card-text truncate"><b>${product.name}</b></p>
                    <p class="card-text">${priceHTML}</p>
                </div>
        </div>
    </a>`;

    container.innerHTML += productElement;  // Thêm sản phẩm vào container
            });
        }



    // Lắng nghe sự kiện click vào các nút sắp xếp
    document.getElementById('sortPriceHighToLow').addEventListener('click', function () {
        sortProducts('desc'); // Gọi hàm sắp xếp theo giá giảm dần
        });

    document.getElementById('sortPriceLowToHigh').addEventListener('click', function () {
        sortProducts('asc'); // Gọi hàm sắp xếp theo giá tăng dần
        });

    // Hàm gửi yêu cầu đến server và hiển thị lại sản phẩm sau khi sắp xếp
    function sortProducts(order) {
            const categoryId = document.getElementById('categoryId').value; // Lấy categoryId từ hidden input

    // Gửi yêu cầu AJAX đến server
    fetch(`/Home/SortProductsByPrice?categoryId=${categoryId}&order=${order}`)
                .then(response => response.json())
                .then(data => {
        // Xử lý dữ liệu và hiển thị lại sản phẩm
        displayProducts(data);
                })
                .catch(error => {
        console.error('Error:', error);
                });
        }

    // Hàm hiển thị lại các sản phẩm
    function displayProducts(products) {
            const container = document.getElementById('container');
    container.innerHTML = '';  // Xóa các sản phẩm cũ

            products.forEach(product => {
        // Kiểm tra giá khuyến mãi và giá bán
        let priceHTML = '';
    const discountPrice = product.discountPrice ? product.discountPrice.toLocaleString() : '';
    const originalPrice = product.price ? product.price.toLocaleString() : '';

    if (discountPrice) {
        // Nếu có giá khuyến mãi, hiển thị giá khuyến mãi và giá bán cũ
        priceHTML = `
                        <span style="color: red; font-weight: bold;">${discountPrice}</span>
                        <span style="color: gray; text-decoration: line-through; margin-left: 10px;">
                            ${originalPrice}
                        </span>`;
                } else {
        // Nếu không có giá khuyến mãi, chỉ hiển thị giá bán
        priceHTML = `<span style="color: red; font-weight: bold;">${originalPrice}</span>`;
                }

    const productElement = `
    <a class="product-element text-decoration-none" href="/Home/ChiTietSanPham/${product.id}" id="${product.id}">
        <div class="card text-center">
            <img src="${product.imageUrl}" class="card-img-top" alt="${product.name}">
                <div class="card-body">
                    <p class="card-text truncate"><b>${product.name}</b></p>
                    <p class="card-text">
                        ${priceHTML}
                    </p>
                </div>
        </div>
    </a>`;

    container.innerHTML += productElement; // Thêm sản phẩm vào container
            });
        }