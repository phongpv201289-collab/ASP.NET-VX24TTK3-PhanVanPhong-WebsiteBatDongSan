using BatDongSanWeb.Data;
using BatDongSanWeb.Models;
using BatDongSanWeb.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace BatDongSanWeb.Services;
public class TinService(AppDbContext db, UploadService upload)
{
    public async Task LuuAsync(BatDongSanFormVM vm, BatDongSan tin)
    {
        var xoa = tin.Anhs.Where(x => vm.XoaAnhIds.Contains(x.Id)).ToList();
        var con = tin.Anhs.Except(xoa).ToList();
        await upload.KiemTraAsync(vm.AnhMoi, con.Count);
        var moi = await upload.LuuAsync(vm.AnhMoi);
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            tin.TieuDe = vm.TieuDe.Trim(); tin.MoTa = vm.MoTa.Trim(); tin.LoaiGiaoDich = vm.LoaiGiaoDich;
            tin.Gia = vm.Gia; tin.DienTich = vm.DienTich; tin.TinhThanh = vm.TinhThanh.Trim(); tin.QuanHuyen = vm.QuanHuyen.Trim(); tin.DiaChi = vm.DiaChi.Trim();
            tin.SoPhongNgu = vm.SoPhongNgu; tin.SoPhongTam = vm.SoPhongTam; tin.HuongNha = vm.HuongNha; tin.PhapLy = vm.PhapLy; tin.LoaiId = vm.LoaiId;
            tin.TrangThai = NghiepVu.ChoDuyet; tin.LyDoTuChoi = null;
            foreach (var a in xoa) { tin.Anhs.Remove(a); db.AnhBatDongSans.Remove(a); }
            foreach (var path in moi) tin.Anhs.Add(new AnhBatDongSan { DuongDan = path });
            var chinh = tin.Anhs.FirstOrDefault(x => x.Id != 0 && x.Id == vm.AnhChinhId) ?? tin.Anhs.FirstOrDefault(x => x.LaAnhChinh) ?? tin.Anhs.First();
            foreach (var a in tin.Anhs) a.LaAnhChinh = a == chinh;
            tin.AnhDaiDien = chinh.DuongDan;
            if (tin.Id == 0) db.BatDongSans.Add(tin);
            await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        catch { upload.Xoa(moi); throw; }
        upload.Xoa(xoa.Select(x => x.DuongDan));
    }
    public async Task XoaAsync(BatDongSan tin)
    {
        var paths = await db.AnhBatDongSans.Where(x => x.BatDongSanId == tin.Id).Select(x => x.DuongDan).ToListAsync();
        db.BatDongSans.Remove(tin); await db.SaveChangesAsync(); upload.Xoa(paths);
    }
}
