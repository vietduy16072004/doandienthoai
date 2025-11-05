using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace doandienthoai.Models
{
    [Table("quyenhethong")]
    public partial class Quyenhethong
    {
        public Quyenhethong()
        {
            Nguoidungs = new HashSet<Nguoidung>();
        }

        [Key]
        [Column("id_quyen")]
        public int IdQuyen { get; set; }
        [Column("ten_quyen")]
        [StringLength(50)]
        public string? TenQuyen { get; set; }

        [InverseProperty(nameof(Nguoidung.IdQuyenNavigation))]
        public virtual ICollection<Nguoidung> Nguoidungs { get; set; }
    }
}
