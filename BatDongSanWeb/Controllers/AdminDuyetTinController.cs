using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
[Route("Admin/DuyetTin")]
public class AdminDuyetTinController(AppDbContext db) : AdminBaseController
{
    [HttpGet("")] public async Task<IActionResult> Index() => View(await db.BatDongSans.AsNoTracking().Include(x => x.NguoiDung).Include(x => x.Loai).Where(x => x.TrangThai == NghiepVu.ChoDuyet).OrderBy(x => x.NgayDang).ToListAsync());
    [HttpPost("Duyet/{id:int}")] public async Task<IActionResult> Duyet(int id)
    {
        var tin = await db.BatDongSans.FindAsync(id); if (tin == null) return NotFound();
        if (tin.TrangThai != NghiepVu.ChoDuyet) { ThongBao("Tin không còn ở trạng thái chờ duyệt.", "warning"); return RedirectToAction(nameof(Index)); }
        tin.TrangThai = NghiepVu.DaDuyet; tin.LyDoTuChoi = null; await db.SaveChangesAsync(); ThongBao("Đã duyệt tin đăng."); return RedirectToAction(nameof(Index));
    }
    [HttpPost("TuChoi/{id:int}")] public async Task<IActionResult> TuChoi(int id, string? lyDo)
    {
        var tin = await db.BatDongSans.FindAsync(id); if (tin == null) return NotFound();
        if (string.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length > 250) { ThongBao("Vui lòng nhập lý do từ chối từ 1 đến 250 ký tự.", "danger"); return RedirectToAction(nameof(Index)); }
        if (tin.TrangThai != NghiepVu.ChoDuyet) { ThongBao("Tin không còn ở trạng thái chờ duyệt.", "warning"); return RedirectToAction(nameof(Index)); }
        tin.TrangThai = NghiepVu.TuChoi; tin.LyDoTuChoi = lyDo.Trim(); await db.SaveChangesAsync(); ThongBao("Đã từ chối tin đăng."); return RedirectToAction(nameof(Index));
    }
}
