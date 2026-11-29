using BatDongSanWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
[Route("Admin/LienHe")]
public class AdminLienHeController(AppDbContext db) : AdminBaseController
{
    [HttpGet("")] public async Task<IActionResult> Index() => View(await db.LienHes.AsNoTracking().Include(x => x.BatDongSan).Include(x => x.NguoiGui).OrderByDescending(x => x.NgayGui).ToListAsync());
    [HttpPost("Xoa/{id:int}")] public async Task<IActionResult> Xoa(int id)
    { var c = await db.LienHes.FindAsync(id); if (c == null) return NotFound(); db.Remove(c); await db.SaveChangesAsync(); ThongBao("Xóa liên hệ thành công."); return RedirectToAction(nameof(Index)); }
}
