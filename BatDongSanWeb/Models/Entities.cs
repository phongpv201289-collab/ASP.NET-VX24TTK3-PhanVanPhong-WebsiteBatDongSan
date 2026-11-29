namespace BatDongSanWeb.Models;

public static class NghiepVu
{
    public const string ChoDuyet = "ChoDuyet", DaDuyet = "DaDuyet", TuChoi = "TuChoi";
    public static string TenTrangThai(string s) => s switch { DaDuyet => "Đã duyệt", TuChoi => "Từ chối", _ => "Chờ duyệt" };
}
public class NguoiDung
{
    public int Id { get; set; }
    public string HoTen { get; set; } = "";
    public string Email { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string? DiaChi { get; set; }
    public string MatKhauHash { get; set; } = "";
    public string VaiTro { get; set; } = "KhachHang";
    public bool TrangThai { get; set; } = true;
    public DateTime NgayTao { get; set; } = DateTime.Now;
}
public class LoaiBatDongSan
{
    public int Id { get; set; }
    public string TenLoai { get; set; } = "";
    public string? MoTa { get; set; }
}
public class BatDongSan
{
    public int Id { get; set; }
    public string TieuDe { get; set; } = "";
    public string MoTa { get; set; } = "";
    public string LoaiGiaoDich { get; set; } = "Ban";
    public decimal Gia { get; set; }
    public double DienTich { get; set; }
    public string TinhThanh { get; set; } = "";
    public string QuanHuyen { get; set; } = "";
    public string DiaChi { get; set; } = "";
    public int? SoPhongNgu { get; set; }
    public int? SoPhongTam { get; set; }
    public string? HuongNha { get; set; }
    public string? PhapLy { get; set; }
    public string? AnhDaiDien { get; set; }
    public string TrangThai { get; set; } = NghiepVu.ChoDuyet;
    public string? LyDoTuChoi { get; set; }
    public int LuotXem { get; set; }
    public DateTime NgayDang { get; set; } = DateTime.Now;
    public int NguoiDungId { get; set; }
    public NguoiDung NguoiDung { get; set; } = null!;
    public int LoaiId { get; set; }
    public LoaiBatDongSan Loai { get; set; } = null!;
    public List<AnhBatDongSan> Anhs { get; set; } = [];
}
public class AnhBatDongSan
{
    public int Id { get; set; }
    public int BatDongSanId { get; set; }
    public BatDongSan BatDongSan { get; set; } = null!;
    public string DuongDan { get; set; } = "";
    public bool LaAnhChinh { get; set; }
}
public class YeuThich
{
    public int Id { get; set; }
    public int NguoiDungId { get; set; }
    public NguoiDung NguoiDung { get; set; } = null!;
    public int BatDongSanId { get; set; }
    public BatDongSan BatDongSan { get; set; } = null!;
    public DateTime NgayThem { get; set; } = DateTime.Now;
}
public class LienHe
{
    public int Id { get; set; }
    public int BatDongSanId { get; set; }
    public BatDongSan BatDongSan { get; set; } = null!;
    public int? NguoiGuiId { get; set; }
    public NguoiDung? NguoiGui { get; set; }
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public bool DaXuLy { get; set; }
    public DateTime NgayGui { get; set; } = DateTime.Now;
}
