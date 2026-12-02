using BanVeTau.Constants;
using BanVeTau.Data;
using BanVeTau.Helpers;
using BanVeTau.Models.Entities;
using BanVeTau.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BanVeTau.Services
{
    public class StationService : IStationService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMemoryCache _cache;

        public StationService(ApplicationDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        /// <summary>
        /// Danh sách ga dùng cho dropdown. Dữ liệu ít thay đổi nên lưu vào In-Memory Cache (Bài 9):
        /// cache hit -> trả ngay, cache miss -> truy vấn DB rồi lưu cache.
        /// </summary>
        public async Task<List<Station>> GetAllAsync()
        {
            if (!_cache.TryGetValue(CacheKeys.AllStations, out List<Station>? stations) || stations == null)
            {
                stations = await _db.Stations.AsNoTracking().OrderBy(s => s.Name).ToListAsync();

                var options = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(30))   // tối đa 30 phút
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10));   // 10 phút không dùng thì xóa
                _cache.Set(CacheKeys.AllStations, stations, options);
            }
            return stations;
        }

        public Task<PaginatedList<Station>> GetPagedAsync(string? keyword, int page, int pageSize)
        {
            var query = _db.Stations.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(s => s.Code.Contains(keyword) || s.Name.Contains(keyword) || s.City.Contains(keyword));
            }
            return PaginatedList<Station>.CreateAsync(query.OrderBy(s => s.Code), page, pageSize);
        }

        public Task<Station?> GetByIdAsync(int id) => _db.Stations.FirstOrDefaultAsync(s => s.Id == id);

        public Task<bool> CodeExistsAsync(string code, int excludeId = 0) =>
            _db.Stations.AnyAsync(s => s.Code == code.Trim().ToUpper() && s.Id != excludeId);

        public async Task<ServiceResult> CreateAsync(Station station)
        {
            if (await CodeExistsAsync(station.Code))
                return ServiceResult.Fail($"Mã ga '{station.Code}' đã tồn tại.");

            _db.Stations.Add(station);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllStations);      // dữ liệu đổi -> xóa cache
            return ServiceResult.Success($"Đã thêm ga {station.Name}.");
        }

        public async Task<ServiceResult> UpdateAsync(Station station)
        {
            if (await CodeExistsAsync(station.Code, station.Id))
                return ServiceResult.Fail($"Mã ga '{station.Code}' đã tồn tại.");

            _db.Stations.Update(station);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllStations);
            _cache.Remove(CacheKeys.AllRoutes);        // tên ga hiển thị trong tuyến
            return ServiceResult.Success($"Đã cập nhật ga {station.Name}.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var station = await _db.Stations.FindAsync(id);
            if (station == null) return ServiceResult.Fail("Không tìm thấy ga.");

            bool used = await _db.TrainRoutes.AnyAsync(r => r.DepartureStationId == id || r.ArrivalStationId == id);
            if (used) return ServiceResult.Fail("Không thể xóa: ga đang được sử dụng trong tuyến tàu.");

            _db.Stations.Remove(station);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllStations);
            return ServiceResult.Success($"Đã xóa ga {station.Name}.");
        }
    }
}
