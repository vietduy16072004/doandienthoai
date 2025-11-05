using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Controllers.Home
{
    public partial class HomeController : Controller
    {

        public IActionResult ChiTietDanhMuc(int id)
        {
            var danhMuc = _context.Danhmucs
                .Include(d => d.Sanphams) 
                .FirstOrDefault(d => d.IdDanhmuc == id);

            if (danhMuc == null)
                return NotFound();
            var userName = HttpContext.Session.GetString("UserName");
            ViewBag.UserName = userName;
            ViewData["Danhmucs"] = _context.Danhmucs.ToList();  
            return View("ChiTietDanhMuc", danhMuc);  
        }

        //Lọc theo giá
        [HttpGet]
        public IActionResult GetProductsByCategoryAndPriceRange(int categoryId, decimal minPrice, decimal maxPrice)
        {
            var products = _context.Sanphams
                .Where(p => p.IdDanhmuc == categoryId && p.Giakhuyenmai >= minPrice && p.Giakhuyenmai <= maxPrice)
                .Select(p => new
                {
                    id = p.IdSanpham,
                    name = p.Tensanpham,
                    giakhuyenmai = p.Giakhuyenmai,  
                    price = p.Giaban, 
                    imageUrl = p.Hinhsanpham
                })
                .ToList();

            return Json(products);  
        }

       //Lọc theo bộ nhớ trong
        [HttpGet]
        public IActionResult GetProductsByMemoryAndCategory(int memorySize, int categoryId)
        {
            var memoryString = memorySize + " GB";

            var products = _context.Sanphams
                .Where(p => p.Bonhotrong == memoryString && p.IdDanhmuc == categoryId)  
                .Select(p => new
                {
                    id = p.IdSanpham,
                    name = p.Tensanpham,
                    price = p.Giaban,
                    discountPrice = p.Giakhuyenmai,
                    imageUrl = p.Hinhsanpham,
                })
                .ToList();

            return Json(products);
        }

        //Lọc theo RAM
        [HttpGet]
        public IActionResult GetProductsByRamAndCategory(int ramSize, int categoryId)
        {
            var ramString = ramSize + " GB";

            var products = _context.Sanphams
                .Where(p => p.Ram == ramString && p.IdDanhmuc == categoryId)  
                .Select(p => new
                {
                    id = p.IdSanpham,
                    name = p.Tensanpham,
                    price = p.Giaban,
                    discountPrice = p.Giakhuyenmai,
                    imageUrl = p.Hinhsanpham,
                })
                .ToList();

            return Json(products); 
        }

        //Lọc từ cao thấp, thấp cao
        [HttpGet]
        public IActionResult SortProductsByPrice(int categoryId, string order)
        {
            var products = _context.Sanphams
                .Where(p => p.IdDanhmuc == categoryId)
                .ToList();

            if (order == "asc")
            {
                products = products.OrderBy(p => p.Giakhuyenmai ?? p.Giaban).ToList();
            }
            else if (order == "desc")
            {
                products = products.OrderByDescending(p => p.Giakhuyenmai ?? p.Giaban).ToList();
            }

            var result = products.Select(p => new
            {
                id = p.IdSanpham,
                name = p.Tensanpham,
                price = p.Giaban,  
                discountPrice = p.Giakhuyenmai,  
                imageUrl = p.Hinhsanpham,
            }).ToList();

            return Json(result); 
        }


    }
}
