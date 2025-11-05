namespace doandienthoai.Models
{
    public class CartItemViewModel
    {
        public int IdSanpham { get; set; }
        public string Hoten { get; set; } = null!;
        public string Sodienthoai { get; set; } = null!;
        public string Diachi { get; set; } = null!;
        public string Trangthai { get; set; } = null!;
        public int Tongtiendonhang { get; set; }
        public string Tensanpham { get; set; } = null!;
        public string Hinhsanpham { get; set; } = null!;
        public decimal Giaban { get; set; }
        public int SoLuong { get; set; } 
    }


}
