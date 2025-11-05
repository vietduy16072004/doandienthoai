using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Controllers.Home
{
    public partial class HomeController : Controller
    {
        private readonly QLBanDienThoaiContext _context;

        public HomeController(QLBanDienThoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1, int categoryId = 0)
        {
            const int pageSize = 12;  // Số sản phẩm mỗi trang

            // Nếu categoryId = 0, có thể là trang chủ, hiển thị tất cả danh mục
            var categoriesWithProducts = _context.Danhmucs
                .Include(d => d.Sanphams)
                .Where(d => categoryId == 0 || d.IdDanhmuc == categoryId)  // Lọc theo categoryId nếu có
                .Select(d => new
                {
                    d.IdDanhmuc,
                    d.Tendanhmuc,
                    Sanphams = d.Sanphams.Skip((page - 1) * pageSize).Take(pageSize)
                })
                .ToList();

            // Truyền dữ liệu vào view
            ViewBag.CategoriesWithProducts = categoriesWithProducts;
            ViewBag.Page = page;
            ViewBag.CategoryId = categoryId;

            var userName = HttpContext.Session.GetString("UserName");
            ViewBag.UserName = userName;
            var categories = _context.Danhmucs.ToList();
            return View(categories);
        }

    }
}
