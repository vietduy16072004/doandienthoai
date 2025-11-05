using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using BCrypt.Net;

namespace doandienthoai.Controllers.Home
{
    public partial class HomeController : Controller
    {
        

        // Trang đăng nhập (GET)
        [HttpGet]
        public IActionResult DangNhap()
        {
            var danhMucs = _context.Danhmucs.ToList();
            return View(danhMucs);
        }

        // Xử lý đăng nhập (POST)
        [HttpPost]
        public async Task<IActionResult> DangNhap(string email, string password)
        {
            // Tìm người dùng trong database
            var nguoiDung = _context.Nguoidungs
                .FirstOrDefault(nd => nd.Email == email);

            var danhMucs = _context.Danhmucs.ToList();  // Lấy dữ liệu danh mục từ DB

            // Kiểm tra nếu người dùng không tồn tại hoặc mật khẩu sai
            if (nguoiDung == null || !BCrypt.Net.BCrypt.Verify(password, nguoiDung.Matkhau))
            {
                // Thêm lỗi chung nếu thông tin đăng nhập không đúng
                ModelState.AddModelError("", "Thông tin đăng nhập không đúng. Vui lòng kiểm tra lại.");
                return View(danhMucs); // Trả về trang đăng nhập nếu có lỗi
            }

            // Kiểm tra IdQuyen của người dùng
            if (nguoiDung.IdQuyen == null || nguoiDung.IdQuyen <= 0)
            {
                ModelState.AddModelError("", "Quyền người dùng không hợp lệ.");
                return View(danhMucs); // Trả về trang đăng nhập nếu quyền không hợp lệ
            }

            // Lấy quyền người dùng từ bảng Quyenhethong
            var quyen = _context.Quyenhethongs
                .FirstOrDefault(q => q.IdQuyen == nguoiDung.IdQuyen);  // Truy vấn quyền theo IdQuyen

            // Nếu quyền không tồn tại, thông báo lỗi
            if (quyen == null)
            {
                ModelState.AddModelError("", "Quyền người dùng không hợp lệ.");
                return View(danhMucs); // Trả về trang đăng nhập nếu không tìm thấy quyền
            }

            // Lưu quyền vào session hoặc cookie
            HttpContext.Session.SetString("Role", quyen.TenQuyen);
            HttpContext.Session.SetString("UserName", nguoiDung.Hoten);
            // Lưu thông tin người dùng vào Cookie Authentication
            var claims = new List<Claim>
            {
   
                new Claim(ClaimTypes.Name, nguoiDung.Email),
                new Claim(ClaimTypes.Role, quyen.TenQuyen)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // Đăng nhập người dùng và tạo cookie
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
            var userName = HttpContext.Session.GetString("UserName");
            ViewBag.UserName = userName;

            HttpContext.Session.SetString("Email", nguoiDung.Email);
            HttpContext.Session.SetString("IdUser", nguoiDung.IdUser.ToString());
            // Kiểm tra quyền và chuyển hướng
            if (quyen.TenQuyen == "Admin")
            {
                return RedirectToAction("Index", "Sanpham"); // Chuyển hướng nếu quyền là Admin
            }
            else
            {
                return RedirectToAction("Index", "Home"); // Chuyển hướng nếu quyền là User
            }
        }

        // Đăng xuất người dùng (GET)
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("UserName");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("DangNhap", "Home");
        }
    }
}
