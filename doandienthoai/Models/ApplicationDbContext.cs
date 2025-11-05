
using Microsoft.EntityFrameworkCore;
using doandienthoai.Models;

namespace doandienthoai.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Các DbSet cho từng bảng trong cơ sở dữ liệu
        public DbSet<Danhmuc> DanhMucs { get; set; }
        public DbSet<Sanpham> SanPhams { get; set; }
      
        public DbSet<Hinhchitietsanpham> HinhChiTietSanPhams { get; set; }
        public DbSet<Nguoidung> NguoiDungs { get; set; }
        public DbSet<Quyenhethong> QuyenHeThongs { get; set; }
        public DbSet<Giohang> GioHangs { get; set; }
       
        public DbSet<Thanhtoan> ThanhToans { get; set; }
        public DbSet<Chitiethoadon> ChiTietHoaDons { get; set; }
       
    }
}
