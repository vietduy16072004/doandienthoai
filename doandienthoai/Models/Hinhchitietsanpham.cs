using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Models
{
    [Table("hinhchitietsanpham")]
    public partial class Hinhchitietsanpham
    {
        [Key]
        [Column("id_hinhchitietsanpham")]
        public int IdHinhchitietsanpham { get; set; }
        [Column("id_sanpham")]
        public int? IdSanpham { get; set; }
        [Column("hinhchitiet")]
        [StringLength(255)]
        public string? Hinhchitiet { get; set; }

        [ForeignKey(nameof(IdSanpham))]
        [InverseProperty(nameof(Sanpham.Hinhchitietsanphams))]
        public virtual Sanpham? IdSanphamNavigation { get; set; }
    }
}
