using BanVeTau.Helpers;
using BanVeTau.Models.Entities;
using BanVeTau.Models.ViewModels;

namespace BanVeTau.Services.Interfaces
{
    // Các interface của tầng Service (nghiệp vụ). Controller chỉ phụ thuộc vào interface
    // (nguyên tắc Dependency Inversion - SOLID), lớp cài đặt được đăng ký trong Program.cs.

    public interface IStationService
    {
        Task<List<Station>> GetAllAsync();                       // có cache
        Task<PaginatedList<Station>> GetPagedAsync(string? keyword, int page, int pageSize);
        Task<Station?> GetByIdAsync(int id);
        Task<bool> CodeExistsAsync(string code, int excludeId = 0);
        Task<ServiceResult> CreateAsync(Station station);
        Task<ServiceResult> UpdateAsync(Station station);
        Task<ServiceResult> DeleteAsync(int id);
    }

    public interface ITrainService
    {
        Task<List<Train>> GetAllAsync();                         // có cache
        Task<PaginatedList<Train>> GetPagedAsync(string? keyword, int page, int pageSize);
        Task<Train?> GetByIdAsync(int id);
        Task<bool> CodeExistsAsync(string code, int excludeId = 0);
        Task<ServiceResult> CreateAsync(Train train);
        Task<ServiceResult> UpdateAsync(Train train);
        Task<ServiceResult> DeleteAsync(int id);
    }

    public interface IRouteService
    {
        Task<List<TrainRoute>> GetAllAsync();                    // có cache
        Task<PaginatedList<TrainRoute>> GetPagedAsync(string? keyword, int page, int pageSize);
        Task<TrainRoute?> GetByIdAsync(int id);
        Task<bool> CodeExistsAsync(string code, int excludeId = 0);
        Task<ServiceResult> CreateAsync(TrainRoute route);
        Task<ServiceResult> UpdateAsync(TrainRoute route);
        Task<ServiceResult> DeleteAsync(int id);
    }

    public interface ITripService
    {
        Task<List<TripItemViewModel>> SearchAsync(int? fromStationId, int? toStationId, DateTime? date);
        Task<List<TripItemViewModel>> GetScheduleAsync(DateTime date, int? routeId);
        Task<PaginatedList<TripItemViewModel>> GetPagedAsync(string? keyword, int? routeId, DateTime? date, int page, int pageSize);
        Task<TripItemViewModel?> GetItemAsync(int id);
        Task<Trip?> GetByIdAsync(int id);
        Task<SeatMapViewModel?> GetSeatMapAsync(int tripId);
        Task<ServiceResult> CreateAsync(Trip trip);
        Task<ServiceResult> UpdateAsync(Trip trip);
        Task<ServiceResult> DeleteAsync(int id);
        Task<ServiceResult> CancelTripAsync(int id);
    }

    public interface ITicketService
    {
        Task<ServiceResult<Ticket>> BookAsync(BookingInput input, string? customerId, string? staffId);
        Task<Ticket?> GetByCodeAsync(string code);
        Task<List<Ticket>> GetByCustomerAsync(string customerId);
        Task<PaginatedList<Ticket>> GetPagedAsync(TicketFilterViewModel filter, int pageSize);
        Task<ServiceResult> CancelAsync(int ticketId, string userId, bool isStaff);
    }

    public interface IStatisticsService
    {
        Task<StatisticsReport> GetReportAsync(string period, DateTime date);  // có cache
        void ClearCache();
    }
}
