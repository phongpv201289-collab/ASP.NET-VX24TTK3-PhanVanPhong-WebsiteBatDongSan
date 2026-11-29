using System.ComponentModel.DataAnnotations;
using BatDongSanWeb.Models;
namespace BatDongSanWeb.ViewModels;
public class BatDongSanFormVM : IValidatableObject
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề."), StringLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự."), Display(Name = "Tiêu đề tin")]
    public string TieuDe { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mô tả."), Display(Name = "Mô tả chi tiết")] public string MoTa { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng chọn giao dịch."), RegularExpression("^(Ban|ChoThue)$", ErrorMessage = "Loại giao dịch không hợp lệ."), Display(Name = "Loại giao dịch")] public string LoaiGiaoDich { get; set; } = "Ban";
    [Range(typeof(decimal), "1", "999999999999999999", ErrorMessage = "Giá phải lớn hơn 0 và tối đa 18 chữ số."), Display(Name = "Giá (VNĐ)")] public decimal Gia { get; set; }
    [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Diện tích phải lớn hơn 0."), Display(Name = "Diện tích (m²)")] public double DienTich { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành."), StringLength(100, ErrorMessage = "Tỉnh/thành tối đa 100 ký tự."), Display(Name = "Tỉnh / thành phố")] public string TinhThanh { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập quận/huyện."), StringLength(100, ErrorMessage = "Quận/huyện tối đa 100 ký tự."), Display(Name = "Quận / huyện")] public string QuanHuyen { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ."), StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự."), Display(Name = "Địa chỉ cụ thể")] public string DiaChi { get; set; } = "";
    [Range(0, int.MaxValue, ErrorMessage = "Số phòng không được âm."), Display(Name = "Phòng ngủ")] public int? SoPhongNgu { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "Số phòng không được âm."), Display(Name = "Phòng tắm")] public int? SoPhongTam { get; set; }
    [StringLength(30, ErrorMessage = "Hướng nhà tối đa 30 ký tự."), Display(Name = "Hướng nhà")] public string? HuongNha { get; set; }
    [StringLength(100, ErrorMessage = "Pháp lý tối đa 100 ký tự."), Display(Name = "Pháp lý")] public string? PhapLy { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn loại bất động sản."), Display(Name = "Loại bất động sản")] public int LoaiId { get; set; }
    public List<IFormFile> AnhMoi { get; set; } = [];
    public List<int> XoaAnhIds { get; set; } = [];
    public int? AnhChinhId { get; set; }
    public List<AnhBatDongSan> AnhHienCo { get; set; } = [];
    public List<LoaiBatDongSan> CacLoai { get; set; } = [];
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (decimal.Truncate(Gia) != Gia) yield return new("Giá phải là số nguyên theo đơn vị VNĐ.", [nameof(Gia)]);
    }
}
public class TimKiemVM : IValidatableObject
{
    public string? TuKhoa { get; set; }
    public string? LoaiGiaoDich { get; set; }
    public int? LoaiId { get; set; }
    public string? TinhThanh { get; set; }
    [Range(typeof(decimal), "0", "999999999999999999", ErrorMessage = "Giá lọc phải là số không âm.")] public decimal? GiaTu { get; set; }
    [Range(typeof(decimal), "0", "999999999999999999", ErrorMessage = "Giá lọc phải là số không âm.")] public decimal? GiaDen { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "Diện tích lọc phải là số không âm.")] public double? DienTichTu { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "Diện tích lọc phải là số không âm.")] public double? DienTichDen { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "Số phòng phải là số không âm.")] public int? SoPhongNgu { get; set; }
    public string? SapXep { get; set; }
    public int Trang { get; set; } = 1;
    public List<BatDongSan> Tin { get; set; } = [];
    public List<LoaiBatDongSan> CacLoai { get; set; } = [];
    public List<string> CacTinh { get; set; } = [];
    public int Tong { get; set; }
    public int TongTrang => Math.Max(1, (int)Math.Ceiling(Tong / 9d));
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (GiaTu > GiaDen) yield return new("Giá đến phải lớn hơn hoặc bằng giá từ.", [nameof(GiaDen)]);
        if (DienTichTu > DienTichDen) yield return new("Diện tích đến phải lớn hơn hoặc bằng diện tích từ.", [nameof(DienTichDen)]);
    }
}
public class TrangChuVM
{
    public List<BatDongSan> TinMoi { get; set; } = [];
    public List<BatDongSan> TinHot { get; set; } = [];
    public List<LoaiBatDongSan> CacLoai { get; set; } = [];
}
public class LienHeVM
{
    public int BatDongSanId { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập họ tên."), StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự."), Display(Name = "Họ và tên")] public string HoTen { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại."), RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0."), Display(Name = "Số điện thoại")] public string SoDienThoai { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập nội dung."), StringLength(500, ErrorMessage = "Nội dung tối đa 500 ký tự."), Display(Name = "Lời nhắn")] public string NoiDung { get; set; } = "";
}
public class ChiTietVM
{
    public BatDongSan Tin { get; set; } = null!;
    public bool DaThich { get; set; }
    public LienHeVM LienHe { get; set; } = new();
}
public class LoaiVM
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập tên loại."), StringLength(100, ErrorMessage = "Tên loại tối đa 100 ký tự."), Display(Name = "Tên loại")] public string TenLoai { get; set; } = "";
    [StringLength(250, ErrorMessage = "Mô tả tối đa 250 ký tự."), Display(Name = "Mô tả")] public string? MoTa { get; set; }
}
public class NguoiDungDanhSachVM
{
    public List<NguoiDung> Items { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int Trang { get; set; }
    public int Tong { get; set; }
    public int TongTrang => Math.Max(1, (int)Math.Ceiling(Tong / 10d));
}
public record DashboardTinVM(int Id, string TieuDe, string NguoiDang, string Loai, DateTime NgayDang, string TrangThai);
public record DashboardLienHeVM(string NguoiGui, string TieuDeTin, string NoiDung, DateTime NgayGui);
public record DashboardVM(
    int TongTin, int ChoDuyet, int NguoiDung, int LienHeMoi,
    IReadOnlyList<DashboardTinVM> TinChoDuyet,
    IReadOnlyList<DashboardLienHeVM> LienHeChuaXuLy,
    IReadOnlyList<DashboardTinVM> TinGanDay);
public record ToggleVM(int Id);
