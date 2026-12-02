using BanVeTau.Constants;
using BanVeTau.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BanVeTau.Data
{
    /// <summary>
    /// Khởi tạo CSDL và dữ liệu mẫu (Seed Data) khi chạy ứng dụng lần đầu.
    /// </summary>
    public static class DbSeeder
    {
        public const string DemoPassword = "123456Aa";

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // 1. Tạo/cập nhật CSDL.
            //    - Nếu đã chạy Add-Migration: áp dụng migration (đúng quy trình Code-First).
            //    - Nếu chưa có migration nào: tạo CSDL trực tiếp từ Model để chạy được ngay.
            if (context.Database.GetMigrations().Any())
                await context.Database.MigrateAsync();
            else
                await context.Database.EnsureCreatedAsync();

            // 2. Vai trò
            foreach (var role in AppRoles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 3. Tài khoản mẫu
            var admin = await EnsureUserAsync(userManager, "admin@banvetau.vn", "Quản trị hệ thống", "0901000001", AppRoles.Admin);
            var staff = await EnsureUserAsync(userManager, "nhanvien@banvetau.vn", "Nguyễn Thị Bán Vé", "0901000002", AppRoles.Staff);
            var customer = await EnsureUserAsync(userManager, "khachhang@banvetau.vn", "Trần Văn Khách", "0901000003", AppRoles.Customer);

            // 4. Dữ liệu nghiệp vụ (chỉ seed khi CSDL còn trống)
            if (await context.Stations.AnyAsync()) return;

            var stations = new List<Station>
            {
                new() { Code = "HNO", Name = "Ga Hà Nội", City = "Hà Nội", Address = "120 Lê Duẩn, Hoàn Kiếm" },
                new() { Code = "NDI", Name = "Ga Nam Định", City = "Nam Định", Address = "Trần Đăng Ninh, TP Nam Định" },
                new() { Code = "THO", Name = "Ga Thanh Hóa", City = "Thanh Hóa", Address = "Dương Đình Nghệ, TP Thanh Hóa" },
                new() { Code = "VIN", Name = "Ga Vinh", City = "Nghệ An", Address = "Lệ Ninh, TP Vinh" },
                new() { Code = "HUE", Name = "Ga Huế", City = "Huế", Address = "2 Bùi Thị Xuân, TP Huế" },
                new() { Code = "DNA", Name = "Ga Đà Nẵng", City = "Đà Nẵng", Address = "791 Hải Phòng, Thanh Khê" },
                new() { Code = "NTR", Name = "Ga Nha Trang", City = "Khánh Hòa", Address = "17 Thái Nguyên, TP Nha Trang" },
                new() { Code = "SGO", Name = "Ga Sài Gòn", City = "TP Hồ Chí Minh", Address = "1 Nguyễn Thông, Quận 3" }
            };
            context.Stations.AddRange(stations);

            var trains = new List<Train>
            {
                new() { Code = "SE1", Name = "Tàu Thống Nhất SE1", TotalSeats = 48, Description = "Hà Nội → Sài Gòn, ngày chẵn" },
                new() { Code = "SE3", Name = "Tàu Thống Nhất SE3", TotalSeats = 48, Description = "Hà Nội → Sài Gòn, ngày lẻ" },
                new() { Code = "SE2", Name = "Tàu Thống Nhất SE2", TotalSeats = 48, Description = "Sài Gòn → Hà Nội, ngày chẵn" },
                new() { Code = "SE4", Name = "Tàu Thống Nhất SE4", TotalSeats = 48, Description = "Sài Gòn → Hà Nội, ngày lẻ" },
                new() { Code = "SE19", Name = "Tàu SE19", TotalSeats = 40, Description = "Hà Nội → Đà Nẵng" },
                new() { Code = "SE20", Name = "Tàu SE20", TotalSeats = 40, Description = "Đà Nẵng → Hà Nội" },
                new() { Code = "NA1", Name = "Tàu NA1", TotalSeats = 40, Description = "Hà Nội → Vinh" },
                new() { Code = "SNT2", Name = "Tàu SNT2", TotalSeats = 40, Description = "Sài Gòn → Nha Trang" }
            };
            context.Trains.AddRange(trains);

            Station St(string code) => stations.First(s => s.Code == code);
            Train Tr(string code) => trains.First(t => t.Code == code);

            var routes = new List<TrainRoute>
            {
                new() { Code = "HN-SG", Name = "Hà Nội - Sài Gòn", DepartureStation = St("HNO"), ArrivalStation = St("SGO"), DistanceKm = 1726 },
                new() { Code = "SG-HN", Name = "Sài Gòn - Hà Nội", DepartureStation = St("SGO"), ArrivalStation = St("HNO"), DistanceKm = 1726 },
                new() { Code = "HN-DN", Name = "Hà Nội - Đà Nẵng", DepartureStation = St("HNO"), ArrivalStation = St("DNA"), DistanceKm = 791 },
                new() { Code = "DN-HN", Name = "Đà Nẵng - Hà Nội", DepartureStation = St("DNA"), ArrivalStation = St("HNO"), DistanceKm = 791 },
                new() { Code = "HN-VI", Name = "Hà Nội - Vinh", DepartureStation = St("HNO"), ArrivalStation = St("VIN"), DistanceKm = 319 },
                new() { Code = "SG-NT", Name = "Sài Gòn - Nha Trang", DepartureStation = St("SGO"), ArrivalStation = St("NTR"), DistanceKm = 411 }
            };
            context.TrainRoutes.AddRange(routes);

            TrainRoute Rt(string code) => routes.First(r => r.Code == code);

            // Lịch chạy mẫu: (tuyến, tàu, giờ khởi hành, thời gian chạy (giờ), giá, chạy ngày chẵn/lẻ/hằng ngày)
            var schedules = new[]
            {
                new { Route = Rt("HN-SG"), Train = Tr("SE1"),  Hour = 19, Duration = 32, Price = 1250000m, Parity = 0 },
                new { Route = Rt("HN-SG"), Train = Tr("SE3"),  Hour = 22, Duration = 33, Price = 1150000m, Parity = 1 },
                new { Route = Rt("SG-HN"), Train = Tr("SE2"),  Hour = 19, Duration = 32, Price = 1250000m, Parity = 0 },
                new { Route = Rt("SG-HN"), Train = Tr("SE4"),  Hour = 22, Duration = 33, Price = 1150000m, Parity = 1 },
                new { Route = Rt("HN-DN"), Train = Tr("SE19"), Hour = 20, Duration = 16, Price = 750000m,  Parity = -1 },
                new { Route = Rt("DN-HN"), Train = Tr("SE20"), Hour = 20, Duration = 16, Price = 750000m,  Parity = -1 },
                new { Route = Rt("HN-VI"), Train = Tr("NA1"),  Hour = 21, Duration = 6,  Price = 280000m,  Parity = -1 },
                new { Route = Rt("SG-NT"), Train = Tr("SNT2"), Hour = 20, Duration = 8,  Price = 350000m,  Parity = -1 }
            };

            var random = new Random(2026); // seed cố định để dữ liệu mẫu ổn định
            var today = AppClock.Today;
            var trips = new List<Trip>();

            for (int day = -35; day <= 14; day++)
            {
                var date = today.AddDays(day);
                foreach (var s in schedules)
                {
                    // Parity: 0 = ngày chẵn, 1 = ngày lẻ, -1 = hằng ngày (tính theo DayOfYear)
                    if (s.Parity >= 0 && date.DayOfYear % 2 != s.Parity) continue;

                    var departure = date.AddHours(s.Hour);
                    trips.Add(new Trip
                    {
                        TripCode = $"{s.Train.Code}-{departure:yyMMdd}",
                        TrainRoute = s.Route,
                        Train = s.Train,
                        DepartureTime = departure,
                        ArrivalTime = departure.AddHours(s.Duration),
                        TicketPrice = s.Price,
                        Status = TripStatus.Open
                    });
                }
            }
            context.Trips.AddRange(trips);

            // Vé mẫu để có dữ liệu thống kê
            string[] lastNames = { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Vũ", "Đặng", "Bùi", "Đỗ", "Ngô" };
            string[] middleNames = { "Văn", "Thị", "Minh", "Thu", "Đức", "Ngọc", "Quang", "Thanh" };
            string[] firstNames = { "An", "Bình", "Châu", "Dũng", "Giang", "Hải", "Hương", "Khánh", "Lan", "Long", "Mai", "Nam", "Phương", "Quân", "Sơn", "Tâm", "Trang", "Tuấn", "Vy", "Yến" };
            var usedCodes = new HashSet<string>();
            var tickets = new List<Ticket>();

            foreach (var trip in trips)
            {
                int seats = trip.Train!.TotalSeats;
                bool isPast = trip.DepartureTime < AppClock.Now;
                int count = isPast ? random.Next(8, seats * 2 / 3) : random.Next(0, 12);
                var seatNumbers = Enumerable.Range(1, seats).OrderBy(_ => random.Next()).Take(count);

                foreach (var seat in seatNumbers)
                {
                    var bookedAt = trip.DepartureTime.AddDays(-random.Next(1, 10)).AddHours(-random.Next(0, 12));
                    if (bookedAt > AppClock.Now) bookedAt = AppClock.Now.AddHours(-random.Next(1, 48));

                    bool online = random.Next(100) < 60;
                    bool cancelled = random.Next(100) < 7;
                    var name = $"{lastNames[random.Next(lastNames.Length)]} {middleNames[random.Next(middleNames.Length)]} {firstNames[random.Next(firstNames.Length)]}";

                    tickets.Add(new Ticket
                    {
                        TicketCode = NewTicketCode(bookedAt, random, usedCodes),
                        Trip = trip,
                        SeatNumber = seat,
                        PassengerName = name,
                        PassengerIdCard = "0" + random.NextInt64(10000000000, 99999999999).ToString(),
                        PassengerPhone = "09" + random.Next(10000000, 99999999).ToString(),
                        Price = trip.TicketPrice,
                        PaymentMethod = online ? (random.Next(2) == 0 ? PaymentMethod.BankTransfer : PaymentMethod.EWallet) : PaymentMethod.Cash,
                        Status = cancelled ? TicketStatus.Cancelled : TicketStatus.Paid,
                        BookedAt = bookedAt,
                        CancelledAt = cancelled ? bookedAt.AddHours(5) : null,
                        CustomerId = online && random.Next(100) < 15 ? customer.Id : null,
                        SoldById = online ? null : staff.Id
                    });
                }
            }
            context.Tickets.AddRange(tickets);

            await context.SaveChangesAsync();
        }

        private static async Task<ApplicationUser> EnsureUserAsync(UserManager<ApplicationUser> userManager,
            string email, string fullName, string phone, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName,
                    PhoneNumber = phone
                };
                var result = await userManager.CreateAsync(user, DemoPassword);
                if (!result.Succeeded)
                    throw new InvalidOperationException("Không tạo được tài khoản mẫu: " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(user, role))
                await userManager.AddToRoleAsync(user, role);

            return user;
        }

        private static string NewTicketCode(DateTime date, Random random, HashSet<string> used)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            string code;
            do
            {
                code = "VT" + date.ToString("yyMMdd") +
                       new string(Enumerable.Range(0, 6).Select(_ => chars[random.Next(chars.Length)]).ToArray());
            } while (!used.Add(code));
            return code;
        }
    }
}
