using System;
using System.Collections.Generic;

namespace doandienthoai.Models
{
    public partial class Thanhtoan
    {
        public Thanhtoan()
        {
            Chitiethoadons = new HashSet<Chitiethoadon>();
        }

        public int IdThanhtoan { get; set; }
        public string? Hoten { get; set; }
        public string? Sodienthoai { get; set; }
        public string? Diachi { get; set; }
        public DateTime? Ngaydat { get; set; }
        public string? Trangthai { get; set; }
        public decimal? TongtienDonhang { get; set; }

        public virtual Sanpham IdSanphamNavigation { get; set; } = null!;
        public virtual ICollection<Chitiethoadon> Chitiethoadons { get; set; }
    }
}
