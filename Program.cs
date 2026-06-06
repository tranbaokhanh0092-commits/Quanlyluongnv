using Microsoft.EntityFrameworkCore;
using SalaryManagement.Data;
using SalaryManagement.Models; // Tên namespace chứa file AppDbContext của bạn

var builder = WebApplication.CreateBuilder(args);

// 🛠️ Tự động tạo thư mục App_Data trong project để chứa file database khi mang sang máy khác
string path = Path.Combine(Directory.GetCurrentDirectory(), "App_Data");
if (!Directory.Exists(path))
{
    Directory.CreateDirectory(path);
}
AppDomain.CurrentDomain.SetData("DataDirectory", path);

// =========================================================================
// ĐĂNG KÝ CÁC DỊCH VỤ (SERVICES) VÀO HỆ THỐNG
// =========================================================================

builder.Services.AddControllersWithViews();

// Cấu hình DbContext kết nối SQL Server lấy chuỗi kết nối từ appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✨ Đăng ký dịch vụ Session để lưu trạng thái đăng nhập của Trần Bảo Khánh và nhóm
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session tự hủy sau 30 phút nếu không thao tác
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ✨ Đăng ký HttpContextAccessor để file giao diện Layout đọc được tên người dùng đăng nhập
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// =========================================================================
// CẤU HÌNH ĐƯỜNG ỐNG XỬ LÝ HTTP (MIDDLEWARE PIPELINE)
// =========================================================================

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 🔒 KÍCH HOẠT SESSION: Phải đặt ngay dưới UseAuthorization và ngay trên MapControllerRoute
app.UseSession();

// 🔄 ĐIỀU HƯỚNG MẶC ĐỊNH: Vừa mở web lên là bắt buộc nhảy vào trang Đăng nhập trước!
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");

app.Run();