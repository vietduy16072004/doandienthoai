namespace doandienthoai.Models
{
    public class CartItem
    {
        public int Masp { get; set; }  
        public string Tensp { get; set; } 
        public string Hinh { get; set; }  
        public decimal DonGia { get; set; } 
        public int SoLuong { get; set; } 
        public bool IsSelected { get; set; }
        public decimal ThanhTien
        {
            get { return DonGia * SoLuong; }  
            set {  }
        }
    }

}
