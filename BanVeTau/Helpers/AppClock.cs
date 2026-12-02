namespace BanVeTau
{
    /// <summary>
    /// Đồng hồ của ứng dụng theo giờ Việt Nam (UTC+7).
    /// Máy chủ hosting có thể đặt ở nước khác (VD: Mỹ), nên không dùng trực tiếp AppClock.Now
    /// mà quy đổi từ giờ UTC sang giờ Việt Nam.
    /// </summary>
    public static class AppClock
    {
        private static readonly TimeZoneInfo VietnamZone = FindVietnamZone();

        private static TimeZoneInfo FindVietnamZone()
        {
            // Windows dùng "SE Asia Standard Time", Linux/macOS dùng "Asia/Ho_Chi_Minh"
            foreach (var id in new[] { "SE Asia Standard Time", "Asia/Ho_Chi_Minh", "Asia/Bangkok" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }
            return TimeZoneInfo.CreateCustomTimeZone("VN", TimeSpan.FromHours(7), "Vietnam", "Vietnam");
        }

        /// <summary>Thời điểm hiện tại theo giờ Việt Nam.</summary>
        public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, VietnamZone);

        /// <summary>Ngày hôm nay theo giờ Việt Nam.</summary>
        public static DateTime Today => Now.Date;
    }
}