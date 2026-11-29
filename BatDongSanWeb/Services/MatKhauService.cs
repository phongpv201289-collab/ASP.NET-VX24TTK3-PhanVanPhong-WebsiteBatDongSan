namespace BatDongSanWeb.Services;
public class MatKhauService
{
    public string Bam(string value) => BCrypt.Net.BCrypt.HashPassword(value);
    public bool KiemTra(string value, string hash) => BCrypt.Net.BCrypt.Verify(value, hash);
}
