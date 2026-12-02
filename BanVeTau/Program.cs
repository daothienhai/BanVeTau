using BanVeTau.Data;
using BanVeTau.Middleware;
using BanVeTau.Models.Entities;
using BanVeTau.Services;
using BanVeTau.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using System.Text.Encodings.Web;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

// ============ 1. ĐĂNG KÝ DỊCH VỤ (Dependency Injection) ============

// EF Core + SQL Server (chuỗi kết nối trong appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// ASP.NET Core Identity: quản lý người dùng + vai trò (Role)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.Lockout.MaxFailedAccessAttempts = 5;                       // sai 5 lần -> khóa
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);  // khóa 5 phút

        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<VietnameseIdentityErrorDescriber>();

// Kiểm tra lại SecurityStamp mỗi 1 phút: khi Admin khóa tài khoản / đổi vai trò,
// cookie cũ của người dùng sẽ sớm hết hiệu lực
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(1));

// Cookie xác thực của Identity
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "BanVeTau.Auth";
    options.Cookie.HttpOnly = true;                              // JavaScript không đọc được (chống XSS lấy cookie)
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;                  // hạn chế gửi cookie từ site khác (CSRF)
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
});

// Chống CSRF: token gửi kèm header khi gọi Ajax POST
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
    options.Cookie.Name = "BanVeTau.Antiforgery";
    options.Cookie.HttpOnly = true;
});

// Session (lưu tạm điều kiện tìm kiếm gần nhất của người dùng trên server)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "BanVeTau.Session";
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

// Caching: In-Memory Cache (dữ liệu) + Response Cache (HTTP)
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();

// MVC + bộ lọc toàn cục tự kiểm tra AntiForgery cho mọi request POST/PUT/DELETE
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.CacheProfiles.Add("Public60", new CacheProfile
    {
        Duration = 60,
        Location = ResponseCacheLocation.Any
    });
});

// Razor mặc định mã hóa ký tự tiếng Việt thành &#x...; -> cho phép toàn bộ Unicode để HTML dễ đọc.
// (Vẫn mã hóa các ký tự nguy hiểm như < > " ' & nên vẫn chống được XSS)
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// Tầng Service (Scoped: mỗi request một đối tượng, dùng chung DbContext của request đó)
builder.Services.AddScoped<IStationService, StationService>();
builder.Services.AddScoped<ITrainService, TrainService>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<ITripService, TripService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();

var app = builder.Build();

// ============ 2. KHỞI TẠO CSDL + DỮ LIỆU MẪU ============
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.InitializeAsync(scope.ServiceProvider);
}

// ============ 3. MIDDLEWARE PIPELINE ============
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");   // trang lỗi tập trung, không lộ chi tiết lỗi
    app.UseHsts();                            // bắt buộc HTTPS ở các lần truy cập sau
}
app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");  // 404, 403... -> trang thông báo

app.UseHttpsRedirection();
app.UseSecurityHeaders();
app.UseStaticFiles();

app.UseRouting();

app.UseResponseCaching();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
