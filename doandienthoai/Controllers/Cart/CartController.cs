using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;

namespace doandienthoai.Controllers
{
    public class CartController : Controller
    {
        QLBanDienThoaiContext db = new QLBanDienThoaiContext();

        // Khởi tạo context cho controller
        public CartController(QLBanDienThoaiContext context)
        {
            db = context;
        }

        // Hiển thị giỏ hàng
        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        // Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        public IActionResult AddToCart([FromBody] CartItemRequest request)
        {
            var product = db.Sanphams.FirstOrDefault(p => p.IdSanpham == request.ProductId);
            if (product == null)
            {
                return NotFound();
            }

            var cart = GetCartFromSession();
            var existingItem = cart.FirstOrDefault(item => item.Masp == request.ProductId);

            if (existingItem != null)
            {
                existingItem.SoLuong += request.Quantity; // Nếu sản phẩm đã có trong giỏ, tăng số lượng
            }
            else
            {
                var cartItem = new CartItem
                {
                    Masp = product.IdSanpham,
                    Hinh = product.Hinhsanpham,
                    Tensp = product.Tensanpham,
                    DonGia = product.Giakhuyenmai ?? product.Giaban, // Sử dụng giá khuyến mãi nếu có
                    SoLuong = request.Quantity
                };
                cart.Add(cartItem); // Nếu chưa có trong giỏ, thêm vào giỏ hàng
            }

            SaveCartToSession(cart);

            return Ok(); // Trả về OK để Ajax xử lý tiếp
        }

        // Xóa sản phẩm khỏi giỏ hàng
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(i => i.Masp == productId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCartToSession(cart); // Lưu lại giỏ hàng sau khi xóa
            }

            return RedirectToAction("Index");
        }
        //Cập nhật giỏ hàng
        [HttpPost]
        public IActionResult UpdateCart(int productId, int quantity)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(i => i.Masp == productId);

            if (item != null)
            {
                item.SoLuong = quantity; // Cập nhật số lượng
                SaveCartToSession(cart); // Lưu lại giỏ hàng
            }

            // Tính tổng cộng giỏ hàng
            var total = cart.Sum(i => i.ThanhTien);

            // Trả về dữ liệu giỏ hàng cập nhật
            return Json(new
            {
                items = cart.Select(i => new
                {
                    i.Masp,
                    i.ThanhTien
                }),
                total
            });
        }


        // Lưu giỏ hàng vào session
        private void SaveCartToSession(List<CartItem> cart)
        {
            HttpContext.Session.SetObjectAsJson("Cart", cart); // Lưu giỏ hàng vào session
        }

        // Lấy giỏ hàng từ session
        private List<CartItem> GetCartFromSession()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null)
            {
                cart = new List<CartItem>(); // Nếu giỏ hàng chưa có trong session, khởi tạo giỏ hàng trống
            }
            return cart;
        }
    }
}
