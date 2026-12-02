using System.ComponentModel.DataAnnotations;
using BanVeTau.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BanVeTau.Models.ViewModels
{
    // Các InputModel dùng cho form Thêm/Sửa (tách khỏi Entity theo nguyên tắc SRP - Bài 5).

    public class StationInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã ga")]
        [StringLength(10, ErrorMessage = "Mã ga tối đa 10 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Mã ga chỉ gồm chữ và số, không dấu")]
        [Remote(action: "CheckCode", controller: "Stations", AdditionalFields = nameof(Id), ErrorMessage = "Mã ga đã tồn tại")]
        [Display(Name = "Mã ga")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên ga")]
        [StringLength(100)]
        [Display(Name = "Tên ga")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành phố")]
        [StringLength(100)]
        [Display(Name = "Tỉnh/Thành phố")]
        public string City { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        public static StationInput FromEntity(Station s) => new()
        {
            Id = s.Id, Code = s.Code, Name = s.Name, City = s.City, Address = s.Address
        };

        public void ApplyTo(Station s)
        {
            s.Code = Code.Trim().ToUpper();
            s.Name = Name.Trim();
            s.City = City.Trim();
            s.Address = Address?.Trim();
        }
    }

    public class TrainInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã tàu")]
        [StringLength(20)]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Mã tàu chỉ gồm chữ và số, không dấu")]
        [Remote(action: "CheckCode", controller: "Trains", AdditionalFields = nameof(Id), ErrorMessage = "Mã tàu đã tồn tại")]
        [Display(Name = "Mã tàu")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên tàu")]
        [StringLength(100)]
        [Display(Name = "Tên tàu")]
        public string Name { get; set; } = string.Empty;

        [Range(10, 500, ErrorMessage = "Số ghế từ 10 đến 500")]
        [Display(Name = "Tổng số ghế")]
        public int TotalSeats { get; set; } = 40;

        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool IsActive { get; set; } = true;

        public static TrainInput FromEntity(Train t) => new()
        {
            Id = t.Id, Code = t.Code, Name = t.Name, TotalSeats = t.TotalSeats,
            Description = t.Description, IsActive = t.IsActive
        };

        public void ApplyTo(Train t)
        {
            t.Code = Code.Trim().ToUpper();
            t.Name = Name.Trim();
            t.TotalSeats = TotalSeats;
            t.Description = Description?.Trim();
            t.IsActive = IsActive;
        }
    }

    public class RouteInput : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã tuyến")]
        [StringLength(20)]
        [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Mã tuyến chỉ gồm chữ, số và dấu -")]
        [Remote(action: "CheckCode", controller: "TrainRoutes", AdditionalFields = nameof(Id), ErrorMessage = "Mã tuyến đã tồn tại")]
        [Display(Name = "Mã tuyến")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên tuyến")]
        [StringLength(150)]
        [Display(Name = "Tên tuyến")]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn ga đi")]
        [Display(Name = "Ga đi")]
        public int DepartureStationId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn ga đến")]
        [Display(Name = "Ga đến")]
        public int ArrivalStationId { get; set; }

        [Range(1, 5000, ErrorMessage = "Khoảng cách từ 1 đến 5000 km")]
        [Display(Name = "Khoảng cách (km)")]
        public int DistanceKm { get; set; }

        [Display(Name = "Đang khai thác")]
        public bool IsActive { get; set; } = true;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DepartureStationId == ArrivalStationId && DepartureStationId > 0)
                yield return new ValidationResult("Ga đến phải khác ga đi", new[] { nameof(ArrivalStationId) });
        }

        public static RouteInput FromEntity(TrainRoute r) => new()
        {
            Id = r.Id, Code = r.Code, Name = r.Name, DepartureStationId = r.DepartureStationId,
            ArrivalStationId = r.ArrivalStationId, DistanceKm = r.DistanceKm, IsActive = r.IsActive
        };

        public void ApplyTo(TrainRoute r)
        {
            r.Code = Code.Trim().ToUpper();
            r.Name = Name.Trim();
            r.DepartureStationId = DepartureStationId;
            r.ArrivalStationId = ArrivalStationId;
            r.DistanceKm = DistanceKm;
            r.IsActive = IsActive;
        }
    }

    public class TripInput : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã chuyến")]
        [StringLength(30)]
        [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Mã chuyến chỉ gồm chữ, số và dấu -")]
        [Display(Name = "Mã chuyến")]
        public string TripCode { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn tuyến")]
        [Display(Name = "Tuyến")]
        public int TrainRouteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn tàu")]
        [Display(Name = "Tàu")]
        public int TrainId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giờ khởi hành")]
        [Display(Name = "Giờ khởi hành")]
        public DateTime DepartureTime { get; set; } = AppClock.Today.AddDays(1).AddHours(19);

        [Required(ErrorMessage = "Vui lòng nhập giờ đến")]
        [Display(Name = "Giờ đến")]
        public DateTime ArrivalTime { get; set; } = AppClock.Today.AddDays(2).AddHours(7);

        [Range(10000, 50000000, ErrorMessage = "Giá vé từ 10.000 đến 50.000.000 đ")]
        [Display(Name = "Giá vé (đ)")]
        public decimal TicketPrice { get; set; } = 500000;

        [Display(Name = "Trạng thái")]
        public TripStatus Status { get; set; } = TripStatus.Open;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ArrivalTime <= DepartureTime)
                yield return new ValidationResult("Giờ đến phải sau giờ khởi hành", new[] { nameof(ArrivalTime) });
        }

        public static TripInput FromEntity(Trip t) => new()
        {
            Id = t.Id, TripCode = t.TripCode, TrainRouteId = t.TrainRouteId, TrainId = t.TrainId,
            DepartureTime = t.DepartureTime, ArrivalTime = t.ArrivalTime, TicketPrice = t.TicketPrice, Status = t.Status
        };

        public void ApplyTo(Trip t)
        {
            t.TripCode = TripCode.Trim().ToUpper();
            t.TrainRouteId = TrainRouteId;
            t.TrainId = TrainId;
            t.DepartureTime = DepartureTime;
            t.ArrivalTime = ArrivalTime;
            t.TicketPrice = TicketPrice;
            t.Status = Status;
        }
    }
}
