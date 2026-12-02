namespace BanVeTau.Constants
{
    /// <summary>
    /// Khóa (key) dùng cho IMemoryCache. Tập trung một chỗ để dễ xóa cache khi dữ liệu thay đổi.
    /// </summary>
    public static class CacheKeys
    {
        public const string AllStations = "cache_all_stations";
        public const string AllTrains = "cache_all_trains";
        public const string AllRoutes = "cache_all_routes";
        public const string StatisticsPrefix = "cache_statistics_";
    }
}
