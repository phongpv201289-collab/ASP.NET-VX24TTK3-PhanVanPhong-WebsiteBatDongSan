using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using BatDongSanWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
[Route("Admin/LoaiBds")]
public class AdminLoaiBdsController(AppDbContext db) : AdminBaseController
{
    [HttpGet("")] public async Task<IActionResult> Index() => View(await db.LoaiBatDongSans.AsNoTracking().OrderBy(x => x.Id).ToListAsync());
    [HttpGet("Them")] public IActionResult Them() => View("Form", new LoaiVM());
    [HttpPost("Them")] public async Task<IActionResult> Them(LoaiVM vm)
    {
        if (!ModelState.IsValid) return View("Form", vm); await KiemTraTen(vm); if (!ModelState.IsValid) return View("Form", vm);
        db.Add(new LoaiBatDongSan { TenLoai = vm.TenLoai.Trim(), MoTa = vm.MoTa }); await db.SaveChangesAsync(); ThongBao("Thêm loại bất động sản thành công."); return RedirectToAction(nameof(Index));
    }
    [HttpGet("Sua/{id:int}")] public async Task<IActionResult> Sua(int id)
    { var l = await db.LoaiBatDongSans.FindAsync(id); return l == null ? NotFound() : View("Form", new LoaiVM { Id = id, TenLoai = l.TenLoai, MoTa = l.MoTa }); }
    [HttpPost("Sua/{id:int}")] public async Task<IActionResult> Sua(int id, LoaiVM vm)
    {
        var l = await db.LoaiBatDongSans.FindAsync(id); if (l == null) return NotFound(); vm.Id = id;
        if (!ModelState.IsValid) return View("Form", vm); await KiemTraTen(vm); if (!ModelState.IsValid) return View("Form", vm);
        l.TenLoai = vm.TenLoai.Trim(); l.MoTa = vm.MoTa; await db.SaveChangesAsync(); ThongBao("Cập nhật loại bất động sản thành công."); return RedirectToAction(nameof(Index));
    }
    private async Task KiemTraTen(LoaiVM vm) { if (await db.LoaiBatDongSans.AnyAsync(x => x.Id != vm.Id && x.TenLoai == vm.TenLoai.Trim())) ModelState.AddModelError(nameof(vm.TenLoai), "Tên loại đã tồn tại."); }
    [HttpPost("Xoa/{id:int}")] public async Task<IActionResult> Xoa(int id)
    {
        var l = await db.LoaiBatDongSans.FindAsync(id); if (l == null) return NotFound();
        if (await db.BatDongSans.AnyAsync(x => x.LoaiId == id)) ThongBao("Không thể xóa loại bất động sản đang có tin đăng.", "danger");
        else { db.Remove(l); await db.SaveChangesAsync(); ThongBao("Xóa loại bất động sản thành công."); }
        return RedirectToAction(nameof(Index));
    }
}
