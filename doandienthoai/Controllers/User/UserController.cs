using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using doandienthoai.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace  doandienthoai.Controllers.User
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        QLBanDienThoaiContext db = new QLBanDienThoaiContext();

        public IActionResult Index()
        {
            ViewBag.nd = db.Nguoidungs;
            return View();
        }

        // Hàm đăng ký
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangKy(Nguoidung nd)
        {
            Nguoidung a = db.Nguoidungs.Find(nd.IdUser);
            if (a != null)
            {
                return Content("ID người này có rồi, không thể thêm được.");
            }
            else
            {
                db.Nguoidungs.Add(nd);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }

        // Hàm đăng nhập
        public IActionResult DangNhap()
        {
            ViewBag.loginCheck = null;
            return View();
        }
        // Đăng nhập
        [HttpPost]
        public IActionResult DangNhap(Nguoidung kh)
        {
            ViewBag.loginCheck = false;  // Đặt kiểu bool ban đầu cho loginCheck

            // Kiểm tra người dùng theo email
            Nguoidung x = db.Nguoidungs.FirstOrDefault(u => u.Email == kh.Email);

            if (x != null)
            {
                // Kiểm tra mật khẩu
                if (x.Matkhau == kh.Matkhau)
                {
                    string json = JsonConvert.SerializeObject(x);
                    HttpContext.Session.SetString("Nguoidung", json);
                    ViewBag.loginCheck = true;  // Nếu đăng nhập thành công, gán giá trị bool là true
                    return RedirectToAction("Index", "User");
                }
                else
                {
                    ViewBag.loginCheck = "Mật khẩu không đúng.";  // Gán chuỗi thông báo lỗi mật khẩu sai
                }
            }
            else
            {
                ViewBag.loginCheck = "Email không tồn tại.";  // Gán chuỗi thông báo lỗi email không tìm thấy
            }

            // Trả về view đăng nhập
            return View("IndexDangNhap");
        }


        // Hàm đăng xuất
        public IActionResult DangXuat()
        {
            // Xóa thông tin người dùng trong session
            var session = HttpContext.Session;
            session.Remove("Nguoidung");
            return RedirectToAction("Index", "User");
        }
    }
}
