using System.Collections.Generic;
using System.Reflection.Metadata;

namespace doandienthoai.Models
{
    public class ChiTietSanPhamViewModel
    {
        public Sanpham SanPham { get; set; }
        public List<Hinhchitietsanpham> HinhAnh { get; set; }
        public List<Danhmuc> Danhmucs { get; set; }
        public List<Sanpham> Sanphams { get; set; }
        public ThongSoSanPham ThongTinChiTiet { get; set; } 
                                                           
        public int Masp { get; set; }
        public string Tensp { get; set; }
        public string Hinh { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public bool IsSelected { get; set; }
        public decimal ThanhTien
        {
            get { return DonGia * SoLuong; }
            set { }
        }

    }

    public class ThongSoSanPham
    {
        public string Manhinh { get; set; }
        public string Hedieuhanh { get; set; }
        public string Cameratruoc { get; set; }
        public string Camerasau { get; set; }
        public string Ram { get; set; }
        public string Bonhotrong { get; set; }
        public string Dungluongpin { get; set; }
    }
   

}
