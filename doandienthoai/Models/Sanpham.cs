using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Models
{
    [Table("sanpham")]
    public partial class Sanpham
    {
        public Sanpham()
        {
            Chitietdonhangs = new HashSet<Chitietdonhang>();
            Hinhchitietsanphams = new HashSet<Hinhchitietsanpham>();
        }

        [Key]
        [Column("id_sanpham")]
        public int IdSanpham { get; set; }
        [Column("hinhsanpham")]
        [StringLength(255)]
        public string? Hinhsanpham { get; set; }
        [Column("tensanpham")]
        [StringLength(100)]
        public string Tensanpham { get; set; } = null!;
        [Column("giaban", TypeName = "decimal(18, 2)")]
        public decimal Giaban { get; set; }
        [Column("giakhuyenmai", TypeName = "decimal(18, 2)")]
        public decimal? Giakhuyenmai { get; set; }
        [Column("soluong")]
        public int? Soluong { get; set; }
        [Column("id_danhmuc")]
        public int? IdDanhmuc { get; set; }
        [Column("manhinh")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Manhinh { get; set; }
        [Column("hedieuhanh")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Hedieuhanh { get; set; }
        [Column("cameratruoc")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Cameratruoc { get; set; }
        [Column("camerasau")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Camerasau { get; set; }
        [Column("ram")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Ram { get; set; }
        [Column("bonhotrong")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Bonhotrong { get; set; }
        [Column("dungluongpin")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Dungluongpin { get; set; }

        [ForeignKey(nameof(IdDanhmuc))]
        [InverseProperty(nameof(Danhmuc.Sanphams))]
        public virtual Danhmuc? IdDanhmucNavigation { get; set; }
        [InverseProperty(nameof(Chitietdonhang.IdSanphamNavigation))]
        public virtual ICollection<Chitietdonhang> Chitietdonhangs { get; set; }
        [InverseProperty(nameof(Hinhchitietsanpham.IdSanphamNavigation))]
        public virtual ICollection<Hinhchitietsanpham> Hinhchitietsanphams { get; set; }
    }
}
