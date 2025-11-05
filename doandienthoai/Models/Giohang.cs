using System;
using System.Collections.Generic;

namespace doandienthoai.Models
{
    public partial class Giohang
    {
        public int IdGiohang { get; set; }
        public int? IdUser { get; set; }
        public int? IdSanpham { get; set; }
        public string? Tensanpham { get; set; }
        public int? Soluong { get; set; }
        public decimal? Gia { get; set; }
        public decimal? Thanhtien { get; set; }
        public decimal? Tongtien { get; set; }

        public virtual Sanpham? IdSanphamNavigation { get; set; }
        public virtual Nguoidung? IdUserNavigation { get; set; }
    }
}
