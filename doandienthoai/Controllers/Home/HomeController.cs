using doandienthoai.Models;
using Microsoft.AspNetCore.Mvc;

public partial class HomeController : Controller
{
    private readonly QLBanDienThoaiContext _context;

    public HomeController(QLBanDienThoaiContext context)
    {
        _context = context;
    }
}
