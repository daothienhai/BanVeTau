using BanVeTau.Constants;
using BanVeTau.Data;
using BanVeTau.Helpers;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace BanVeTau.Services
{
    public class StatisticsService : IStatisticsService
    {
        // Token dùng chung để xóa toàn bộ cache thống kê khi có vé mới / vé bị hủy
        private static CancellationTokenSource _resetToken = new();

        private readonly ApplicationDbContext _db;
        private readonly IMemoryCache _cache;

        public StatisticsService(ApplicationDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public void ClearCache()
        {
            var old = Interlocked.Exchange(ref _resetToken, new CancellationTokenSource());
            old.Cancel();     // mọi cache entry gắn với token cũ bị xóa
            old.Dispose();
        }

        public static (DateTime From, DateTime To, string Title) GetRange(string period, DateTime date)
        {
            date = date.Date;
            if (period == "month")
            {
                var from = new DateTime(date.Year, date.Month, 1);
                return (from, from.AddMonths(1), $"Tháng {date:MM/yyyy}");
            }

            // Tuần bắt đầu từ thứ Hai
            int diff = ((int)date.DayOfWeek + 6) % 7;
            var monday = date.AddDays(-diff);
            return (monday, monday.AddDays(7), $"Tuần {DisplayHelper.DateText(monday)} - {DisplayHelper.DateText(monday.AddDays(6))}");
        }

        public async Task<StatisticsReport> GetReportAsync(string period, DateTime date)
        {
            period = period == "month" ? "month" : "week";
            var (from, to, title) = GetRange(period, date);
            string key = $"{CacheKeys.StatisticsPrefix}{period}_{from:yyyyMMdd}";

            if (_cache.TryGetValue(key, out StatisticsReport? cached) && cached != null)
                return cached;

            var report = await BuildReportAsync(period, from, to, title);

            var options = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                .AddExpirationToken(new CancellationChangeToken(_resetToken.Token));
            _cache.Set(key, report, options);
            return report;
        }

        private async Task<StatisticsReport> BuildReportAsync(string period, DateTime from, DateTime to, string title)
        {
            // Lấy dữ liệu gọn (chỉ các cột cần) rồi nhóm trong bộ nhớ -> câu SQL đơn giản, dễ hiểu
            var sold = await _db.Tickets.AsNoTracking()
                .Where(t => t.Status == TicketStatus.Paid && t.BookedAt >= from && t.BookedAt < to)
                .Select(t => new
                {
                    t.BookedAt,
                    t.Price,
                    t.PaymentMethod,
                    RouteName = t.Trip!.TrainRoute!.Name
                })
                .ToListAsync();

            int cancelled = await _db.Tickets.CountAsync(t =>
                t.Status == TicketStatus.Cancelled && t.CancelledAt >= from && t.CancelledAt < to);

            int trips = await _db.Trips.CountAsync(t =>
                t.Status == TripStatus.Open && t.DepartureTime >= from && t.DepartureTime < to);

            var report = new StatisticsReport
            {
                Period = period,
                FromDate = from,
                ToDate = to,
                Title = title,
                TicketsSold = sold.Count,
                TicketsCancelled = cancelled,
                Revenue = sold.Sum(t => t.Price),
                TripsCount = trips
            };

            for (var day = from; day < to; day = day.AddDays(1))
            {
                var items = sold.Where(t => t.BookedAt.Date == day).ToList();
                report.Daily.Add(new DailyStat
                {
                    Label = day.ToString("dd/MM"),
                    Tickets = items.Count,
                    Revenue = items.Sum(t => t.Price)
                });
            }

            report.ByRoute = sold
                .GroupBy(t => t.RouteName)
                .Select(g => new RouteStat { RouteName = g.Key, Tickets = g.Count(), Revenue = g.Sum(x => x.Price) })
                .OrderByDescending(r => r.Revenue)
                .ToList();

            report.ByPayment = sold
                .GroupBy(t => t.PaymentMethod)
                .Select(g => new PaymentStat { Method = g.Key.EnumName(), Tickets = g.Count() })
                .OrderByDescending(p => p.Tickets)
                .ToList();

            return report;
        }
    }
}
