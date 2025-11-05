using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Models
{
    [Table("chitietdonhang")]
    public partial class Chitietdonhang
    {
        [Key]
        [Column("id_chitietdonhang")]
        public int IdChitietdonhang { get; set; }
        [Column("id_donhang")]
        public int? IdDonhang { get; set; }
        [Column("id_sanpham")]
        public int? IdSanpham { get; set; }
        [Column("hinhsanpham")]
        [StringLength(255)]
        public string? Hinhsanpham { get; set; }
        [Column("tensanpham")]
        [StringLength(100)]
        public string? Tensanpham { get; set; }
        [Column("soluong")]
        public int? Soluong { get; set; }
        [Column("dongia", TypeName = "decimal(18, 2)")]
        public decimal? Dongia { get; set; }
        [Column("tongtien", TypeName = "decimal(18, 2)")]
        public decimal? Tongtien { get; set; }

        [ForeignKey(nameof(IdDonhang))]
        [InverseProperty(nameof(Donhang.Chitietdonhangs))]
        public virtual Donhang? IdDonhangNavigation { get; set; }
        [ForeignKey(nameof(IdSanpham))]
        [InverseProperty(nameof(Sanpham.Chitietdonhangs))]
        public virtual Sanpham? IdSanphamNavigation { get; set; }
    }
}
