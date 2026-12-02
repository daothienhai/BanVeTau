using BanVeTau.Data;
using BanVeTau.Helpers;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BanVeTau.Services
{
    public class TripService : ITripService
    {
        private readonly ApplicationDbContext _db;
        private readonly IStatisticsService _statistics;

        public TripService(ApplicationDbContext db, IStatisticsService statistics)
        {
            _db = db;
            _statistics = statistics;
        }

        /// <summary>
        /// Chuyển truy vấn Trip sang ViewModel hiển thị. EF Core dịch toàn bộ thành 1 câu SQL
        /// (số ghế đã bán được đếm bằng sub-query, không tải danh sách vé về bộ nhớ).
        /// </summary>
        private static IQueryable<TripItemViewModel> Project(IQueryable<Trip> query) =>
            query.Select(t => new TripItemViewModel
            {
                TripId = t.Id,
                TripCode = t.TripCode,
                TrainCode = t.Train!.Code,
                TrainName = t.Train.Name,
                RouteName = t.TrainRoute!.Name,
                FromStation = t.TrainRoute.DepartureStation!.Name,
                ToStation = t.TrainRoute.ArrivalStation!.Name,
                DepartureTime = t.DepartureTime,
                ArrivalTime = t.ArrivalTime,
                TicketPrice = t.TicketPrice,
                TotalSeats = t.Train.TotalSeats,
                SoldSeats = t.Tickets.Count(x => x.Status == TicketStatus.Paid),
                Status = t.Status
            });

        public async Task<List<TripItemViewModel>> SearchAsync(int? fromStationId, int? toStationId, DateTime? date)
        {
            var now = AppClock.Now;
            var query = _db.Trips.AsNoTracking()
                .Where(t => t.Status == TripStatus.Open && t.DepartureTime > now);

            if (fromStationId.HasValue)
                query = query.Where(t => t.TrainRoute!.DepartureStationId == fromStationId.Value);
            if (toStationId.HasValue)
                query = query.Where(t => t.TrainRoute!.ArrivalStationId == toStationId.Value);

            if (date.HasValue)
            {
                var from = date.Value.Date;
                var to = from.AddDays(1);
                query = query.Where(t => t.DepartureTime >= from && t.DepartureTime < to);
            }
            else
            {
                // Không chọn ngày: hiển thị các chuyến trong 7 ngày tới
                var to = AppClock.Today.AddDays(8);
                query = query.Where(t => t.DepartureTime < to);
            }

            return await Project(query.OrderBy(t => t.DepartureTime)).Take(50).ToListAsync();
        }

        public async Task<List<TripItemViewModel>> GetScheduleAsync(DateTime date, int? routeId)
        {
            var from = date.Date;
            var to = from.AddDays(1);
            var query = _db.Trips.AsNoTracking().Where(t => t.DepartureTime >= from && t.DepartureTime < to);
            if (routeId.HasValue)
                query = query.Where(t => t.TrainRouteId == routeId.Value);

            return await Project(query.OrderBy(t => t.DepartureTime)).ToListAsync();
        }

        public Task<PaginatedList<TripItemViewModel>> GetPagedAsync(string? keyword, int? routeId, DateTime? date, int page, int pageSize)
        {
            var query = _db.Trips.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(t => t.TripCode.Contains(keyword) || t.Train!.Code.Contains(keyword));
            }
            if (routeId.HasValue)
                query = query.Where(t => t.TrainRouteId == routeId.Value);
            if (date.HasValue)
            {
                var from = date.Value.Date;
                var to = from.AddDays(1);
                query = query.Where(t => t.DepartureTime >= from && t.DepartureTime < to);
            }

            return PaginatedList<TripItemViewModel>.CreateAsync(
                Project(query.OrderByDescending(t => t.DepartureTime)), page, pageSize);
        }

        public Task<TripItemViewModel?> GetItemAsync(int id) =>
            Project(_db.Trips.AsNoTracking().Where(t => t.Id == id)).FirstOrDefaultAsync();

        public Task<Trip?> GetByIdAsync(int id) => _db.Trips.FirstOrDefaultAsync(t => t.Id == id);

        public async Task<SeatMapViewModel?> GetSeatMapAsync(int tripId)
        {
            var trip = await _db.Trips.AsNoTracking()
                .Where(t => t.Id == tripId)
                .Select(t => new { t.Id, t.Train!.TotalSeats })
                .FirstOrDefaultAsync();
            if (trip == null) return null;

            var booked = await _db.Tickets.AsNoTracking()
                .Where(t => t.TripId == tripId && t.Status == TicketStatus.Paid)
                .Select(t => t.SeatNumber)
                .OrderBy(s => s)
                .ToListAsync();

            return new SeatMapViewModel { TripId = trip.Id, TotalSeats = trip.TotalSeats, BookedSeats = booked };
        }

        /// <summary>Kiểm tra các ràng buộc nghiệp vụ chung cho thêm/sửa chuyến.</summary>
        private async Task<string?> ValidateAsync(Trip trip)
        {
            if (await _db.Trips.AnyAsync(t => t.TripCode == trip.TripCode && t.Id != trip.Id))
                return $"Mã chuyến '{trip.TripCode}' đã tồn tại.";

            var route = await _db.TrainRoutes.FindAsync(trip.TrainRouteId);
            if (route == null || !route.IsActive) return "Tuyến không tồn tại hoặc đã ngừng khai thác.";

            var train = await _db.Trains.FindAsync(trip.TrainId);
            if (train == null || !train.IsActive) return "Tàu không tồn tại hoặc đã ngừng hoạt động.";

            // Một tàu không thể chạy 2 chuyến trùng thời gian
            bool overlap = await _db.Trips.AnyAsync(t =>
                t.Id != trip.Id && t.TrainId == trip.TrainId && t.Status == TripStatus.Open &&
                t.DepartureTime < trip.ArrivalTime && trip.DepartureTime < t.ArrivalTime);
            if (overlap) return $"Tàu {train.Code} đã có chuyến khác trong khoảng thời gian này.";

            return null;
        }

        public async Task<ServiceResult> CreateAsync(Trip trip)
        {
            if (trip.DepartureTime <= AppClock.Now)
                return ServiceResult.Fail("Giờ khởi hành phải ở tương lai.");

            var error = await ValidateAsync(trip);
            if (error != null) return ServiceResult.Fail(error);

            _db.Trips.Add(trip);
            await _db.SaveChangesAsync();
            _statistics.ClearCache();
            return ServiceResult.Success($"Đã thêm chuyến {trip.TripCode}.");
        }

        public async Task<ServiceResult> UpdateAsync(Trip trip)
        {
            var error = await ValidateAsync(trip);
            if (error != null) return ServiceResult.Fail(error);

            // Đã bán vé thì không được đổi sang tàu khác (sơ đồ ghế sẽ sai)
            var originalTrainId = _db.Entry(trip).Property(t => t.TrainId).OriginalValue;
            if (originalTrainId != trip.TrainId &&
                await _db.Tickets.AnyAsync(t => t.TripId == trip.Id && t.Status == TicketStatus.Paid))
                return ServiceResult.Fail("Chuyến đã có vé bán, không thể đổi tàu.");

            _db.Trips.Update(trip);
            await _db.SaveChangesAsync();
            _statistics.ClearCache();
            return ServiceResult.Success($"Đã cập nhật chuyến {trip.TripCode}.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var trip = await _db.Trips.FindAsync(id);
            if (trip == null) return ServiceResult.Fail("Không tìm thấy chuyến tàu.");

            if (await _db.Tickets.AnyAsync(t => t.TripId == id))
                return ServiceResult.Fail("Không thể xóa: chuyến đã có vé. Hãy dùng chức năng Hủy chuyến.");

            _db.Trips.Remove(trip);
            await _db.SaveChangesAsync();
            _statistics.ClearCache();
            return ServiceResult.Success($"Đã xóa chuyến {trip.TripCode}.");
        }

        public async Task<ServiceResult> CancelTripAsync(int id)
        {
            var trip = await _db.Trips.Include(t => t.Tickets).FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null) return ServiceResult.Fail("Không tìm thấy chuyến tàu.");
            if (trip.Status == TripStatus.Cancelled) return ServiceResult.Fail("Chuyến đã bị hủy trước đó.");
            if (trip.DepartureTime <= AppClock.Now) return ServiceResult.Fail("Chuyến đã khởi hành, không thể hủy.");

            trip.Status = TripStatus.Cancelled;
            int count = 0;
            foreach (var ticket in trip.Tickets.Where(t => t.Status == TicketStatus.Paid))
            {
                ticket.Status = TicketStatus.Cancelled;
                ticket.CancelledAt = AppClock.Now;
                count++;
            }
            await _db.SaveChangesAsync();   // 1 lần SaveChanges = 1 transaction
            _statistics.ClearCache();
            return ServiceResult.Success($"Đã hủy chuyến {trip.TripCode} và hoàn tiền {count} vé (mô phỏng).");
        }
    }
}
