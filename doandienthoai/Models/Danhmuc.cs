using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Models
{
    [Table("danhmuc")]
    public partial class Danhmuc
    {
        public Danhmuc()
        {
            Sanphams = new HashSet<Sanpham>();
        }

        [Key]
        [Column("id_danhmuc")]
        public int IdDanhmuc { get; set; }
        [Column("tendanhmuc")]
        [StringLength(100)]
        public string Tendanhmuc { get; set; } = null!;

        [InverseProperty(nameof(Sanpham.IdDanhmucNavigation))]
        public virtual ICollection<Sanpham> Sanphams { get; set; }
    }
}
