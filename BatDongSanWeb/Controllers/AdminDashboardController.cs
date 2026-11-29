using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using BatDongSanWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
[Route("Admin/Dashboard")]
public class AdminDashboardController(AppDbContext db) : AdminBaseController
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var soTinTheoTrangThai = await db.BatDongSans
            .GroupBy(tin => tin.TrangThai)
            .Select(nhom => new { TrangThai = nhom.Key, SoTin = nhom.Count() })
            .ToDictionaryAsync(nhom => nhom.TrangThai, nhom => nhom.SoTin, cancellationToken);

        var tinChoDuyet = await db.BatDongSans.AsNoTracking()
            .Where(tin => tin.TrangThai == NghiepVu.ChoDuyet)
            .OrderBy(tin => tin.NgayDang).ThenBy(tin => tin.Id)
            .Take(4)
            .Select(tin => new DashboardTinVM(tin.Id, tin.TieuDe, tin.NguoiDung.HoTen,
                tin.Loai.TenLoai, tin.NgayDang, tin.TrangThai))
            .ToListAsync(cancellationToken);

        var lienHeChuaXuLy = db.LienHes.AsNoTracking().Where(lienHe => !lienHe.DaXuLy);
        var lienHeGanDay = await lienHeChuaXuLy
            .OrderByDescending(lienHe => lienHe.NgayGui).ThenByDescending(lienHe => lienHe.Id)
            .Take(4)
            .Select(lienHe => new DashboardLienHeVM(lienHe.HoTen, lienHe.BatDongSan.TieuDe,
                lienHe.NoiDung, lienHe.NgayGui))
            .ToListAsync(cancellationToken);

        var tinGanDay = await db.BatDongSans.AsNoTracking()
            .OrderByDescending(tin => tin.NgayDang).ThenByDescending(tin => tin.Id)
            .Take(5)
            .Select(tin => new DashboardTinVM(tin.Id, tin.TieuDe, tin.NguoiDung.HoTen,
                tin.Loai.TenLoai, tin.NgayDang, tin.TrangThai))
            .ToListAsync(cancellationToken);

        return View(new DashboardVM(
            soTinTheoTrangThai.Values.Sum(),
            soTinTheoTrangThai.GetValueOrDefault(NghiepVu.ChoDuyet),
            await db.NguoiDungs.CountAsync(cancellationToken),
            await lienHeChuaXuLy.CountAsync(cancellationToken),
            tinChoDuyet,
            lienHeGanDay,
            tinGanDay));
    }
}
