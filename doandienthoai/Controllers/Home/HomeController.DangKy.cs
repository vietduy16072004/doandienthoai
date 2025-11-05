using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using BCrypt.Net;

namespace doandienthoai.Controllers.Home
{
    public partial class HomeController : Controller
    {

        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        // Phương thức POST để xử lý đăng ký người dùng
        [HttpPost]
        public IActionResult DangKy(DangKyViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem email đã tồn tại trong cơ sở dữ liệu
                var emailExists = _context.Nguoidungs.Any(nd => nd.Email == model.Email);
                var sdtExists = _context.Nguoidungs.Any(nd => nd.Sodienthoai == model.Sodienthoai);

                if (emailExists)
                {
                    // Thông báo lỗi nếu email đã tồn tại
                    ViewBag.ErrorMessage = "Email đã tồn tại. Vui lòng thử email khác.";
                    return View();
                }

                if (sdtExists)
                {
                    // Thông báo lỗi nếu số điện thoại đã tồn tại
                    ViewBag.ErrorMessage = "Số điện thoại đã tồn tại. Vui lòng thử số điện thoại khác.";
                    return View();
                }

                // Kiểm tra mật khẩu và xác nhận mật khẩu
                if (model.Password != model.ConfirmPassword)
                {
                    // Thông báo lỗi nếu mật khẩu và xác nhận mật khẩu không trùng
                    ViewBag.ErrorMessage = "Mật khẩu và xác nhận mật khẩu không khớp.";
                    return View();
                }

                // Mã hóa mật khẩu trước khi lưu vào cơ sở dữ liệu
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);

                // Tạo đối tượng người dùng mới
                var nguoiDung = new Nguoidung
                {
                    Hoten=model.Hoten,
                    Email = model.Email,
                    Sodienthoai = model.Sodienthoai,
                    Matkhau = hashedPassword,
                    Diachi=model.Diachi,
                    // Thêm các trường khác của người dùng nếu cần
                };

                // Lưu người dùng vào cơ sở dữ liệu
                _context.Nguoidungs.Add(nguoiDung);
                _context.SaveChanges();

                // Tạo đối tượng quyền mới và lưu vào bảng QuyenHeThong
                var quyenHeThong = new Quyenhethong
                {
                    TenQuyen = "User"
                };
                _context.Quyenhethongs.Add(quyenHeThong);
                _context.SaveChanges();

                // Gán IdQuyen cho người dùng mới
                nguoiDung.IdQuyen = quyenHeThong.IdQuyen;
                _context.SaveChanges();

                // Đăng nhập người dùng và chuyển hướng
                // Có thể thêm logic đăng nhập tự động ở đây nếu cần
                return RedirectToAction("DangNhap");
            }

            // Nếu không hợp lệ, trả về view đăng ký với lỗi
            return View();
        }


    }
}
