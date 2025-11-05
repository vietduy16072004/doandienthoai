using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc;

namespace doandienthoai.Controllers.Home
{
    public partial class HomeController : Controller
    {
        public IActionResult ThanhToan()
        {
            var thanhToanList = new List<Thanhtoan>(); 

            return View("ThanhToan", thanhToanList);
        }

        public IActionResult Login()
        {
            var danhMucs = _context.Danhmucs.ToList();
            return View(danhMucs);
        }
    }
}
