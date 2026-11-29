using BatDongSanWeb.Data;
using BatDongSanWeb.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true).AddEnvironmentVariables();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => {
    o.LoginPath = "/TaiKhoan/DangNhap"; o.AccessDeniedPath = "/TaiKhoan/TuChoiTruyCap";
    o.ExpireTimeSpan = TimeSpan.FromDays(7); o.SlidingExpiration = true; o.Cookie.HttpOnly = true; o.Cookie.SameSite = SameSiteMode.Lax;
    o.Events.OnRedirectToLogin = c => { if (c.Request.Path.StartsWithSegments("/YeuThich/Toggle")) c.Response.StatusCode = 401; else c.Response.Redirect(c.RedirectUri); return Task.CompletedTask; };
});
builder.Services.AddAuthorization(); builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => { o.IdleTimeout = TimeSpan.FromMinutes(10); o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true; });
builder.Services.AddScoped<MatKhauService>(); builder.Services.AddScoped<UploadService>(); builder.Services.AddScoped<TinService>();
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 45 * 1024 * 1024);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 45 * 1024 * 1024);
builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken");
builder.Services.AddControllersWithViews(o => {
    o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()); o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    var m = o.ModelBindingMessageProvider;
    m.SetAttemptedValueIsInvalidAccessor((v,n) => $"Giá trị '{v}' không hợp lệ cho {n}."); m.SetNonPropertyAttemptedValueIsInvalidAccessor(v => $"Giá trị '{v}' không hợp lệ.");
    m.SetValueMustNotBeNullAccessor(n => "Vui lòng nhập giá trị hợp lệ."); m.SetMissingBindRequiredValueAccessor(n => $"Vui lòng nhập {n}."); m.SetValueIsInvalidAccessor(v => $"Giá trị '{v}' không hợp lệ.");
    m.SetValueMustBeANumberAccessor(n => $"{n} phải là một số."); m.SetNonPropertyValueMustBeANumberAccessor(() => "Vui lòng nhập một số hợp lệ.");
    m.SetMissingKeyOrValueAccessor(() => "Thiếu dữ liệu bắt buộc."); m.SetMissingRequestBodyRequiredValueAccessor(() => "Vui lòng gửi dữ liệu hợp lệ.");
    m.SetUnknownValueIsInvalidAccessor(n => $"Giá trị cho {n} không hợp lệ."); m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Giá trị không hợp lệ.");
});
var app = builder.Build();
app.UseExceptionHandler("/Home/Loi"); app.UseStatusCodePagesWithReExecute("/Home/TrangLoi", "?ma={0}");
if (!app.Environment.IsDevelopment()) { app.UseHsts(); app.UseHttpsRedirection(); }
// Ảnh tải lên đi qua controller để áp dụng quyền xem của tin đăng.
app.UseWhen(context => !(context.Request.Path.Value ?? "")
    .Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries)
    .Any(segment => segment.TrimEnd(' ', '.').Equals("uploads", StringComparison.OrdinalIgnoreCase)),
    publicFiles => publicFiles.UseStaticFiles());
app.UseRouting(); app.UseSession(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
if (builder.Configuration.GetValue<bool>("Database:Initialize")) {
    using var scope = app.Services.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    if (builder.Configuration.GetValue<bool>("Database:Seed")) await SeedData.RunAsync(db, scope.ServiceProvider.GetRequiredService<MatKhauService>());
}
app.Run();
public partial class Program { }
