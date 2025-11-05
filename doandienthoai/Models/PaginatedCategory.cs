namespace doandienthoai.Models
{
    public class PaginatedCategory
    {
        public int IdDanhmuc { get; set; }
        public string Tendanhmuc { get; set; }
        public List<Sanpham> Products { get; set; }
        public int TotalPages { get; set; }
    }
}
