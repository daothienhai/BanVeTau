# ĐỀ TÀI 23 – ỨNG DỤNG BÁN VÉ TÀU TRỰC TUYẾN

**Học phần:** Lập trình Web nâng cao (ASP.NET Core MVC) – GV: TS. Thái Thanh Tùng  
**Công nghệ:** ASP.NET Core MVC (.NET 8) · Entity Framework Core 8 (Code-First) · SQL Server · ASP.NET Core Identity · jQuery Ajax / Fetch API · In-Memory Cache / Response Cache · Bootstrap 5 · Chart.js

---

## 1. Yêu cầu cài đặt

| Phần mềm | Ghi chú |
|---|---|
| Visual Studio 2022 (17.8 trở lên) | Khi cài chọn workload **ASP.NET and web development** |
| .NET 8 SDK | Đi kèm VS 2022 bản mới. Kiểm tra bằng lệnh `dotnet --list-sdks` |
| SQL Server LocalDB | Đi kèm workload trên. Có thể dùng SQL Server Express thay thế (xem mục 6) |
| Internet (lần chạy đầu) | Để Visual Studio tải các gói NuGet (EF Core, Identity) |

## 2. Chạy chương trình (cách nhanh – 3 bước)

1. Giải nén file zip, mở **`BanVeTau.sln`** bằng Visual Studio 2022.
2. Đợi Visual Studio tự **Restore NuGet packages** (xem thanh trạng thái ở góc dưới). Nếu không tự restore: chuột phải Solution → **Restore NuGet Packages**.
3. Nhấn **F5** (hoặc Ctrl + F5).

Ở lần chạy đầu, ứng dụng **tự tạo CSDL `BanVeTauDB`** và **nạp dữ liệu mẫu**: 8 ga, 8 đoàn tàu, 6 tuyến, khoảng 300 chuyến tàu (35 ngày trước và 14 ngày sau ngày hiện tại) và khoảng 4.000 vé để có số liệu thống kê.  
Nếu Visual Studio hỏi *Trust ASP.NET Core SSL certificate* → chọn **Yes**.

## 3. Chạy đúng quy trình Code-First Migration (theo Bài 5, 6 – nên làm khi demo)

Thực hiện **trước** lần chạy đầu tiên (hoặc sau khi đã xóa CSDL cũ):

1. Menu **Tools → NuGet Package Manager → Package Manager Console**
2. Gõ lần lượt:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
3. Nhấn **F5**. Ứng dụng phát hiện có migration nên dùng `Database.Migrate()` và nạp dữ liệu mẫu.

> Nếu đã chạy F5 trước (CSDL được tạo bằng `EnsureCreated`) rồi mới Add-Migration thì `Update-Database` sẽ báo lỗi *"There is already an object named ..."*.
> Khi đó gõ `Drop-Database` (xác nhận `Y`) rồi `Update-Database` lại.

Xem CSDL: **View → SQL Server Object Explorer → (localdb)\MSSQLLocalDB → Databases → BanVeTauDB**.

## 4. Tài khoản dùng thử (mật khẩu chung: `123456Aa`)

| Vai trò | Email | Chức năng chính |
|---|---|---|
| Quản trị viên (Admin) | `admin@banvetau.vn` | Toàn quyền: quản lý ga, tàu, tuyến, chuyến; quản lý người dùng & phân quyền; bán vé; quản lý vé; thống kê |
| Nhân viên bán vé (Staff) | `nhanvien@banvetau.vn` | Bán vé tại quầy, tra cứu/hủy vé, xem thống kê |
| Khách hàng (Customer) | `khachhang@banvetau.vn` | Tìm chuyến, chọn ghế, đặt vé, xem/in/hủy vé của mình |

Khách vãng lai (chưa đăng nhập) được tìm chuyến, xem lịch trình và tự đăng ký tài khoản Khách hàng.

## 5. Đối chiếu yêu cầu đề bài & tiêu chí chấm

| Yêu cầu | Vị trí trong mã nguồn |
|---|---|
| **MVC rõ ràng** | `Models/Entities` (Domain Model), `Models/ViewModels` (ViewModel/InputModel), `Controllers`, `Views`; tầng nghiệp vụ `Services` (Interface + lớp cài đặt, đăng ký DI trong `Program.cs`) |
| **EF Core + SQL Server** | `Data/ApplicationDbContext.cs` (Fluent API, quan hệ, chỉ mục), `Data/DbSeeder.cs` (Seed Data) |
| **CRUD + tìm kiếm + phân trang** | Ga (`StationsController`), Tàu (`TrainsController`), Tuyến (`TrainRoutesController`), Chuyến (`TripsController`), Vé (`TicketsController`), Người dùng (`UsersController`); `Helpers/PaginatedList.cs` |
| **Quản lý, phân quyền người dùng** | ASP.NET Core Identity, 3 vai trò `Constants/AppRoles.cs`, `[Authorize(Roles = ...)]`; Admin đổi vai trò, khóa/mở khóa, tạo tài khoản |
| **Đăng nhập / đăng xuất / đăng ký** | `AccountController` (SignInManager, UserManager, khóa tài khoản khi sai mật khẩu 5 lần) |
| **Quản lý tuyến, lịch trình** | Tuyến + chuyến tàu (kiểm tra trùng lịch của cùng một tàu, hủy chuyến kèm hủy vé) |
| **Quản lý bán vé** | Đặt vé online / bán tại quầy với sơ đồ ghế, chống bán trùng ghế (kiểm tra nghiệp vụ + chỉ mục UNIQUE có điều kiện), hủy vé, in vé |
| **Thống kê, lọc theo tuần/tháng** | `StatisticsController` + `StatisticsService`: số vé, doanh thu, vé hủy, doanh thu theo ngày / tuyến / hình thức thanh toán, biểu đồ Chart.js |
| **AJAX / Fetch API** | jQuery Ajax trả Partial View (tìm chuyến, danh sách quản trị có tìm kiếm + phân trang); Fetch API trả JSON (sơ đồ ghế, lịch trình, thống kê, hủy vé, xóa, đổi vai trò); Remote Validation (kiểm tra trùng mã) |
| **Bảo mật** | AntiForgery cho mọi POST (`AutoValidateAntiforgeryToken` + header cho Ajax), Razor tự mã hóa HTML và JS dùng `textContent` (chống XSS), EF Core truy vấn tham số (chống SQL Injection), cookie HttpOnly/SameSite, chống Open Redirect, HTTPS/HSTS, trang lỗi tập trung, middleware thêm header bảo mật |
| **Cookie / Session** | Session lưu điều kiện tìm kiếm gần nhất; Cookie `RecentRoute` nhớ ga đi–ga đến 7 ngày; cookie xác thực của Identity |
| **Caching** | `IMemoryCache` cho danh sách ga/tàu/tuyến (Absolute + Sliding Expiration, xóa cache khi dữ liệu thay đổi) và báo cáo thống kê (5 phút, tự làm mới khi có vé mới hoặc vé bị hủy); `[ResponseCache]` + middleware `UseResponseCaching` cho trang và API lịch trình |
| **Giao diện** | Razor View + Layout + Partial View + Tag Helper + Bootstrap 5, responsive trên điện thoại |

## 6. Sửa lỗi thường gặp

| Lỗi | Cách xử lý |
|---|---|
| `A network-related or instance-specific error ... SQL Server` | Máy chưa có LocalDB. Cài **SQL Server Express** rồi sửa `appsettings.json`: `"DefaultConnection": "Server=.\\SQLEXPRESS;Database=BanVeTauDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"` |
| Dùng tài khoản `sa` | `"Server=.;Database=BanVeTauDB;User Id=sa;Password=matkhau;TrustServerCertificate=True"` |
| `NU1101 / NU1301 Unable to find package` | Kiểm tra Internet. Vào **Tools → Options → NuGet Package Manager → Package Sources**, bật nguồn `nuget.org` (https://api.nuget.org/v3/index.json) |
| `The current .NET SDK does not support targeting .NET 8.0` | Cập nhật Visual Studio 2022 (Help → Check for Updates) hoặc cài .NET 8 SDK |
| `There is already an object named ... in the database` | Package Manager Console: `Drop-Database` rồi `Update-Database` (hoặc xóa CSDL trong SQL Server Object Explorer rồi chạy lại F5) |
| `Add-Migration` báo *not recognized* | Kiểm tra đã restore gói `Microsoft.EntityFrameworkCore.Tools`; chọn đúng **Default project = BanVeTau** trong Package Manager Console |
| Trình duyệt cảnh báo chứng chỉ HTTPS | Chạy lệnh `dotnet dev-certs https --trust` hoặc chọn profile **http** trên thanh công cụ |
| Muốn tạo lại dữ liệu mẫu | Xóa CSDL `BanVeTauDB` rồi chạy lại (dữ liệu được sinh theo ngày hiện tại) |

## 7. Cấu trúc thư mục

```
BanVeTau/
├── BanVeTau.sln
└── BanVeTau/
    ├── Program.cs                  Cấu hình DI, Identity, Cookie, Session, Cache, Middleware, Routing
    ├── appsettings.json            Chuỗi kết nối SQL Server
    ├── Constants/                  AppRoles (vai trò), CacheKeys (khóa cache)
    ├── Data/                       ApplicationDbContext (EF Core), DbSeeder (dữ liệu mẫu)
    ├── Models/Entities/            Station, Train, TrainRoute, Trip, Ticket, ApplicationUser, Enums
    ├── Models/ViewModels/          ViewModel / InputModel cho View và form
    ├── Services/                   Tầng nghiệp vụ: Interfaces + StationService, TrainService, RouteService,
    │                               TripService, TicketService, StatisticsService
    ├── Controllers/                Home, Account, Schedule, Booking, MyTickets, Tickets, Stations,
    │                               Trains, TrainRoutes, Trips, Users, Statistics
    ├── Helpers/                    PaginatedList (phân trang), DisplayHelper (định dạng)
    ├── Middleware/                 SecurityHeadersMiddleware
    ├── Views/                      Razor Views + Partial Views (_List, _Pager, _TripResults, ...)
    └── wwwroot/                    css, js (site.js, seatmap.js), lib (Bootstrap, jQuery, Chart.js)
```
