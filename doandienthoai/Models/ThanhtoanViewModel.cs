namespace doandienthoai.Models
{
    public class ThanhtoanViewModel
    {
        public List<CartItem> CartItems { get; set; }
        public Nguoidung Nguoidung { get; set; }
        public List<Chitietdonhang> Chitietdonhangs { get; set; }
        public decimal TotalAmount { get; set; }

        public string FullName { get; set; } 
        public string Address { get; set; } 
        public string Phone { get; set; } 
        public decimal Total { get; set; } 
        public string? Note { get; set; }
    }
}
