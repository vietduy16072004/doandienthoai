using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace doandienthoai.Controllers.Home
{
    public partial class HomeController : Controller
    {

        public IActionResult ChiTietSanPham(int id)
        {
            var sanpham = _context.Sanphams
                .Include(sp => sp.Hinhchitietsanphams)
                .FirstOrDefault(sp => sp.IdSanpham == id);

            if (sanpham == null)
            {
                return NotFound();
            }

            var viewModel = new ChiTietSanPhamViewModel
            {
                SanPham = sanpham,
                HinhAnh = sanpham.Hinhchitietsanphams?.ToList() ?? new List<Hinhchitietsanpham>(),
                Danhmucs = _context.Danhmucs.ToList(),
                Sanphams = _context.Sanphams
                    .Where(sp => sp.IdDanhmuc == sanpham.IdDanhmuc && sp.IdSanpham != id)
                    .ToList(),
                ThongTinChiTiet = new ThongSoSanPham
                {
                    Manhinh = sanpham.Manhinh ?? "Thông tin chưa có",
                    Hedieuhanh = sanpham.Hedieuhanh ?? "Chưa có thông tin",
                    Cameratruoc = sanpham.Cameratruoc ?? "Chưa có thông tin",
                    Camerasau = sanpham.Camerasau ?? "Chưa có thông tin",
                    Ram = sanpham.Ram ?? "Chưa có thông tin",
                    Bonhotrong = sanpham.Bonhotrong ?? "Chưa có thông tin",
                    Dungluongpin = sanpham.Dungluongpin ?? "Chưa có thông tin"
                }
            };

            var userName = HttpContext.Session.GetString("UserName");
            ViewBag.UserName = userName;
            return View(viewModel);
        }
    }
}

