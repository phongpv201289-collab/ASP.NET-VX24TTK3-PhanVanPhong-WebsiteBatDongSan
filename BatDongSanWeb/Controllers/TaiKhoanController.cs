using System.Security.Claims;
using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using BatDongSanWeb.Services;
using BatDongSanWeb.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
public class TaiKhoanController(AppDbContext db, MatKhauService mk) : BaseController
{
    [HttpGet] public IActionResult DangKy() => View(new DangKyVM());
    [HttpPost] public async Task<IActionResult> DangKy(DangKyVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        vm.Email = vm.Email.Trim().ToLowerInvariant();
        if (await db.NguoiDungs.AnyAsync(x => x.Email == vm.Email)) { ModelState.AddModelError(nameof(vm.Email), "Email đã được sử dụng."); return View(vm); }
        db.Add(new NguoiDung { HoTen = vm.HoTen.Trim(), Email = vm.Email, SoDienThoai = vm.SoDienThoai, MatKhauHash = mk.Bam(vm.MatKhau) });
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        { ModelState.AddModelError(nameof(vm.Email), "Email đã được sử dụng."); return View(vm); }
        ThongBao("Đăng ký tài khoản thành công, vui lòng đăng nhập."); return RedirectToAction(nameof(DangNhap));
    }
    [HttpGet] public IActionResult DangNhap(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl) && TempData.Peek("TB_NoiDung") == null) ThongBao("Vui lòng đăng nhập để tiếp tục.", "warning");
        return View(new DangNhapVM { ReturnUrl = returnUrl });
    }
    [HttpPost] public async Task<IActionResult> DangNhap(DangNhapVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var nd = await db.NguoiDungs.FirstOrDefaultAsync(x => x.Email == vm.Email.Trim().ToLowerInvariant());
        if (nd == null || !mk.KiemTra(vm.MatKhau, nd.MatKhauHash)) { ThongBao("Email hoặc mật khẩu không chính xác.", "danger"); return View(vm); }
        if (!nd.TrangThai) { ThongBao("Tài khoản của bạn đã bị khóa.", "danger"); return View(vm); }
        await DangNhapCookie(nd); ThongBao($"Đăng nhập thành công. Xin chào, {nd.HoTen}!");
        if (nd.VaiTro == "Admin") return RedirectToAction("Index", "AdminDashboard");
        return Url.IsLocalUrl(vm.ReturnUrl) ? LocalRedirect(vm.ReturnUrl!) : RedirectToAction("Index", "Home");
    }
    private Task DangNhapCookie(NguoiDung nd) => HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(new[] {
        new Claim(ClaimTypes.NameIdentifier, nd.Id.ToString()), new Claim(ClaimTypes.Name, nd.HoTen), new Claim(ClaimTypes.Email, nd.Email), new Claim(ClaimTypes.Role, nd.VaiTro)
    }, CookieAuthenticationDefaults.AuthenticationScheme)));
    [HttpPost, Authorize] public async Task<IActionResult> DangXuat()
    { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); ThongBao("Đăng xuất thành công."); return RedirectToAction("Index", "Home"); }
    [HttpGet] public IActionResult QuenMatKhau() => View(new QuenMatKhauVM());
    [HttpPost] public async Task<IActionResult> QuenMatKhau(QuenMatKhauVM vm)
    {
        HttpContext.Session.Remove("QMK_UserId"); HttpContext.Session.Remove("QMK_Expires");
        if (!ModelState.IsValid) return View(vm);
        var nd = await db.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(x => x.Email == vm.Email.Trim().ToLowerInvariant() && x.SoDienThoai == vm.SoDienThoai);
        if (nd == null) { ThongBao("Thông tin không chính xác.", "danger"); return View(vm); }
        HttpContext.Session.SetInt32("QMK_UserId", nd.Id); HttpContext.Session.SetString("QMK_Expires", DateTimeOffset.UtcNow.AddMinutes(10).ToUnixTimeSeconds().ToString());
        return RedirectToAction(nameof(DatMatKhauMoi));
    }
    private int? ResetId()
    {
        var valid = long.TryParse(HttpContext.Session.GetString("QMK_Expires"), out var exp) && exp > DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (valid) return HttpContext.Session.GetInt32("QMK_UserId");
        HttpContext.Session.Remove("QMK_UserId"); return null;
    }
    [HttpGet] public IActionResult DatMatKhauMoi() => ResetId() == null ? RedirectToAction(nameof(QuenMatKhau)) : View(new DatMatKhauMoiVM());
    [HttpPost] public async Task<IActionResult> DatMatKhauMoi(DatMatKhauMoiVM vm)
    {
        var id = ResetId(); if (id == null) return RedirectToAction(nameof(QuenMatKhau)); if (!ModelState.IsValid) return View(vm);
        var nd = await db.NguoiDungs.FindAsync(id); if (nd == null) return RedirectToAction(nameof(QuenMatKhau));
        nd.MatKhauHash = mk.Bam(vm.MatKhauMoi); await db.SaveChangesAsync(); HttpContext.Session.Remove("QMK_UserId"); HttpContext.Session.Remove("QMK_Expires");
        ThongBao("Đặt lại mật khẩu thành công, vui lòng đăng nhập."); return RedirectToAction(nameof(DangNhap));
    }
    [Authorize, HttpGet] public async Task<IActionResult> HoSo()
    {
        var nd = await db.NguoiDungs.AsNoTracking().FirstAsync(x => x.Id == UserId);
        return View(new HoSoVM { HoTen = nd.HoTen, SoDienThoai = nd.SoDienThoai, DiaChi = nd.DiaChi, Email = nd.Email });
    }
    [Authorize, HttpPost] public async Task<IActionResult> HoSo(HoSoVM vm)
    {
        var nd = await db.NguoiDungs.FirstAsync(x => x.Id == UserId); vm.Email = nd.Email; if (!ModelState.IsValid) return View(vm);
        nd.HoTen = vm.HoTen.Trim(); nd.SoDienThoai = vm.SoDienThoai; nd.DiaChi = vm.DiaChi; await db.SaveChangesAsync(); await DangNhapCookie(nd);
        ThongBao("Cập nhật thông tin cá nhân thành công."); return RedirectToAction(nameof(HoSo));
    }
    [Authorize, HttpGet] public IActionResult DoiMatKhau() => View(new DoiMatKhauVM());
    [Authorize, HttpPost] public async Task<IActionResult> DoiMatKhau(DoiMatKhauVM vm)
    {
        if (!ModelState.IsValid) return View(vm); var nd = await db.NguoiDungs.FirstAsync(x => x.Id == UserId);
        if (!mk.KiemTra(vm.MatKhauCu, nd.MatKhauHash)) { ModelState.AddModelError(nameof(vm.MatKhauCu), "Mật khẩu cũ không chính xác."); return View(vm); }
        nd.MatKhauHash = mk.Bam(vm.MatKhauMoi); await db.SaveChangesAsync(); ThongBao("Đổi mật khẩu thành công."); return RedirectToAction(nameof(HoSo));
    }
    public IActionResult TuChoiTruyCap() { Response.StatusCode = 403; ViewBag.Ma = 403; return View("~/Views/Home/TrangLoi.cshtml"); }
}
