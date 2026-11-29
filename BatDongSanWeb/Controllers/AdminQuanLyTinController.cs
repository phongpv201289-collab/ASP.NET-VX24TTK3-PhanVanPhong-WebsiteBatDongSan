using BatDongSanWeb.Data;
using BatDongSanWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
[Route("Admin/QuanLyTin")]
public class AdminQuanLyTinController(AppDbContext db, TinService service) : AdminBaseController
{
    [HttpGet("")] public async Task<IActionResult> Index(string? trangThai)
    {
        ViewBag.TrangThai = trangThai; var q = db.BatDongSans.AsNoTracking().Include(x => x.NguoiDung).Include(x => x.Loai).AsQueryable();
        if (!string.IsNullOrEmpty(trangThai)) q = q.Where(x => x.TrangThai == trangThai);
        return View(await q.OrderByDescending(x => x.NgayDang).ToListAsync());
    }
    [HttpPost("Xoa/{id:int}")] public async Task<IActionResult> Xoa(int id)
    {
        var tin = await db.BatDongSans.FindAsync(id); if (tin == null) return NotFound();
        await service.XoaAsync(tin); ThongBao("Xóa tin thành công."); return RedirectToAction(nameof(Index));
    }
}
