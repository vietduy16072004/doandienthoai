using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using doandienthoai.Models;
using System.Linq;

namespace doandienthoai.Controllers
{
    public class SearchController : Controller
    {
        // Khai báo DbContext để kết nối với cơ sở dữ liệu
        private readonly QLBanDienThoaiContext db;

        // Constructor để khởi tạo DbContext
        public SearchController(QLBanDienThoaiContext context)
        {
            db = context;
        }

        // Hàm tìm kiếm sản phẩm theo tên hoặc theo danh mục
        [HttpGet]
        [Route("search")]
        public IActionResult Index(string? query)
        {
            // Nếu query rỗng, trả về danh sách rỗng hoặc có thể hiển thị tất cả sản phẩm.
            if (string.IsNullOrWhiteSpace(query))
            {
                return View(new List<Sanpham>());
            }

            // Chuyển query và các chuỗi tên sản phẩm, danh mục về chữ thường để tìm kiếm không phân biệt hoa thường
            query = query.Trim();
            ViewData["SearchQuery"] = query;
            query = query.ToLower();

            // Tìm kiếm sản phẩm theo tên hoặc theo danh mục
            var products = db.Sanphams.AsNoTracking()
                .Where(p => p.Tensanpham.ToLower().Contains(query) || // Tìm trong tên sản phẩm
                            (p.IdDanhmucNavigation != null && p.IdDanhmucNavigation.Tendanhmuc.ToLower().Contains(query))) // Tìm trong tên danh mục
                .ToList(); // Lấy danh sách sản phẩm tìm được

            // Trả về kết quả tìm kiếm dưới dạng View
            return View(products);
        }
    }
}
