namespace BatDongSanWeb.Services;
public class UploadService(IWebHostEnvironment env, ILogger<UploadService> log)
{
    public const string LoiAnh = "Chỉ chấp nhận ảnh JPG, PNG, WEBP dung lượng tối đa 5MB.";
    public const string DuongDanAnh = "/uploads/batdongsan/";
    private string Folder => Path.Combine(env.WebRootPath, "uploads", "batdongsan");

    public (string DuongDanVatLy, string KieuNoiDung)? TimTepAnh(string tenTep)
    {
        if (tenTep != Path.GetFileName(tenTep) ||
            !Guid.TryParseExact(Path.GetFileNameWithoutExtension(tenTep), "N", out var id)) return null;

        var ext = Path.GetExtension(tenTep).ToLowerInvariant();
        var mime = KieuNoiDungAnh(ext);
        return mime is null ? null : (Path.Combine(Folder, id.ToString("N") + ext), mime);
    }

    private static string? KieuNoiDungAnh(string ext) => ext switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => null
    };

    public async Task KiemTraAsync(IReadOnlyList<IFormFile> files, int soAnhConLai)
    {
        if (soAnhConLai + files.Count is < 1 or > 8) throw new UploadException("Mỗi tin cần từ 1 đến 8 ảnh.");
        foreach (var f in files)
        {
            var ext = Path.GetExtension(f.FileName).ToLowerInvariant();
            var mime = KieuNoiDungAnh(ext);
            if (f.Length is <= 0 or > 5 * 1024 * 1024 || mime is null || f.ContentType != mime) throw new UploadException(LoiAnh);
            await using var stream = f.OpenReadStream();
            var bytes = new byte[12]; var n = await stream.ReadAtLeastAsync(bytes, 12, false);
            var ok = ext switch {
                ".jpg" or ".jpeg" => n >= 3 && bytes[0] == 0xff && bytes[1] == 0xd8 && bytes[2] == 0xff,
                ".png" => n >= 8 && bytes.AsSpan(0,8).SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}),
                ".webp" => n == 12 && System.Text.Encoding.ASCII.GetString(bytes,0,4) == "RIFF" && System.Text.Encoding.ASCII.GetString(bytes,8,4) == "WEBP", _ => false };
            if (!ok) throw new UploadException(LoiAnh);
        }
    }
    public async Task<List<string>> LuuAsync(IReadOnlyList<IFormFile> files)
    {
        Directory.CreateDirectory(Folder); List<string> paths = [];
        try
        {
            foreach (var f in files)
            {
                var name = Guid.NewGuid().ToString("N") + Path.GetExtension(f.FileName).ToLowerInvariant();
                paths.Add(DuongDanAnh + name);
                await using var stream = new FileStream(Path.Combine(Folder,name), FileMode.CreateNew);
                await f.CopyToAsync(stream);
            }
            return paths;
        }
        catch { Xoa(paths); throw; }
    }
    public void Xoa(IEnumerable<string> paths)
    {
        foreach (var path in paths.Where(x => x.StartsWith(DuongDanAnh, StringComparison.Ordinal)))
        {
            // Chỉ xóa tên file GUID trong thư mục upload của ứng dụng.
            var name = Path.GetFileName(path);
            if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(name), "N", out _)) continue;
            try { File.Delete(Path.Combine(Folder, name)); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { log.LogWarning(e, "Không xóa được ảnh {File}", name); }
        }
    }
}
public class UploadException(string message) : Exception(message);
