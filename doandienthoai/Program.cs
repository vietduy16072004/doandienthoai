using Microsoft.EntityFrameworkCore;
using doandienthoai.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình DbContext
builder.Services.AddDbContext<QLBanDienThoaiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cấu hình Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/DangNhap";  // Đường dẫn khi người dùng chưa đăng nhập
        options.LogoutPath = "/Home/Logout";  // Đường dẫn khi người dùng đăng xuất
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);  // Thời gian cookie hết hạn
        options.SlidingExpiration = true;  // Cookie sẽ gia hạn thêm khi người dùng vẫn hoạt động
    });

// Cấu hình các Controller và Views
builder.Services.AddControllersWithViews();

// Cấu hình Session
builder.Services.AddDistributedMemoryCache(); // Dùng bộ nhớ trong để lưu trữ session
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".QLBanDienThoai.Session";  // Tên cookie phiên
    options.IdleTimeout = TimeSpan.FromMinutes(30);  // Thời gian hết hạn session
    options.Cookie.HttpOnly = true;  // Chỉ truy cập cookie thông qua HTTP
    options.Cookie.IsEssential = true;  // Cookie là thiết yếu cho ứng dụng
});

var app = builder.Build();

// Middleware cho ứng dụng
app.UseStaticFiles();  // Để phục vụ các file tĩnh như CSS, JS, hình ảnh...
app.UseRouting();

// Sử dụng Authentication và Authorization
app.UseAuthentication();
app.UseAuthorization();

// Sử dụng Session
app.UseSession();

// Định nghĩa route mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Khởi động ứng dụng
app.Run();
