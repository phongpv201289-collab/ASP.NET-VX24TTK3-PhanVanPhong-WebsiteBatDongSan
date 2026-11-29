using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BatDongSanWeb.Controllers;
public class BaseController : Controller
{
    protected int UserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    protected void ThongBao(string noiDung, string loai = "success") { TempData["TB_NoiDung"] = noiDung; TempData["TB_Loai"] = loai; }
}
[Authorize(Roles = "Admin")]
public abstract class AdminBaseController : BaseController;
