using System.ComponentModel.DataAnnotations;

namespace BanVeTau.Models.Entities
{
    /// <summary>Vé tàu (mỗi vé = 1 ghế trên 1 chuyến)</summary>
    public class Ticket
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string TicketCode { get; set; } = string.Empty;  // VD: VT2512011A2B3C

        public int TripId { get; set; }
        public Trip? Trip { get; set; }

        public int SeatNumber { get; set; }

        [Required, StringLength(100)]
        public string PassengerName { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string PassengerIdCard { get; set; } = string.Empty;   // CCCD/Hộ chiếu

        [Required, StringLength(15)]
        public string PassengerPhone { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public TicketStatus Status { get; set; } = TicketStatus.Paid;

        public DateTime BookedAt { get; set; } = AppClock.Now;
        public DateTime? CancelledAt { get; set; }

        /// <summary>Khách hàng đặt vé online (null nếu mua tại quầy không có tài khoản)</summary>
        public string? CustomerId { get; set; }
        public ApplicationUser? Customer { get; set; }

        /// <summary>Nhân viên bán vé tại quầy (null nếu khách tự đặt online)</summary>
        public string? SoldById { get; set; }
        public ApplicationUser? SoldBy { get; set; }
    }
}
