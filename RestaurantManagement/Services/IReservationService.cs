using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public interface IReservationService
    {
        // Reservation CRUD Operations
        Task<IEnumerable<DatBan>> GetAllReservationsAsync();
        Task<DatBan?> GetReservationByIdAsync(int id);
        Task<bool> CreateReservationAsync(CreateReservationViewModel model);
        Task<bool> UpdateReservationAsync(int id, UpdateReservationViewModel model);
        Task<bool> DeleteReservationAsync(int id);

        // Reservation Status Management
        Task<bool> UpdateReservationStatusAsync(int id, string status);
        Task<bool> ConfirmReservationAsync(int id);
        Task<bool> CancelReservationAsync(int id);
        Task<bool> CompleteReservationAsync(int id);

        // Reservation Search and Filtering
        Task<IEnumerable<DatBan>> GetReservationsByStatusAsync(string status);
        Task<IEnumerable<DatBan>> GetReservationsByDateAsync(DateTime date);
        Task<IEnumerable<DatBan>> GetReservationsByCustomerAsync(int customerId);
        Task<IEnumerable<DatBan>> GetReservationsByTableAsync(int tableId);

        // Table Availability
        Task<IEnumerable<Ban>> GetAvailableTablesAsync(DateTime date, TimeSpan time);
        Task<bool> IsTableAvailableAsync(int tableId, DateTime date, TimeSpan time);
        Task<bool> CheckTableConflictAsync(int tableId, DateTime date, TimeSpan time, int? excludeReservationId = null);

        // Reservation Management Views
        Task<IEnumerable<ReservationListViewModel>> GetReservationsForListAsync();
        Task<ReservationDetailsViewModel?> GetReservationDetailsAsync(int id);
        Task<ReservationStatsViewModel> GetReservationStatsAsync();
        Task<IEnumerable<ReservationCalendarViewModel>> GetReservationsForCalendarAsync(DateTime date);

        // Customer Integration
        Task<KhachHang?> FindOrCreateCustomerAsync(string phone, string name);
        Task<IEnumerable<DatBan>> GetUpcomingReservationsAsync();
        Task<IEnumerable<DatBan>> GetTodayReservationsAsync();
    }
}