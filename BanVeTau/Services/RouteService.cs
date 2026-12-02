using BanVeTau.Constants;
using BanVeTau.Data;
using BanVeTau.Helpers;
using BanVeTau.Models.Entities;
using BanVeTau.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BanVeTau.Services
{
    public class RouteService : IRouteService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMemoryCache _cache;

        public RouteService(ApplicationDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<List<TrainRoute>> GetAllAsync()
        {
            var routes = await _cache.GetOrCreateAsync(CacheKeys.AllRoutes, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                entry.SlidingExpiration = TimeSpan.FromMinutes(10);
                return _db.TrainRoutes.AsNoTracking()
                    .Include(r => r.DepartureStation)
                    .Include(r => r.ArrivalStation)
                    .OrderBy(r => r.Code)
                    .ToListAsync();
            });
            return routes ?? new List<TrainRoute>();
        }

        public Task<PaginatedList<TrainRoute>> GetPagedAsync(string? keyword, int page, int pageSize)
        {
            var query = _db.TrainRoutes.AsNoTracking()
                .Include(r => r.DepartureStation)
                .Include(r => r.ArrivalStation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(r => r.Code.Contains(keyword) || r.Name.Contains(keyword)
                    || r.DepartureStation!.Name.Contains(keyword) || r.ArrivalStation!.Name.Contains(keyword));
            }
            return PaginatedList<TrainRoute>.CreateAsync(query.OrderBy(r => r.Code), page, pageSize);
        }

        public Task<TrainRoute?> GetByIdAsync(int id) => _db.TrainRoutes.FirstOrDefaultAsync(r => r.Id == id);

        public Task<bool> CodeExistsAsync(string code, int excludeId = 0) =>
            _db.TrainRoutes.AnyAsync(r => r.Code == code.Trim().ToUpper() && r.Id != excludeId);

        public async Task<ServiceResult> CreateAsync(TrainRoute route)
        {
            if (await CodeExistsAsync(route.Code))
                return ServiceResult.Fail($"Mã tuyến '{route.Code}' đã tồn tại.");

            _db.TrainRoutes.Add(route);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllRoutes);
            return ServiceResult.Success($"Đã thêm tuyến {route.Name}.");
        }

        public async Task<ServiceResult> UpdateAsync(TrainRoute route)
        {
            if (await CodeExistsAsync(route.Code, route.Id))
                return ServiceResult.Fail($"Mã tuyến '{route.Code}' đã tồn tại.");

            _db.TrainRoutes.Update(route);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllRoutes);
            return ServiceResult.Success($"Đã cập nhật tuyến {route.Name}.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var route = await _db.TrainRoutes.FindAsync(id);
            if (route == null) return ServiceResult.Fail("Không tìm thấy tuyến.");

            if (await _db.Trips.AnyAsync(t => t.TrainRouteId == id))
                return ServiceResult.Fail("Không thể xóa: tuyến đã có chuyến tàu. Hãy chuyển sang trạng thái ngừng khai thác.");

            _db.TrainRoutes.Remove(route);
            await _db.SaveChangesAsync();
            _cache.Remove(CacheKeys.AllRoutes);
            return ServiceResult.Success($"Đã xóa tuyến {route.Name}.");
        }
    }
}
