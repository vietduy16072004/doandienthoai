using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;//thêm
namespace doandienthoai.Models
{
    public class SanphamModel
    {
        [Display(Name = "Mã sản phẩm")]
        public int IdSanpham { get; set; }

        [Display(Name = "Hình sản phẩm")]
        public IFormFile? Hinhsanpham { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [Display(Name = "Tên sản phẩm")]
        public string Tensanpham { get; set; } = null!;

        [Required(ErrorMessage = "Giá bán không được để trống")]
        [Display(Name = "Giá bán")]
        public decimal Giaban { get; set; }

        [Required(ErrorMessage = "Giá khuyến mãi không được để trống")]
        [Display(Name = "Giá khuyến mãi")]
        public decimal? Giakhuyenmai { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống")]
        [Display(Name = "Số lượng")]
        public int? Soluong { get; set; }

        public int? IdDanhmuc { get; set; }

        [Required(ErrorMessage = "Màn hình không được để trống")]
        [Display(Name = "Màn hình")]
        public string? Manhinh { get; set; }

        [Required(ErrorMessage = "Hệ điều hành không được để trống")]
        [Display(Name = "Hệ điều hành")]
        public string? Hedieuhanh { get; set; }

        [Required(ErrorMessage = "Camera trước không được để trống")]
        [Display(Name = "Camera trước")]
        public string? Cameratruoc { get; set; }

        [Required(ErrorMessage = "Camera sau không được để trống")]
        [Display(Name = "Camera sau")]
        public string? Camerasau { get; set; }

        [Required(ErrorMessage = "Ram không được để trống")]
        [Display(Name = "Ram")]
        public string? Ram { get; set; }

        [Required(ErrorMessage = "Bộ nhớ trong không được để trống")]
        [Display(Name = "Bộ nhớ trong")]
        public string? Bonhotrong { get; set; }

        [Required(ErrorMessage = "Dung lượng pin không được để trống")]
        [Display(Name = "Dung lượng pin")]
        public string? Dungluongpin { get; set; }
    }
}
