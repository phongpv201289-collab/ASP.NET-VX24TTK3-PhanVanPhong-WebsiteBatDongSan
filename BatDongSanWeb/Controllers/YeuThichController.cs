using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using BatDongSanWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
[Authorize]
public class YeuThichController(AppDbContext db) : BaseController
{
    public async Task<IActionResult> Index()
    {
        var ds = await db.YeuThichs.AsNoTracking()
            .Include(x => x.BatDongSan).ThenInclude(x => x.Loai)
            .Where(x => x.NguoiDungId == UserId && x.BatDongSan.TrangThai == NghiepVu.DaDuyet)
            .OrderByDescending(x => x.NgayThem).ThenByDescending(x => x.Id).ToListAsync();
        return View(ds.Select(x => x.BatDongSan).ToList());
    }
    [HttpPost] public async Task<IActionResult> Toggle([FromBody] ToggleVM? vm)
    {
        if (vm == null || !ModelState.IsValid) return BadRequest(new { thongBao = "Dữ liệu không hợp lệ.", loai = "danger" });
        if (!await db.BatDongSans.AnyAsync(x => x.Id == vm.Id && x.TrangThai == NghiepVu.DaDuyet)) return NotFound(new { thongBao = "Không tìm thấy dữ liệu yêu cầu.", loai = "warning" });
        // Khóa theo transaction để hai lần bấm đồng thời không tạo trùng cặp yêu thích.
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var yt = await db.YeuThichs.FirstOrDefaultAsync(x => x.NguoiDungId == UserId && x.BatDongSanId == vm.Id);
        var them = yt == null;
        if (them) db.Add(new YeuThich { NguoiDungId = UserId, BatDongSanId = vm.Id }); else db.Remove(yt!);
        await db.SaveChangesAsync(); await tx.CommitAsync();
        return Json(new { daThich = them, thongBao = them ? "Đã thêm vào danh sách yêu thích." : "Đã bỏ khỏi danh sách yêu thích.", loai = them ? "success" : "info" });
    }
}
