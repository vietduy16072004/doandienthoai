using System;
using System.Collections.Generic;

namespace doandienthoai.Models
{
    public partial class Chitiethoadon
    {
        public int IdChitiethoadon { get; set; }
        public int? IdThanhtoan { get; set; }
        public int? IdSanpham { get; set; }
        public int? Soluong { get; set; }
        public string? Hinhthucthanhtoan { get; set; }
        public string? Ghichu { get; set; }

        public virtual Sanpham? IdSanphamNavigation { get; set; }
        public virtual Thanhtoan? IdThanhtoanNavigation { get; set; }
    }
}
