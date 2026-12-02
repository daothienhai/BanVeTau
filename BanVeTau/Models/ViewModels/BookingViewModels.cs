using System.ComponentModel.DataAnnotations;
using BanVeTau.Models.Entities;

namespace BanVeTau.Models.ViewModels
{
    /// <summary>Điều kiện tìm chuyến tàu (trang chủ)</summary>
    public class TripSearchViewModel
    {
        [Display(Name = "Ga đi")]
        public int? FromStationId { get; set; }

        [Display(Name = "Ga đến")]
        public int? ToStationId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày đi")]
        public DateTime? TravelDate { get; set; }
    }

    /// <summary>Một dòng kết quả chuyến tàu hiển thị cho khách (ViewModel chỉ để hiển thị)</summary>
    public class TripItemViewModel
    {
        public int TripId { get; set; }
        public string TripCode { get; set; } = string.Empty;
        public string TrainCode { get; set; } = string.Empty;
        public string TrainName { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
        public string FromStation { get; set; } = string.Empty;
        public string ToStation { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal TicketPrice { get; set; }
        public int TotalSeats { get; set; }
        public int SoldSeats { get; set; }
        public TripStatus Status { get; set; }

        public int AvailableSeats => TotalSeats - SoldSeats;
        public bool CanBook => Status == TripStatus.Open && DepartureTime > AppClock.Now && AvailableSeats > 0;
    }

    /// <summary>Dữ liệu nhập khi đặt vé (InputModel)</summary>
    public class BookingInput
    {
        public int TripId { get; set; }

        [Range(1, 500, ErrorMessage = "Vui lòng chọn ghế trên sơ đồ")]
        [Display(Name = "Số ghế")]
        public int SeatNumber { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên hành khách")]
        [StringLength(100)]
        [Display(Name = "Họ tên hành khách")]
        public string PassengerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số CCCD/Hộ chiếu")]
        [RegularExpression(@"^[A-Za-z0-9]{8,12}$", ErrorMessage = "CCCD/Hộ chiếu gồm 8-12 ký tự chữ hoặc số")]
        [Display(Name = "Số CCCD/Hộ chiếu")]
        public string PassengerIdCard { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại gồm 10 chữ số, bắt đầu bằng 0")]
        [Display(Name = "Số điện thoại")]
        public string PassengerPhone { get; set; } = string.Empty;

        [Display(Name = "Hình thức thanh toán")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.BankTransfer;
    }

    /// <summary>ViewModel trang đặt vé = thông tin chuyến + form nhập</summary>
    public class BookingViewModel
    {
        public TripItemViewModel Trip { get; set; } = new();
        public BookingInput Input { get; set; } = new();
        public bool IsCounterSale { get; set; }   // Nhân viên bán tại quầy
    }

    /// <summary>Sơ đồ ghế trả về cho Ajax (JSON)</summary>
    public class SeatMapViewModel
    {
        public int TripId { get; set; }
        public int TotalSeats { get; set; }
        public List<int> BookedSeats { get; set; } = new();
    }

    /// <summary>Bộ lọc danh sách vé cho nhân viên</summary>
    public class TicketFilterViewModel
    {
        [Display(Name = "Từ khóa")]
        public string? Keyword { get; set; }      // mã vé, tên, SĐT, CCCD

        [Display(Name = "Trạng thái")]
        public TicketStatus? Status { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày khởi hành")]
        public DateTime? DepartureDate { get; set; }

        public int Page { get; set; } = 1;
    }
}
