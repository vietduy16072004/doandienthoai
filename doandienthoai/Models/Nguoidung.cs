using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Models
{
    [Table("nguoidung")]
    public partial class Nguoidung
    {
        public Nguoidung()
        {
            Donhangs = new HashSet<Donhang>();
        }

        [Key]
        [Column("id_user")]
        public int IdUser { get; set; }
        [Column("hoten")]
        [StringLength(100)]
        public string? Hoten { get; set; }
        [Column("sodienthoai")]
        [StringLength(15)]
        public string? Sodienthoai { get; set; }
        [Column("email")]
        [StringLength(100)]
        public string? Email { get; set; }
        [Column("diachi")]
        [StringLength(255)]
        public string? Diachi { get; set; }
        [Column("matkhau")]
        [StringLength(256)]
        public string? Matkhau { get; set; }
        [Column("ngaytao", TypeName = "datetime")]
        public DateTime? Ngaytao { get; set; }
        [Column("id_quyen")]
        public int? IdQuyen { get; set; }

        [ForeignKey(nameof(IdQuyen))]
        [InverseProperty(nameof(Quyenhethong.Nguoidungs))]
        public virtual Quyenhethong? IdQuyenNavigation { get; set; }
        [InverseProperty(nameof(Donhang.IdUserNavigation))]
        public virtual ICollection<Donhang> Donhangs { get; set; }
    }
}
