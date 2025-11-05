using Microsoft.AspNetCore.Mvc;
using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authorization;

namespace doandienthoai.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SanphamController : Controller
    {
        QLBanDienThoaiContext db =new QLBanDienThoaiContext();
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var sanphamQuery = db.Sanphams.Include(h => h.IdDanhmucNavigation);
            var totalItems = sanphamQuery.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);  

            var sanphamList = sanphamQuery
                .Skip((page - 1) * pageSize)  
                .Take(pageSize) 
                .ToList();

            ViewBag.sanpham = sanphamList;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View();
        }


        public IActionResult ThemSP()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemSP([FromForm] Models.SanphamModel sanpham)
        {
            Sanpham n = db.Sanphams.Find(sanpham.IdSanpham);
            // Kiểm tra giá trị hợp lệ
            if (sanpham.Giaban < 0)
            {
                ModelState.AddModelError("Giaban", "Giá bán không được là số âm!");
            }

            if (sanpham.Giakhuyenmai < 0)
            {
                ModelState.AddModelError("Giakhuyenmai", "Giá khuyến mãi không được là số âm!");
            }

            if (sanpham.Soluong < 0)
            {
                ModelState.AddModelError("Soluong", "Số lượng không được là số âm!");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DMSP = new SelectList(db.Danhmucs.ToList(), "IdDanhmuc", "Tendanhmuc");
                return View(sanpham);
            }

            if (n == null && ModelState.IsValid)
            {
                Sanpham h = new Sanpham();
                h.IdSanpham = sanpham.IdSanpham;
                h.Tensanpham = sanpham.Tensanpham;
                h.Giaban=sanpham.Giaban;
                h.Giakhuyenmai = sanpham.Giakhuyenmai;
                h.Soluong=sanpham.Soluong;
                h.IdDanhmuc= sanpham.IdDanhmuc;
                h.Manhinh= sanpham.Manhinh;
                h.Hedieuhanh= sanpham.Hedieuhanh;
                h.Cameratruoc= sanpham.Cameratruoc;
                h.Camerasau= sanpham.Camerasau;
                h.Ram=sanpham.Ram;
                h.Bonhotrong=sanpham.Bonhotrong;
                h.Dungluongpin=sanpham.Dungluongpin;
                h.IdDanhmucNavigation = db.Danhmucs.Find(sanpham.IdDanhmuc);



                if (sanpham.Hinhsanpham.Length > 0)
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", sanpham.IdSanpham + "_" + sanpham.Hinhsanpham.FileName);
                    using (var stream = System.IO.File.Create(path))
                    {
                        sanpham.Hinhsanpham.CopyTo(stream);
                    }
                    h.Hinhsanpham = "/images/" + sanpham.IdSanpham + "_" + sanpham.Hinhsanpham.FileName;
                }
                else
                {
                    h.Hinhsanpham = ""; // Hoặc đường dẫn mặc định cho ảnh trống
                }


                db.Sanphams.Add(h);
                db.SaveChanges();

                return RedirectToAction("Index");
            }
            else if (n != null)
            {
                //ViewBag.nv = n;
                ModelState.AddModelError("IdSanpham", "Mã sản phẩm này đã tồn tại!");
                // return View("loiThemHH", hanghoa);
                return View("ThemSP", sanpham);
            }
            else
            {
                return View("ThemSP");
            }
        }
        // Xóa sản phẩm
        [HttpGet]
        public IActionResult xoa(int id)
        {
            Sanpham a = db.Sanphams.Find(id);
            if (a == null)
            {
                return Content("Mã sản phẩm này không tồn tại. Không thể xóa!");
            }
            else
            {
                return View(a);
            }
        }

        [HttpPost, ActionName("xoa")]
        public IActionResult xoa_post(int id)
        {
            Sanpham a = db.Sanphams.Find(id);
            if (a == null)
            {
                return Content("Mã sản phẩm này không tồn tại. Không thể xóa!");
            }
            else
            {
                db.Remove(a);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        //Hàm Sửa thông tin sản phẩm:
        [HttpGet]
        public IActionResult sua(int id)
        {
            Sanpham a = db.Sanphams.Find(id);
            if (a == null)
            {
                return Content("Mã sản phẩm này không tồn tại. Không sửa được!");
            }
            else
            {
                ViewBag.DMSP = new SelectList(db.Danhmucs.ToList(), "IdDanhmuc", "Tendanhmuc");
                return View(a);
            }
        }

        // POST: Cập nhật sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult sua([FromForm] SanphamModel sanpham)
        {
            if (!ModelState.IsValid)
            {
                return View(sanpham);
            }

            // Tìm sản phẩm cần sửa
            Sanpham h = db.Sanphams.Find(sanpham.IdSanpham);
            if (h == null)
            {
                return Content("Sản phẩm không tồn tại!");
            }
            //các kiểm tra:
            // Kiểm tra giá trị hợp lệ
            if (sanpham.Giaban < 0)
            {
                ModelState.AddModelError("Giaban", "Giá bán không được là số âm!");
            }

            if (sanpham.Giakhuyenmai < 0)
            {
                ModelState.AddModelError("Giakhuyenmai", "Giá khuyến mãi không được là số âm!");
            }

            if (sanpham.Soluong < 0)
            {
                ModelState.AddModelError("Soluong", "Số lượng không được là số âm!");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DMSP = new SelectList(db.Danhmucs.ToList(), "IdDanhmuc", "Tendanhmuc");
                return View(sanpham);
            }

            // Cập nhật thông tin
            h.Tensanpham = sanpham.Tensanpham;
            h.Giaban = sanpham.Giaban;
            h.Giakhuyenmai = sanpham.Giakhuyenmai;
            h.Soluong = sanpham.Soluong;
            h.IdDanhmuc = sanpham.IdDanhmuc;
            h.Manhinh = sanpham.Manhinh;
            h.Hedieuhanh = sanpham.Hedieuhanh;
            h.Cameratruoc = sanpham.Cameratruoc;
            h.Camerasau = sanpham.Camerasau;
            h.Ram = sanpham.Ram;
            h.Bonhotrong = sanpham.Bonhotrong;
            h.Dungluongpin = sanpham.Dungluongpin;

            // Xử lý ảnh mới (nếu có)
            if (sanpham.Hinhsanpham != null && sanpham.Hinhsanpham.Length > 0)
            {
                // Xóa ảnh cũ
                if (!string.IsNullOrEmpty(h.Hinhsanpham))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", h.Hinhsanpham.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                // Lưu ảnh mới
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", sanpham.IdSanpham + "_" + sanpham.Hinhsanpham.FileName);
                using (var stream = System.IO.File.Create(path))
                {
                    sanpham.Hinhsanpham.CopyTo(stream);
                }

                h.Hinhsanpham = "/images/" + sanpham.IdSanpham + "_" + sanpham.Hinhsanpham.FileName;
            }

            // Lưu thay đổi vào database
            db.Sanphams.Update(h);
            db.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult xemDMSP(int id)
        {
            Danhmuc x = db.Danhmucs.Find(id);

            return PartialView(x);
        }
       // Xem chi tiết sản phẩm
        public IActionResult chiTietSanPham(int id)
        {
            var a = db.Sanphams.Include(s => s.IdDanhmucNavigation).FirstOrDefault(s => s.IdSanpham == id);

            if (a == null)
            {
                return NotFound(); // Nếu không tìm thấy sản phẩm
            }

            return View(a); // Trả về view chi tiết sản phẩm
        }
        //public IActionResult chiTietSanPham(int id)
        //{
        //    // Lấy sản phẩm theo Id và bao gồm thông tin danh mục
        //    var sanPham = db.Sanphams
        //                    .Include(s => s.IdDanhmucNavigation) // Bao gồm thông tin danh mục sản phẩm
        //                    .FirstOrDefault(s => s.IdSanpham == id);

        //    // Kiểm tra nếu sản phẩm không tồn tại
        //    if (sanPham == null)
        //    {
        //        return NotFound(); // Nếu không tìm thấy sản phẩm
        //    }

        //    // Lấy hình ảnh chi tiết của sản phẩm
        //    var hinhAnh = db.Hinhchitietsanphams.Where(h => h.IdSanpham == sanPham.IdSanpham).ToList();

        //    // Lấy thông tin các danh mục (nếu cần)
        //    var danhMucs = db.Danhmucs.ToList();

        //    // Lấy các sản phẩm liên quan (có thể theo danh mục, hoặc sản phẩm phổ biến)
        //    var sanPhams = db.Sanphams.Where(s => s.IdDanhmuc == sanPham.IdDanhmuc).ToList();

        //    // Lấy thông số kỹ thuật của sản phẩm
        //    var thongTinChiTiet = new ThongSoSanPham
        //    {
        //        Manhinh = sanPham.Manhinh,
        //        Hedieuhanh = sanPham.Hedieuhanh,
        //        Cameratruoc = sanPham.Cameratruoc,
        //        Camerasau = sanPham.Camerasau,
        //        Ram = sanPham.Ram,
        //        Bonhotrong = sanPham.Bonhotrong,
        //        Dungluongpin = sanPham.Dungluongpin
        //    };

        //    // Tạo ViewModel
        //    var viewModel = new ChiTietSanPhamViewModel
        //    {
        //        SanPham = sanPham,
        //        HinhAnh = hinhAnh,
        //        Danhmucs = danhMucs,
        //        Sanphams = sanPhams,
        //        ThongTinChiTiet = thongTinChiTiet,
        //        IdSanPham = sanPham.IdSanpham // Thêm IdSanPham vào ViewModel
        //    };

        //    // Trả về View cùng với ViewModel
        //    return View(viewModel);
        //}
    }
}
