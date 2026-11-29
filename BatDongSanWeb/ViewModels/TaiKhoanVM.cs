using System.ComponentModel.DataAnnotations;
namespace BatDongSanWeb.ViewModels;
public class HoSoVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên."), StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    [Display(Name = "Họ và tên")] public string HoTen { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại."), RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")]
    [Display(Name = "Số điện thoại")] public string SoDienThoai { get; set; } = "";
    [StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự."), Display(Name = "Địa chỉ")] public string? DiaChi { get; set; }
    public string? Email { get; set; }
}
public class DangNhapVM
{
    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu."), DataType(DataType.Password), Display(Name = "Mật khẩu")]
    public string MatKhau { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
public class DangKyVM : HoSoVM
{
    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public new string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu."), RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$", ErrorMessage = "Mật khẩu tối thiểu 6 ký tự, gồm chữ và số."), StringLength(72, ErrorMessage = "Mật khẩu tối đa 72 ký tự."), DataType(DataType.Password), Display(Name = "Mật khẩu")]
    public string MatKhau { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu."), Compare(nameof(MatKhau), ErrorMessage = "Mật khẩu nhập lại không khớp."), DataType(DataType.Password), Display(Name = "Nhập lại mật khẩu")]
    public string NhapLaiMatKhau { get; set; } = "";
}
public class QuenMatKhauVM
{
    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại."), RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0."), Display(Name = "Số điện thoại đã đăng ký")]
    public string SoDienThoai { get; set; } = "";
}
public class DatMatKhauMoiVM
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới."), RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$", ErrorMessage = "Mật khẩu tối thiểu 6 ký tự, gồm chữ và số."), StringLength(72, ErrorMessage = "Mật khẩu tối đa 72 ký tự."), DataType(DataType.Password), Display(Name = "Mật khẩu mới")]
    public string MatKhauMoi { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu."), Compare(nameof(MatKhauMoi), ErrorMessage = "Mật khẩu nhập lại không khớp."), DataType(DataType.Password), Display(Name = "Nhập lại mật khẩu mới")]
    public string NhapLaiMatKhau { get; set; } = "";
}
public class DoiMatKhauVM : DatMatKhauMoiVM
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu cũ."), DataType(DataType.Password), Display(Name = "Mật khẩu cũ")]
    public string MatKhauCu { get; set; } = "";
}
