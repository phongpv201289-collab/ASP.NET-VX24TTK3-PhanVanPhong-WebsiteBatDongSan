using BatDongSanWeb.Models;
using BatDongSanWeb.Services;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Data;
public static class SeedData
{
    public static async Task RunAsync(AppDbContext db, MatKhauService mk)
    {
        // Tạo bộ mẫu một lần, không khôi phục các loại/tin đã được quản trị viên xóa.
        if (await db.NguoiDungs.AnyAsync(x => x.Email == "admin@batdongsan.vn")) return;
        var admin = new NguoiDung { HoTen = "Quản trị viên", Email = "admin@batdongsan.vn", SoDienThoai = "0" + System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000000, 999999999), MatKhauHash = mk.Bam("Admin@123"), VaiTro = "Admin" };
        db.Add(admin);
        string[] names = ["Căn hộ chung cư", "Nhà phố", "Biệt thự", "Đất nền", "Mặt bằng kinh doanh"];
        var loai = await db.LoaiBatDongSans.ToListAsync();
        foreach (var name in names) if (!loai.Any(x => x.TenLoai == name)) { var item = new LoaiBatDongSan { TenLoai = name }; db.Add(item); loai.Add(item); }
        if (await db.BatDongSans.AnyAsync()) { await db.SaveChangesAsync(); return; }
        string[] titles = ["Căn hộ thoáng sáng, ban công nhìn ra công viên", "Nhà phố hiện đại trong khu dân cư yên tĩnh", "Biệt thự sân vườn, không gian sống rộng mở", "Đất nền vị trí đẹp, đường ô tô thuận tiện", "Mặt bằng kinh doanh ngay trục đường chính", "Căn hộ đầy đủ nội thất, đón nắng mỗi ngày", "Nhà phố hai tầng gần trường học", "Biệt thự ven đô với sân vườn xanh mát", "Đất nền khu dân cư, pháp lý rõ ràng", "Mặt bằng rộng thoáng, phù hợp mở cửa hàng"];
        for (var i=0;i<10;i++) {
            var path = $"/images/property-{i%5+1}.jpg";
            db.Add(new BatDongSan { TieuDe = titles[i], MoTa = "Bất động sản mẫu phục vụ trải nghiệm hệ thống. Không gian thoáng, giao thông thuận tiện, gần các tiện ích sinh hoạt.\nLiên hệ người đăng để được cung cấp thông tin chi tiết và hẹn xem thực tế.", Loai = loai.First(x => x.TenLoai == names[i%5]), NguoiDung = admin, LoaiGiaoDich = i%3 == 0 ? "ChoThue" : "Ban", Gia = i%3 == 0 ? 12000000 + i*1000000 : 1800000000L + i*350000000L, DienTich = 65 + i*15, TinhThanh = i%2 == 0 ? "TP. Hồ Chí Minh" : "Hà Nội", QuanHuyen = i%2 == 0 ? "Thủ Đức" : "Cầu Giấy", DiaChi = $"{15+i*7} Đường số {i+1}, phường Trung Tâm", SoPhongNgu = i%5 == 3 ? null : 2+i%3, SoPhongTam = 2, PhapLy = "Sổ hồng", HuongNha = "Đông Nam", AnhDaiDien = path, TrangThai = NghiepVu.DaDuyet, NgayDang = DateTime.Now.AddDays(-i), LuotXem = 20+i*17, Anhs = [new AnhBatDongSan { DuongDan = path, LaAnhChinh = true }] });
        }
        await db.SaveChangesAsync();
    }
}
