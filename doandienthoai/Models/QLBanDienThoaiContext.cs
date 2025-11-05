using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace doandienthoai.Models
{
    public partial class QLBanDienThoaiContext : DbContext
    {
        public QLBanDienThoaiContext()
        {
        }

        public QLBanDienThoaiContext(DbContextOptions<QLBanDienThoaiContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Chitietdonhang> Chitietdonhangs { get; set; } = null!;
        public virtual DbSet<Danhmuc> Danhmucs { get; set; } = null!;
        public virtual DbSet<Donhang> Donhangs { get; set; } = null!;
        public virtual DbSet<Hinhchitietsanpham> Hinhchitietsanphams { get; set; } = null!;
        public virtual DbSet<Nguoidung> Nguoidungs { get; set; } = null!;
        public virtual DbSet<Quyenhethong> Quyenhethongs { get; set; } = null!;
        public virtual DbSet<Sanpham> Sanphams { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=MSI\\SQLEXPRESS;Database=QLBanDienThoai;Integrated Security=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Chitietdonhang>(entity =>
            {
                entity.HasKey(e => e.IdChitietdonhang)
                    .HasName("PK__chitietd__F8B4A80412563314");

                entity.HasOne(d => d.IdDonhangNavigation)
                    .WithMany(p => p.Chitietdonhangs)
                    .HasForeignKey(d => d.IdDonhang)
                    .HasConstraintName("FK__chitietdo__id_do__46E78A0C");

                entity.HasOne(d => d.IdSanphamNavigation)
                    .WithMany(p => p.Chitietdonhangs)
                    .HasForeignKey(d => d.IdSanpham)
                    .HasConstraintName("FK__chitietdo__id_sa__47DBAE45");
            });

            modelBuilder.Entity<Danhmuc>(entity =>
            {
                entity.HasKey(e => e.IdDanhmuc)
                    .HasName("PK__danhmuc__7C796A32BA803958");
            });

            modelBuilder.Entity<Donhang>(entity =>
            {
                entity.HasKey(e => e.IdDonhang)
                    .HasName("PK__donhang__638F44CE7CB487E2");

                entity.HasOne(d => d.IdUserNavigation)
                    .WithMany(p => p.Donhangs)
                    .HasForeignKey(d => d.IdUser)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__donhang__id_user__48CFD27E");
            });

            modelBuilder.Entity<Hinhchitietsanpham>(entity =>
            {
                entity.HasKey(e => e.IdHinhchitietsanpham)
                    .HasName("PK__hinhchit__48912CC630A91946");

                entity.HasOne(d => d.IdSanphamNavigation)
                    .WithMany(p => p.Hinhchitietsanphams)
                    .HasForeignKey(d => d.IdSanpham)
                    .HasConstraintName("FK__hinhchiti__id_sa__49C3F6B7");
            });

            modelBuilder.Entity<Nguoidung>(entity =>
            {
                entity.HasKey(e => e.IdUser)
                    .HasName("PK__nguoidun__D2D14637D29D5DF7");

                entity.Property(e => e.Ngaytao).HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.IdQuyenNavigation)
                    .WithMany(p => p.Nguoidungs)
                    .HasForeignKey(d => d.IdQuyen)
                    .HasConstraintName("FK__nguoidung__id_qu__4AB81AF0");
            });

            modelBuilder.Entity<Quyenhethong>(entity =>
            {
                entity.HasKey(e => e.IdQuyen)
                    .HasName("PK__quyenhet__AE8CD30F30E85BBF");
            });

            modelBuilder.Entity<Sanpham>(entity =>
            {
                entity.HasKey(e => e.IdSanpham)
                    .HasName("PK__sanpham__5D76C1A20E314739");

                entity.HasOne(d => d.IdDanhmucNavigation)
                    .WithMany(p => p.Sanphams)
                    .HasForeignKey(d => d.IdDanhmuc)
                    .HasConstraintName("FK__sanpham__id_danh__4BAC3F29");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
