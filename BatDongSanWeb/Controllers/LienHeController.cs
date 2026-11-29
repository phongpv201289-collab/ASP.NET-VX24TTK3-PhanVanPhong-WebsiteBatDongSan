using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using BatDongSanWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
public class LienHeController(AppDbContext db) : BaseController
{
    [HttpPost] public async Task<IActionResult> Gui([Bind(Prefix = "LienHe")] LienHeVM vm)
    {
        var tin = await db.BatDongSans.AsNoTracking().Include(x => x.Anhs).Include(x => x.Loai).Include(x => x.NguoiDung).FirstOrDefaultAsync(x => x.Id == vm.BatDongSanId && x.TrangThai == NghiepVu.DaDuyet);
        if (tin == null) return NotFound();
        if (!ModelState.IsValid) return View("~/Views/BatDongSan/ChiTiet.cshtml", new ChiTietVM { Tin = tin, LienHe = vm, DaThich = UserId > 0 && await db.YeuThichs.AnyAsync(x => x.NguoiDungId == UserId && x.BatDongSanId == tin.Id) });
        db.Add(new LienHe { BatDongSanId = tin.Id, NguoiGuiId = UserId > 0 ? UserId : null, HoTen = vm.HoTen.Trim(), SoDienThoai = vm.SoDienThoai, NoiDung = vm.NoiDung.Trim() });
        await db.SaveChangesAsync(); ThongBao("Gửi liên hệ thành công, người đăng tin sẽ liên hệ lại với bạn."); return RedirectToAction("ChiTiet", "BatDongSan", new { id = tin.Id });
    }
    [Authorize] public async Task<IActionResult> NhanDuoc() => View(await db.LienHes.AsNoTracking().Include(x => x.BatDongSan).Where(x => x.BatDongSan.NguoiDungId == UserId).OrderByDescending(x => x.NgayGui).ToListAsync());
    [Authorize, HttpPost] public async Task<IActionResult> DaXuLy(int id)
    {
        var c = await db.LienHes.Include(x => x.BatDongSan).FirstOrDefaultAsync(x => x.Id == id); if (c == null) return NotFound();
        if (c.BatDongSan.NguoiDungId != UserId) return Forbid(); c.DaXuLy = true; await db.SaveChangesAsync(); ThongBao("Đã đánh dấu liên hệ được xử lý."); return RedirectToAction(nameof(NhanDuoc));
    }
}

