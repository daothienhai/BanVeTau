using BanVeTau.Constants;
using BanVeTau.Data;
using BanVeTau.Helpers;
using BanVeTau.Models.Entities;
using BanVeTau.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BanVeTau.Services
{
    public class TrainService : ITrainService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMemoryCache _cache;

        public TrainService(ApplicationDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<List<Train>> GetAllAsync()
        {
            // GetOrCreateAsync: cách viết gọn của TryGetValue + Set
            var trains = await _cache.GetOrCreateAsync(CacheKeys.AllTrains, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                entry.SlidingExpiration = TimeSpan.FromMinutes(10);
                return _db.Trains.AsNoTracking().OrderBy(t => t.Code).ToListAsync();
            });
            return trains ?? new List<Train>();
        }

        public Task<PaginatedList<Train>> GetPagedAsync(string? keyword, int page, int pageSize)
        {
            var query = _db.Trains.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(t => t.Code.Contains(keyword) || t.Name.Contains(keyword));
            }
            return PaginatedList<Train>.CreateAsync(query.OrderBy(t => t.Code), page, pageSize);
        }

        public Task<Train?> GetByIdAsync(int id) => _db.Trains.FirstOrDefaultAsync(t => t.Id == id);

        public Task<bool> CodeExistsAsync(string code, int excludeId = 0) =>
            _db.Trains.AnyAsync(t => t.Code == code.Trim().ToUpper() && t.Id != excludeId);

        public async Task<ServiceResult> CreateAsync(Train train)
        {
            if (await CodeExistsAsync(train.Code))
                return ServiceResult.Fail($"Mã tàu '{train.Code}' đã tồn tại.");

            _db.Trains.Add(train);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllTrains);
            return ServiceResult.Success($"Đã thêm tàu {train.Code}.");
        }

        public async Task<ServiceResult> UpdateAsync(Train train)
        {
            if (await CodeExistsAsync(train.Code, train.Id))
                return ServiceResult.Fail($"Mã tàu '{train.Code}' đã tồn tại.");

            // Không cho giảm số ghế thấp hơn số ghế lớn nhất đã bán ở các chuyến chưa chạy
            int maxSoldSeat = await _db.Tickets
                .Where(t => t.Trip!.TrainId == train.Id && t.Status == TicketStatus.Paid && t.Trip.DepartureTime > AppClock.Now)
                .Select(t => (int?)t.SeatNumber).MaxAsync() ?? 0;
            if (train.TotalSeats < maxSoldSeat)
                return ServiceResult.Fail($"Không thể giảm số ghế xuống {train.TotalSeats}: đã có vé bán ghế số {maxSoldSeat}.");

            _db.Trains.Update(train);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllTrains);
            return ServiceResult.Success($"Đã cập nhật tàu {train.Code}.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var train = await _db.Trains.FindAsync(id);
            if (train == null) return ServiceResult.Fail("Không tìm thấy tàu.");

            if (await _db.Trips.AnyAsync(t => t.TrainId == id))
                return ServiceResult.Fail("Không thể xóa: tàu đã được xếp lịch chạy. Hãy chuyển sang trạng thái ngừng hoạt động.");

            _db.Trains.Remove(train);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllTrains);
            return ServiceResult.Success($"Đã xóa tàu {train.Code}.");
        }
    }
}
