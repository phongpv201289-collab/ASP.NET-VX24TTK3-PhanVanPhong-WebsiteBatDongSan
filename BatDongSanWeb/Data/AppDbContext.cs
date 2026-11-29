using BatDongSanWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BatDongSanWeb.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<LoaiBatDongSan> LoaiBatDongSans => Set<LoaiBatDongSan>();
    public DbSet<BatDongSan> BatDongSans => Set<BatDongSan>();
    public DbSet<AnhBatDongSan> AnhBatDongSans => Set<AnhBatDongSan>();
    public DbSet<YeuThich> YeuThichs => Set<YeuThich>();
    public DbSet<LienHe> LienHes => Set<LienHe>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        var u = b.Entity<NguoiDung>(); u.ToTable("NguoiDung");
        u.Property(x => x.HoTen).HasMaxLength(100).IsRequired();
        u.Property(x => x.Email).HasMaxLength(150).IsRequired(); u.HasIndex(x => x.Email).IsUnique();
        u.Property(x => x.SoDienThoai).HasMaxLength(15).IsUnicode(false).IsRequired();
        u.Property(x => x.DiaChi).HasMaxLength(250); u.Property(x => x.MatKhauHash).HasMaxLength(255).IsRequired();
        u.Property(x => x.VaiTro).HasMaxLength(20).IsUnicode(false).HasDefaultValue("KhachHang");
        u.Property(x => x.TrangThai).HasDefaultValue(true); u.Property(x => x.NgayTao).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
        var l = b.Entity<LoaiBatDongSan>(); l.ToTable("LoaiBatDongSan");
        l.Property(x => x.TenLoai).HasMaxLength(100).IsRequired(); l.HasIndex(x => x.TenLoai).IsUnique(); l.Property(x => x.MoTa).HasMaxLength(250);
        var p = b.Entity<BatDongSan>();
        p.ToTable("BatDongSan", t => { t.HasCheckConstraint("CK_BDS_Gia", "[Gia] > 0"); t.HasCheckConstraint("CK_BDS_DienTich", "[DienTich] > 0"); t.HasCheckConstraint("CK_BDS_TrangThai", "[TrangThai] IN ('ChoDuyet','DaDuyet','TuChoi')"); t.HasCheckConstraint("CK_BDS_GiaoDich", "[LoaiGiaoDich] IN ('Ban','ChoThue')"); });
        p.Property(x => x.TieuDe).HasMaxLength(200).IsRequired(); p.Property(x => x.MoTa).IsRequired();
        p.Property(x => x.LoaiGiaoDich).HasMaxLength(10).IsUnicode(false).IsRequired(); p.Property(x => x.Gia).HasPrecision(18, 0);
        p.Property(x => x.TinhThanh).HasMaxLength(100).IsRequired(); p.Property(x => x.QuanHuyen).HasMaxLength(100).IsRequired(); p.Property(x => x.DiaChi).HasMaxLength(250).IsRequired();
        p.Property(x => x.HuongNha).HasMaxLength(30); p.Property(x => x.PhapLy).HasMaxLength(100); p.Property(x => x.AnhDaiDien).HasMaxLength(255);
        p.Property(x => x.TrangThai).HasMaxLength(20).IsUnicode(false).HasDefaultValue(NghiepVu.ChoDuyet); p.Property(x => x.LyDoTuChoi).HasMaxLength(250);
        p.Property(x => x.LuotXem).HasDefaultValue(0); p.Property(x => x.NgayDang).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
        p.HasIndex(x => new { x.TrangThai, x.NgayDang }); p.HasIndex(x => new { x.LoaiGiaoDich, x.TinhThanh });
        p.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId).OnDelete(DeleteBehavior.Restrict);
        p.HasOne(x => x.Loai).WithMany().HasForeignKey(x => x.LoaiId).OnDelete(DeleteBehavior.Restrict);
        var a = b.Entity<AnhBatDongSan>(); a.ToTable("AnhBatDongSan"); a.Property(x => x.DuongDan).HasMaxLength(255).IsRequired(); a.Property(x => x.LaAnhChinh).HasDefaultValue(false);
        a.HasOne(x => x.BatDongSan).WithMany(x => x.Anhs).HasForeignKey(x => x.BatDongSanId).OnDelete(DeleteBehavior.Cascade);
        var y = b.Entity<YeuThich>(); y.ToTable("YeuThich"); y.HasIndex(x => new { x.NguoiDungId, x.BatDongSanId }).IsUnique(); y.Property(x => x.NgayThem).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
        y.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId).OnDelete(DeleteBehavior.Restrict); y.HasOne(x => x.BatDongSan).WithMany().HasForeignKey(x => x.BatDongSanId).OnDelete(DeleteBehavior.Cascade);
        var c = b.Entity<LienHe>(); c.ToTable("LienHe"); c.Property(x => x.HoTen).HasMaxLength(100).IsRequired(); c.Property(x => x.SoDienThoai).HasMaxLength(15).IsUnicode(false).IsRequired(); c.Property(x => x.NoiDung).HasMaxLength(500).IsRequired(); c.Property(x => x.DaXuLy).HasDefaultValue(false); c.Property(x => x.NgayGui).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
        c.HasOne(x => x.BatDongSan).WithMany().HasForeignKey(x => x.BatDongSanId).OnDelete(DeleteBehavior.Cascade); c.HasOne(x => x.NguoiGui).WithMany().HasForeignKey(x => x.NguoiGuiId).OnDelete(DeleteBehavior.Restrict);
    }
}
