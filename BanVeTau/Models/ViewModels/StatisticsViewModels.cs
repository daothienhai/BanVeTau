namespace BanVeTau.Models.ViewModels
{
    /// <summary>Báo cáo thống kê theo tuần/tháng</summary>
    public class StatisticsReport
    {
        public string Period { get; set; } = "week";      // week | month
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }              // không bao gồm (exclusive)
        public string Title { get; set; } = string.Empty;

        public int TicketsSold { get; set; }
        public int TicketsCancelled { get; set; }
        public decimal Revenue { get; set; }
        public int TripsCount { get; set; }

        public List<DailyStat> Daily { get; set; } = new();
        public List<RouteStat> ByRoute { get; set; } = new();
        public List<PaymentStat> ByPayment { get; set; } = new();

        public DateTime GeneratedAt { get; set; } = AppClock.Now;
    }

    public class DailyStat
    {
        public string Label { get; set; } = string.Empty;   // dd/MM
        public int Tickets { get; set; }
        public decimal Revenue { get; set; }
    }

    public class RouteStat
    {
        public string RouteName { get; set; } = string.Empty;
        public int Tickets { get; set; }
        public decimal Revenue { get; set; }
    }

    public class PaymentStat
    {
        public string Method { get; set; } = string.Empty;
        public int Tickets { get; set; }
    }
}
