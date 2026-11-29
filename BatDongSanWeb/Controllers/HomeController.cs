using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using BatDongSanWeb.ViewModels;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Controllers;
public class HomeController(AppDbContext db, ILogger<HomeController> log) : BaseController
{
    public async Task<IActionResult> Index()
    {
        var q = db.BatDongSans.AsNoTracking().Include(x => x.Loai).Where(x => x.TrangThai == NghiepVu.DaDuyet);
        return View(new TrangChuVM { TinMoi = await q.OrderByDescending(x => x.NgayDang).ThenByDescending(x => x.Id).Take(6).ToListAsync(), TinHot = await q.OrderByDescending(x => x.LuotXem).ThenByDescending(x => x.Id).Take(6).ToListAsync(), CacLoai = await db.LoaiBatDongSans.AsNoTracking().ToListAsync() });
    }
    [IgnoreAntiforgeryToken]
    public IActionResult TrangLoi(int ma = 404) { ma = ma is >= 400 and <= 599 ? ma : 404; Response.StatusCode = ma; ViewBag.Ma = ma; return View(); }
    [IgnoreAntiforgeryToken]
    public IActionResult Loi()
    {
        log.LogError(HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Error, "Lỗi request {Trace}", HttpContext.TraceIdentifier);
        ThongBao("Đã xảy ra lỗi, vui lòng thử lại sau.", "danger"); Response.StatusCode = 500; ViewBag.Ma = 500; return View("TrangLoi");
    }
}
