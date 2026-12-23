using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HoangThuHang_CNTT2_241230719.Models;

public partial class QLBanDienThoaiContext : DbContext
{
    public QLBanDienThoaiContext(DbContextOptions<QLBanDienThoaiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AnhChiTietSp> AnhChiTietSps { get; set; }

    public virtual DbSet<ChiTietDh> ChiTietDhs { get; set; }

    public virtual DbSet<ChiTietSpban> ChiTietSpbans { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<MauSac> MauSacs { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<PhanLoai> PhanLoais { get; set; }

    public virtual DbSet<PhanLoaiPhu> PhanLoaiPhus { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<SptheoMau> SptheoMaus { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnhChiTietSp>(entity =>
        {
            entity.HasKey(e => e.MaAnh).HasName("PK__AnhChiTi__356240DF82EB60D4");

            entity.ToTable("AnhChiTietSP");

            entity.Property(e => e.MaAnh)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaSptheoMau)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaSPTheoMau");
            entity.Property(e => e.TenFileAnh).HasMaxLength(255);

            entity.HasOne(d => d.MaSptheoMauNavigation).WithMany(p => p.AnhChiTietSps)
                .HasForeignKey(d => d.MaSptheoMau)
                .HasConstraintName("FK__AnhChiTie__MaSPT__5DCAEF64");
        });

        modelBuilder.Entity<ChiTietDh>(entity =>
        {
            entity.HasKey(e => new { e.MaDonHang, e.MaChiTietSp }).HasName("PK__ChiTietD__74C45DA8698C4CFE");

            entity.ToTable("ChiTietDH");

            entity.Property(e => e.MaDonHang)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaChiTietSp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaChiTietSP");
            entity.Property(e => e.DonGiaBan).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaChiTietSpNavigation).WithMany(p => p.ChiTietDhs)
                .HasForeignKey(d => d.MaChiTietSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDH__MaChi__6477ECF3");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ChiTietDhs)
                .HasForeignKey(d => d.MaDonHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDH__MaDon__6383C8BA");
        });

        modelBuilder.Entity<ChiTietSpban>(entity =>
        {
            entity.HasKey(e => e.MaChiTietSp).HasName("PK__ChiTietS__651D90574BA2D426");

            entity.ToTable("ChiTietSPBan");

            entity.Property(e => e.MaChiTietSp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaChiTietSP");
            entity.Property(e => e.DonGiaBan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.KichCo).HasMaxLength(50);
            entity.Property(e => e.MaSptheoMau)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaSPTheoMau");

            entity.HasOne(d => d.MaSptheoMauNavigation).WithMany(p => p.ChiTietSpbans)
                .HasForeignKey(d => d.MaSptheoMau)
                .HasConstraintName("FK__ChiTietSP__MaSPT__60A75C0F");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang).HasName("PK__DonHang__129584ADADBDE066");

            entity.ToTable("DonHang");

            entity.Property(e => e.MaDonHang)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(255);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GiamGia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.MaNguoiDung)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NgayDatHang).HasColumnType("datetime");
            entity.Property(e => e.PtthanhToan)
                .HasMaxLength(100)
                .HasColumnName("PTThanhToan");
            entity.Property(e => e.SoDienThoaiNhanHang)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenNguoiNhanHang).HasMaxLength(100);
            entity.Property(e => e.TinhTrang).HasMaxLength(100);
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DonHang__MaNguoi__5535A963");
        });

        modelBuilder.Entity<MauSac>(entity =>
        {
            entity.HasKey(e => e.MaMau).HasName("PK__MauSac__3A5BBB7DE1FB2A94");

            entity.ToTable("MauSac");

            entity.Property(e => e.MaMau)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenMau).HasMaxLength(100);
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.MaNguoiDung).HasName("PK__NguoiDun__C539D7624A944AEF");

            entity.ToTable("NguoiDung");

            entity.Property(e => e.MaNguoiDung)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MatKhau).HasMaxLength(255);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenDangNhap).HasMaxLength(100);
            entity.Property(e => e.TenNguoiDung).HasMaxLength(100);
        });

        modelBuilder.Entity<PhanLoai>(entity =>
        {
            entity.HasKey(e => e.MaPhanLoai).HasName("PK__PhanLoai__E8C0182EA07A60AB");

            entity.ToTable("PhanLoai");

            entity.Property(e => e.MaPhanLoai)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PhanLoaiChinh).HasMaxLength(100);
        });

        modelBuilder.Entity<PhanLoaiPhu>(entity =>
        {
            entity.HasKey(e => e.MaPhanLoaiPhu).HasName("PK__PhanLoai__7D4228EB809BA3D3");

            entity.ToTable("PhanLoaiPhu");

            entity.Property(e => e.MaPhanLoaiPhu)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaPhanLoai)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenPhanLoaiPhu).HasMaxLength(100);

            entity.HasOne(d => d.MaPhanLoaiNavigation).WithMany(p => p.PhanLoaiPhus)
                .HasForeignKey(d => d.MaPhanLoai)
                .HasConstraintName("FK__PhanLoaiP__MaPha__4CA06362");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham).HasName("PK__SanPham__FAC7442D2FCD7509");

            entity.ToTable("SanPham");

            entity.Property(e => e.MaSanPham)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AnhDaiDien).HasMaxLength(255);
            entity.Property(e => e.DonGiaBanLonNhat).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.DonGiaBanNhoNhat).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.GiaNhap).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.MaPhanLoai)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaPhanLoaiPhu)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MoTaNgan).HasMaxLength(500);
            entity.Property(e => e.TenSanPham).HasMaxLength(200);

            entity.HasOne(d => d.MaPhanLoaiNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaPhanLoai)
                .HasConstraintName("FK__SanPham__MaPhanL__4F7CD00D");

            entity.HasOne(d => d.MaPhanLoaiPhuNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaPhanLoaiPhu)
                .HasConstraintName("FK__SanPham__MaPhanL__5070F446");
        });

        modelBuilder.Entity<SptheoMau>(entity =>
        {
            entity.HasKey(e => e.MaSptheoMau).HasName("PK__SPtheoMa__FF0F9B26A4BB3443");

            entity.ToTable("SPtheoMau");

            entity.Property(e => e.MaSptheoMau)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaSPTheoMau");
            entity.Property(e => e.MaMau)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaSanPham)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.MaMauNavigation).WithMany(p => p.SptheoMaus)
                .HasForeignKey(d => d.MaMau)
                .HasConstraintName("FK__SPtheoMau__MaMau__5AEE82B9");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.SptheoMaus)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK__SPtheoMau__MaSan__59FA5E80");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
