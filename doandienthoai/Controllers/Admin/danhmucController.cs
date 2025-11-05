using doandienthoai.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace doandienthoai.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class danhmucController : Controller
    {
        QLBanDienThoaiContext db =new QLBanDienThoaiContext();
        public IActionResult Index()
        {
            ViewBag.dm = db.Danhmucs;
            return View();
        }
        //them
        [HttpGet]
        public IActionResult them()
        {
            //ViewBag.DSLop = new SelectList(db.Lop.ToList(), "Malop", "Tenlop");
            return View();
        }
        [HttpPost]
        public IActionResult them(Danhmuc dm)
        {
            Danhmuc a = db.Danhmucs.Find(dm.IdDanhmuc);
            if (a != null)
            {
                return Content("Mã danh mục này có rồi không thêm được");
            }
            else
            {
                db.Danhmucs.Add(dm);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        //Sua:
        [HttpGet]
        public IActionResult sua(int id)
        {
            Danhmuc a = db.Danhmucs.Find(id);
            if (a == null)
            {
                return Content("Mã danh mục này không tồn tại. Không thể sửa được!");
            }
            else
            {
                //ViewBag.DSLop = new SelectList(db.Lop.ToList(), "Malop", "Tenlop");
                return View(a);
            }
        }
        [HttpPost]
        public IActionResult sua(Danhmuc dm)
        {
            Danhmuc a = db.Danhmucs.Find(dm.IdDanhmuc);
            if (a == null)
            {
                return Content("Mã danh mục này không tồn tại. Không thể sửa được!");
            }
            else
            {
                a.Tendanhmuc = dm.Tendanhmuc;
              
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        //Xoa
        [HttpGet]
        public IActionResult xoa(int id)
        {
            Danhmuc a = db.Danhmucs.Find(id);
            if (a == null)
            {
                return Content("Mã danh mục này không tồn tại. Không thể xóa được!");
            }
            else
            {
                return View(a);
            }
        }
        [HttpPost, ActionName("xoa")]
        public IActionResult xoa_post(int id)
        {
            Danhmuc a = db.Danhmucs.Find(id);
            if (a == null)
            {
                return Content("Mã danh mục này không tồn tại. Không thể sửa được!");
            }
            else
            {
                db.Remove(a);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
    }
}
