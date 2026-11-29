using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using BatDongSanWeb.Services;
using BatDongSanWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
public class BatDongSanController(AppDbContext db, TinService service) : BaseController
{
    public async Task<IActionResult> Index(TimKiemVM tk)
    {
        tk.CacLoai = await db.LoaiBatDongSans.AsNoTracking().ToListAsync();
        tk.CacTinh = await db.BatDongSans.AsNoTracking().Where(x => x.TrangThai == NghiepVu.DaDuyet).Select(x => x.TinhThanh).Distinct().Order().ToListAsync();
        if (!ModelState.IsValid) return View(tk);
        var q = db.BatDongSans.AsNoTracking().Include(x => x.Loai).Where(x => x.TrangThai == NghiepVu.DaDuyet);
        if (!string.IsNullOrWhiteSpace(tk.TuKhoa)) { var kw = tk.TuKhoa.Trim(); q = q.Where(x => x.TieuDe.Contains(kw) || x.DiaChi.Contains(kw)); }
        if (!string.IsNullOrEmpty(tk.LoaiGiaoDich)) q = q.Where(x => x.LoaiGiaoDich == tk.LoaiGiaoDich);
        if (tk.LoaiId.HasValue) q = q.Where(x => x.LoaiId == tk.LoaiId);
        if (!string.IsNullOrEmpty(tk.TinhThanh)) q = q.Where(x => x.TinhThanh == tk.TinhThanh);
        if (tk.GiaTu.HasValue) q = q.Where(x => x.Gia >= tk.GiaTu);
        if (tk.GiaDen.HasValue) q = q.Where(x => x.Gia <= tk.GiaDen);
        if (tk.DienTichTu.HasValue) q = q.Where(x => x.DienTich >= tk.DienTichTu);
        if (tk.DienTichDen.HasValue) q = q.Where(x => x.DienTich <= tk.DienTichDen);
        if (tk.SoPhongNgu.HasValue) q = q.Where(x => x.SoPhongNgu >= tk.SoPhongNgu);
        q = tk.SapXep switch { "gia-tang" => q.OrderBy(x => x.Gia).ThenByDescending(x => x.Id), "gia-giam" => q.OrderByDescending(x => x.Gia).ThenByDescending(x => x.Id), _ => q.OrderByDescending(x => x.NgayDang).ThenByDescending(x => x.Id) };
        tk.Tong = await q.CountAsync(); tk.Trang = Math.Clamp(tk.Trang, 1, tk.TongTrang);
        tk.Tin = await q.Skip((tk.Trang-1)*9).Take(9).ToListAsync(); return View(tk);
    }
    public async Task<IActionResult> ChiTiet(int id)
    {
        var vm = await TaoChiTietAsync(id); if (vm == null) return NotFound();
        await db.BatDongSans.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.LuotXem, x => x.LuotXem+1));
        vm.Tin.LuotXem++; return View(vm);
    }

    [Route(UploadService.DuongDanAnh + "{tenTep}")]
    [AcceptVerbs("GET", "HEAD")]
    public async Task<IActionResult> XemAnh(string tenTep, [FromServices] UploadService upload, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        if (upload.TimTepAnh(tenTep) is not { } tep) return NotFound();

        var duongDan = UploadService.DuongDanAnh + tenTep.ToLowerInvariant();
        var nguoiXem = UserId;
        var laAdmin = User.IsInRole("Admin");
        var duocXem = await db.AnhBatDongSans.AnyAsync(anh => anh.DuongDan == duongDan &&
            (anh.BatDongSan.TrangThai == NghiepVu.DaDuyet || anh.BatDongSan.NguoiDungId == nguoiXem || laAdmin),
            cancellationToken);

        if (!duocXem || !System.IO.File.Exists(tep.DuongDanVatLy)) return NotFound();
        return PhysicalFile(tep.DuongDanVatLy, tep.KieuNoiDung);
    }

    private async Task<ChiTietVM?> TaoChiTietAsync(int id)
    {
        var tin = await db.BatDongSans.AsNoTracking().Include(x => x.Loai).Include(x => x.Anhs).Include(x => x.NguoiDung).FirstOrDefaultAsync(x => x.Id == id);
        if (tin == null || (tin.TrangThai != NghiepVu.DaDuyet && !SoHuu(tin))) return null;
        var nd = UserId > 0 ? await db.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == UserId) : null;
        return new ChiTietVM { Tin = tin, DaThich = UserId > 0 && await db.YeuThichs.AnyAsync(x => x.NguoiDungId == UserId && x.BatDongSanId == id), LienHe = new LienHeVM { BatDongSanId = id, HoTen = nd?.HoTen ?? "", SoDienThoai = nd?.SoDienThoai ?? "" } };
    }
    [Authorize, HttpGet] public async Task<IActionResult> DangTin() => View("Form", await NapForm(new()));
    [Authorize, HttpPost] public async Task<IActionResult> DangTin(BatDongSanFormVM vm)
    {
        if (!await db.LoaiBatDongSans.AnyAsync(x => x.Id == vm.LoaiId)) ModelState.AddModelError(nameof(vm.LoaiId), "Loại bất động sản không tồn tại.");
        if (!ModelState.IsValid) return View("Form", await NapForm(vm));
        try { await service.LuuAsync(vm, new BatDongSan { NguoiDungId = UserId }); }
        catch (UploadException e) { ModelState.AddModelError(nameof(vm.AnhMoi), e.Message); return View("Form", await NapForm(vm)); }
        ThongBao("Đăng tin thành công, tin đang chờ quản trị viên duyệt."); return RedirectToAction(nameof(TinCuaToi));
    }
    [Authorize] public async Task<IActionResult> TinCuaToi() => View(await db.BatDongSans.AsNoTracking().Include(x => x.Loai).Where(x => x.NguoiDungId == UserId).OrderByDescending(x => x.NgayDang).ToListAsync());
    [Authorize, HttpGet] public async Task<IActionResult> Sua(int id)
    {
        var tin = await db.BatDongSans.AsNoTracking().Include(x => x.Anhs).FirstOrDefaultAsync(x => x.Id == id);
        if (tin == null) return NotFound(); if (!SoHuu(tin)) return Forbid();
        return View("Form", await NapForm(new BatDongSanFormVM { Id = tin.Id, TieuDe = tin.TieuDe, MoTa = tin.MoTa, LoaiGiaoDich = tin.LoaiGiaoDich, Gia = tin.Gia, DienTich = tin.DienTich, TinhThanh = tin.TinhThanh, QuanHuyen = tin.QuanHuyen, DiaChi = tin.DiaChi, LoaiId = tin.LoaiId, SoPhongNgu = tin.SoPhongNgu, SoPhongTam = tin.SoPhongTam, HuongNha = tin.HuongNha, PhapLy = tin.PhapLy, AnhHienCo = tin.Anhs, AnhChinhId = tin.Anhs.FirstOrDefault(x => x.LaAnhChinh)?.Id }));
    }
    [Authorize, HttpPost] public async Task<IActionResult> Sua(int id, BatDongSanFormVM vm)
    {
        var tin = await db.BatDongSans.Include(x => x.Anhs).FirstOrDefaultAsync(x => x.Id == id);
        if (tin == null) return NotFound(); if (!SoHuu(tin)) return Forbid(); vm.Id = id; vm.AnhHienCo = tin.Anhs;
        if (!await db.LoaiBatDongSans.AnyAsync(x => x.Id == vm.LoaiId)) ModelState.AddModelError(nameof(vm.LoaiId), "Loại bất động sản không tồn tại.");
        if (!ModelState.IsValid) return View("Form", await NapForm(vm));
        try { await service.LuuAsync(vm, tin); }
        catch (UploadException e) { ModelState.AddModelError(nameof(vm.AnhMoi), e.Message); return View("Form", await NapForm(vm)); }
        ThongBao("Cập nhật tin thành công, tin đang chờ duyệt lại."); return RedirectToAction(nameof(TinCuaToi));
    }
    [Authorize, HttpPost] public async Task<IActionResult> Xoa(int id)
    {
        var tin = await db.BatDongSans.FindAsync(id); if (tin == null) return NotFound(); if (!SoHuu(tin)) return Forbid();
        await service.XoaAsync(tin); ThongBao("Xóa tin thành công."); return RedirectToAction(nameof(TinCuaToi));
    }
    private bool SoHuu(BatDongSan tin) => tin.NguoiDungId == UserId || User.IsInRole("Admin");
    private async Task<BatDongSanFormVM> NapForm(BatDongSanFormVM vm) { vm.CacLoai = await db.LoaiBatDongSans.AsNoTracking().ToListAsync(); return vm; }
}
