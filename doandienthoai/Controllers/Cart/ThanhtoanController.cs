using Microsoft.AspNetCore.Mvc;
using doandienthoai.Models;
using System.Linq;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using static doandienthoai.Controllers.CartController;

namespace doandienthoai.Controllers
{
    public class ThanhtoanController : Controller
    {
        private readonly QLBanDienThoaiContext _context;

        public ThanhtoanController(QLBanDienThoaiContext context)
        {
            _context = context;
        }

        // GET: Hiển thị giỏ hàng và thông tin người dùng
        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart"); // Nếu giỏ hàng trống, chuyển về trang giỏ hàng
            }

            var userId = User.Identity.Name; // Giả sử email của người dùng là ID
            var user = _context.Nguoidungs.FirstOrDefault(u => u.Email == userId);

            if (user == null)
            {
                // Nếu không tìm thấy người dùng, chuyển đến trang đăng nhập
                return RedirectToAction("Login", "Account");
            }

            var chitietdonhangs = cart.Select(item => new Chitietdonhang
            {
                IdSanpham = item.Masp,
                Tensanpham = item.Tensp,
                Hinhsanpham = item.Hinh,
                Dongia = item.DonGia,
                Soluong = item.SoLuong,
                Tongtien = item.ThanhTien
            }).ToList();

            var model = new ThanhtoanViewModel
            {
                CartItems = cart,
                Nguoidung = user,
                Chitietdonhangs = chitietdonhangs
            };

            return View("~/Views/Thanhtoan/Thanhtoan.cshtml", model);
        }

        // POST: Xử lý thanh toán
        [HttpPost]
        public IActionResult ThanhToan(ThanhtoanViewModel model)
        {
            // Lưu thông tin người dùng vào bộ nhớ tạm (session)
            HttpContext.Session.SetString("FullName", model.FullName);
            HttpContext.Session.SetString("Address", model.Address);
            HttpContext.Session.SetString("Phone", model.Phone);
            HttpContext.Session.SetString("Note", model.Note ?? "null");

            var userId = HttpContext.Session.GetString("IdUser");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("DangNhap", "Home");
            }

            int idUser = int.Parse(userId);
            var nguoiDung = _context.Nguoidungs.FirstOrDefault(u => u.IdUser == idUser);

            if (nguoiDung == null)
            {
                return RedirectToAction("DangNhap", "Home");
            }

            // Lấy thông tin giỏ hàng từ session
            var cartItems = GetCartItems();
            if (cartItems == null || !cartItems.Any())
            {
                return RedirectToAction("Index", "Cart"); 
            }

            var tongTien = cartItems.Sum(item => item.ThanhTien);

            var fullName = HttpContext.Session.GetString("FullName");
            var address = HttpContext.Session.GetString("Address");
            var phone = HttpContext.Session.GetString("Phone");
            var note = HttpContext.Session.GetString("Note");

            var donhang = new Donhang
            {
                Tenkhachhang = fullName,
                Sodienthoai = phone,
                Diachi = address,
                IdUser = nguoiDung.IdUser,
                Tongtien = tongTien,
                Ngaydathang = DateTime.Now,
                Ghichu = note ?? string.Empty
            };

            _context.Donhangs.Add(donhang);
            _context.SaveChanges();

            var donhangId = donhang.IdDonhang;

            // Tạo chi tiết đơn hàng
            foreach (var item in cartItems)
            {
                var chitietdonhang = new Chitietdonhang
                {
                    IdDonhang = donhangId,
                    IdSanpham = item.Masp,
                    Tensanpham = item.Tensp,
                    Hinhsanpham = item.Hinh,
                    Soluong = item.SoLuong,
                    Dongia = item.DonGia,
                    Tongtien = item.ThanhTien
                };

                _context.Chitietdonhangs.Add(chitietdonhang);
            }

            _context.SaveChanges();
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Index", "Home");
        }



        // Lưu giỏ hàng vào session
        private void SaveCartToSession(List<CartItem> cart)
        {
            HttpContext.Session.SetObjectAsJson("Cart", cart);
        }
        private List<CartItem> GetCartItems()
        {
            var cartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            return cartItems ?? new List<CartItem>();
        }

        // Lấy giỏ hàng từ session
        private List<CartItem> GetCartFromSession()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null)
            {
                cart = new List<CartItem>();
            }
            return cart;
        }

        // Xóa giỏ hàng khỏi session
        private void ClearCartFromSession()
        {
            HttpContext.Session.Remove("Cart");
        }

        public IActionResult AllOrders()
        {
            // Lấy tất cả đơn hàng từ cơ sở dữ liệu
            var donhangs = _context.Donhangs
                .Include(d => d.Chitietdonhangs)
                .ThenInclude(cd => cd.IdSanphamNavigation)
                .ToList();

            if (donhangs == null || donhangs.Count == 0)
            {
                return NotFound(); // Trả về lỗi nếu không có đơn hàng
            }

            var viewModel = new List<ThanhtoanViewModel>();

            foreach (var donhang in donhangs)
            {
                var nguoidung = _context.Nguoidungs.FirstOrDefault(u => u.IdUser == donhang.IdUser);

                if (nguoidung == null)
                {
                    continue; // Bỏ qua nếu không tìm thấy người dùng
                }

                var viewModelItem = new ThanhtoanViewModel
                {
                    FullName = nguoidung.Hoten,
                    Address = nguoidung.Diachi,
                    Phone = nguoidung.Sodienthoai,
                    Note = donhang.Ghichu,
                    TotalAmount = donhang.Chitietdonhangs.Sum(cd => cd.Tongtien ?? 0),
                    CartItems = donhang.Chitietdonhangs.Select(cd => new CartItem
                    {
                        Masp = cd.IdSanpham ?? 0,
                        Tensp = cd.Tensanpham,
                        Hinh = cd.Hinhsanpham,
                        SoLuong = cd.Soluong ?? 0,
                        DonGia = cd.Dongia ?? 0,
                        ThanhTien = cd.Tongtien ?? 0
                    }).ToList(),
                    Chitietdonhangs = donhang.Chitietdonhangs.ToList()
                };

                viewModel.Add(viewModelItem);
            }

            return View("AllOrders", viewModel);
        }
        //Xử lý mua ngay:
        [HttpPost]
        public IActionResult MuaNgay(int Masp, string Tensp, string Hinh, decimal DonGia, int SoLuong)
        {
            // Lấy giỏ hàng từ session
            var cart = GetCartFromSession();

            // Kiểm tra nếu sản phẩm đã có trong giỏ hàng, nếu có, tăng số lượng lên
            var existingItem = cart.FirstOrDefault(item => item.Masp == Masp);
            if (existingItem != null)
            {
                existingItem.SoLuong += SoLuong;
                existingItem.ThanhTien = existingItem.SoLuong * existingItem.DonGia;
            }
            else
            {
                // Nếu sản phẩm chưa có trong giỏ hàng, thêm mới vào giỏ hàng
                var newItem = new CartItem
                {
                    Masp = Masp,
                    Tensp = Tensp,
                    Hinh = Hinh,
                    DonGia = DonGia,
                    SoLuong = SoLuong,
                    ThanhTien = DonGia * SoLuong
                };
                cart.Add(newItem);
            }

            // Lưu giỏ hàng vào session
            SaveCartToSession(cart);

            // Chuyển hướng đến trang thanh toán
            return RedirectToAction("Index", "Thanhtoan");
        }

    }
}
