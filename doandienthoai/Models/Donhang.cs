using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Models
{
    [Table("donhang")]
    public partial class Donhang
    {
        public Donhang()
        {
            Chitietdonhangs = new HashSet<Chitietdonhang>();
        }

        [Key]
        [Column("id_donhang")]
        public int IdDonhang { get; set; }
        [Column("id_user")]
        public int IdUser { get; set; }
        [Column("tongtien", TypeName = "decimal(18, 2)")]
        public decimal? Tongtien { get; set; }
        [Column("ngaydathang", TypeName = "datetime")]
        public DateTime? Ngaydathang { get; set; }
        [Column("ghichu")]
        [StringLength(255)]
        public string? Ghichu { get; set; }
        [Column("tenkhachhang")]
        [StringLength(255)]
        public string? Tenkhachhang { get; set; }
        [Column("diachi")]
        [StringLength(255)]
        public string? Diachi { get; set; }
        [Column("sodienthoai")]
        [StringLength(15)]
        [Unicode(false)]
        public string Sodienthoai { get; set; } = null!;

        [ForeignKey(nameof(IdUser))]
        [InverseProperty(nameof(Nguoidung.Donhangs))]
        public virtual Nguoidung IdUserNavigation { get; set; } = null!;
        [InverseProperty(nameof(Chitietdonhang.IdDonhangNavigation))]
        public virtual ICollection<Chitietdonhang> Chitietdonhangs { get; set; }
    }
}
