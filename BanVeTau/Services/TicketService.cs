using System.Security.Cryptography;
using BanVeTau.Data;
using BanVeTau.Helpers;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;
using BanVeTau.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BanVeTau.Services
{
    public class TicketService : ITicketService
    {
        /// <summary>Khách hàng chỉ được tự hủy vé trước giờ tàu chạy ít nhất 2 tiếng.</summary>
        public const int CustomerCancelHoursBefore = 2;

        private readonly ApplicationDbContext _db;
        private readonly IStatisticsService _statistics;
        private readonly ILogger<TicketService> _logger;

        public TicketService(ApplicationDbContext db, IStatisticsService statistics, ILogger<TicketService> logger)
        {
            _db = db;
            _statistics = statistics;
            _logger = logger;
        }

        public async Task<ServiceResult<Ticket>> BookAsync(BookingInput input, string? customerId, string? staffId)
        {
            var trip = await _db.Trips.Include(t => t.Train).FirstOrDefaultAsync(t => t.Id == input.TripId);
            if (trip == null)
                return ServiceResult<Ticket>.Fail("Không tìm thấy chuyến tàu.");
            if (trip.Status != TripStatus.Open)
                return ServiceResult<Ticket>.Fail("Chuyến tàu đã bị hủy.");
            if (trip.DepartureTime <= AppClock.Now)
                return ServiceResult<Ticket>.Fail("Chuyến tàu đã khởi hành, không thể đặt vé.");
            if (input.SeatNumber < 1 || input.SeatNumber > trip.Train!.TotalSeats)
                return ServiceResult<Ticket>.Fail($"Số ghế phải từ 1 đến {trip.Train!.TotalSeats}.");

            bool taken = await _db.Tickets.AnyAsync(t =>
                t.TripId == trip.Id && t.SeatNumber == input.SeatNumber && t.Status == TicketStatus.Paid);
            if (taken)
                return ServiceResult<Ticket>.Fail($"Ghế số {input.SeatNumber} đã có người đặt, vui lòng chọn ghế khác.");

            var ticket = new Ticket
            {
                TicketCode = await GenerateCodeAsync(),
                TripId = trip.Id,
                SeatNumber = input.SeatNumber,
                PassengerName = input.PassengerName.Trim(),
                PassengerIdCard = input.PassengerIdCard.Trim().ToUpper(),
                PassengerPhone = input.PassengerPhone.Trim(),
                Price = trip.TicketPrice,
                PaymentMethod = input.PaymentMethod,
                Status = TicketStatus.Paid,          // thanh toán mô phỏng: coi như thành công
                BookedAt = AppClock.Now,
                CustomerId = customerId,
                SoldById = staffId
            };

            _db.Tickets.Add(ticket);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // 2 người đặt cùng ghế cùng lúc -> chỉ mục duy nhất (TripId, SeatNumber) chặn lại
                _logger.LogWarning(ex, "Đặt trùng ghế {Seat} chuyến {TripId}", input.SeatNumber, trip.Id);
                return ServiceResult<Ticket>.Fail($"Ghế số {input.SeatNumber} vừa được người khác đặt, vui lòng chọn ghế khác.");
            }

            _statistics.ClearCache();
            return ServiceResult<Ticket>.Success(ticket, $"Đặt vé thành công! Mã vé: {ticket.TicketCode}");
        }

        private async Task<string> GenerateCodeAsync()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            string code;
            do
            {
                var random = new char[6];
                for (int i = 0; i < random.Length; i++)
                    random[i] = chars[RandomNumberGenerator.GetInt32(chars.Length)];
                code = "VT" + AppClock.Now.ToString("yyMMdd") + new string(random);
            } while (await _db.Tickets.AnyAsync(t => t.TicketCode == code));
            return code;
        }

        private IQueryable<Ticket> QueryWithDetails() =>
            _db.Tickets
                .Include(t => t.Trip).ThenInclude(tr => tr!.Train)
                .Include(t => t.Trip).ThenInclude(tr => tr!.TrainRoute).ThenInclude(r => r!.DepartureStation)
                .Include(t => t.Trip).ThenInclude(tr => tr!.TrainRoute).ThenInclude(r => r!.ArrivalStation)
                .Include(t => t.SoldBy);

        public Task<Ticket?> GetByCodeAsync(string code) =>
            QueryWithDetails().AsNoTracking().FirstOrDefaultAsync(t => t.TicketCode == code);

        public Task<List<Ticket>> GetByCustomerAsync(string customerId) =>
            QueryWithDetails().AsNoTracking()
                .Where(t => t.CustomerId == customerId)
                .OrderByDescending(t => t.BookedAt)
                .ToListAsync();

        public Task<PaginatedList<Ticket>> GetPagedAsync(TicketFilterViewModel filter, int pageSize)
        {
            var query = QueryWithDetails().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var k = filter.Keyword.Trim();
                query = query.Where(t => t.TicketCode.Contains(k) || t.PassengerName.Contains(k)
                    || t.PassengerPhone.Contains(k) || t.PassengerIdCard.Contains(k));
            }
            if (filter.Status.HasValue)
                query = query.Where(t => t.Status == filter.Status.Value);
            if (filter.DepartureDate.HasValue)
            {
                var from = filter.DepartureDate.Value.Date;
                var to = from.AddDays(1);
                query = query.Where(t => t.Trip!.DepartureTime >= from && t.Trip.DepartureTime < to);
            }

            return PaginatedList<Ticket>.CreateAsync(query.OrderByDescending(t => t.BookedAt), filter.Page, pageSize);
        }

        public async Task<ServiceResult> CancelAsync(int ticketId, string userId, bool isStaff)
        {
            var ticket = await _db.Tickets.Include(t => t.Trip).FirstOrDefaultAsync(t => t.Id == ticketId);
            if (ticket == null) return ServiceResult.Fail("Không tìm thấy vé.");

            // Khách hàng chỉ được hủy vé của chính mình
            if (!isStaff && ticket.CustomerId != userId)
                return ServiceResult.Fail("Bạn không có quyền hủy vé này.");

            if (ticket.Status == TicketStatus.Cancelled)
                return ServiceResult.Fail("Vé đã được hủy trước đó.");

            var departure = ticket.Trip!.DepartureTime;
            if (departure <= AppClock.Now)
                return ServiceResult.Fail("Tàu đã khởi hành, không thể hủy vé.");
            if (!isStaff && departure <= AppClock.Now.AddHours(CustomerCancelHoursBefore))
                return ServiceResult.Fail($"Chỉ được hủy vé trước giờ tàu chạy ít nhất {CustomerCancelHoursBefore} tiếng. Vui lòng liên hệ quầy vé.");

            ticket.Status = TicketStatus.Cancelled;
            ticket.CancelledAt = AppClock.Now;
            await _db.SaveChangesAsync();
            _statistics.ClearCache();

            return ServiceResult.Success($"Đã hủy vé {ticket.TicketCode}. Số tiền {DisplayHelper.Money(ticket.Price)} sẽ được hoàn lại (mô phỏng).");
        }
    }
}
