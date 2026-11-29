using BatDongSanWeb.Data;
using BatDongSanWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
[Route("Admin/NguoiDung")]
public class AdminNguoiDungController(AppDbContext db) : AdminBaseController
{
    [HttpGet("")] public async Task<IActionResult> Index(string? tuKhoa, int trang = 1)
    {
        var q = db.NguoiDungs.AsNoTracking(); if (!string.IsNullOrWhiteSpace(tuKhoa)) q = q.Where(x => x.HoTen.Contains(tuKhoa) || x.Email.Contains(tuKhoa));
        var vm = new NguoiDungDanhSachVM { TuKhoa = tuKhoa, Tong = await q.CountAsync() }; vm.Trang = Math.Clamp(trang, 1, vm.TongTrang);
        vm.Items = await q.OrderByDescending(x => x.Id).Skip((vm.Trang-1)*10).Take(10).ToListAsync(); return View(vm);
    }
    [HttpPost("KhoaMo/{id:int}")] public async Task<IActionResult> KhoaMo(int id)
    {
        if (id == UserId) { ThongBao("Bạn không thể tự khóa tài khoản của mình.", "warning"); return RedirectToAction(nameof(Index)); }
        var nd = await db.NguoiDungs.FindAsync(id); if (nd == null) return NotFound(); nd.TrangThai = !nd.TrangThai; await db.SaveChangesAsync();
        ThongBao(nd.TrangThai ? "Đã mở khóa tài khoản người dùng." : "Đã khóa tài khoản người dùng."); return RedirectToAction(nameof(Index));
    }
}
