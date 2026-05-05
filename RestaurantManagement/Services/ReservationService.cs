using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public class ReservationService : IReservationService
    {
        private readonly RestaurantDbContext _context;

        public ReservationService(RestaurantDbContext context)
        {
            _context = context;
        }

        #region Reservation CRUD Operations

        public async Task<IEnumerable<DatBan>> GetAllReservationsAsync()
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .OrderByDescending(d => d.NgayDat)
                .ThenByDescending(d => d.ThoiGianDat)
                .ToListAsync();
        }

        public async Task<DatBan?> GetReservationByIdAsync(int id)
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .FirstOrDefaultAsync(d => d.MaDatBan == id);
        }

        public async Task<bool> CreateReservationAsync(CreateReservationViewModel model)
        {
            try
            {
                // Check table availability
                if (!await IsTableAvailableAsync(model.MaBan, model.NgayDat, model.ThoiGianDat))
                {
                    return false;
                }

                // Find or create customer
                var customer = await FindOrCreateCustomerAsync(model.SoDienThoai, model.TenKhachHang);
                if (customer == null)
                {
                    return false;
                }

                // Update customer info if provided
                if (!string.IsNullOrWhiteSpace(model.DiaChi))
                {
                    customer.DiaChi = model.DiaChi.Trim();
                }
                if (!string.IsNullOrWhiteSpace(model.Email))
                {
                    customer.Email = model.Email.Trim();
                }

                var reservation = new DatBan
                {
                    MaKhachHang = customer.MaKhachHang,
                    MaBan = model.MaBan,
                    NgayDat = model.NgayDat,
                    ThoiGianDat = model.NgayDat.Date.Add(model.ThoiGianDat),
                    SoNguoi = model.SoNguoi,
                    TrangThai = "Chờ",
                    GhiChu = model.GhiChu?.Trim(),
                    NgayTao = DateTime.Now
                };

                _context.DatBans.Add(reservation);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateReservationAsync(int id, UpdateReservationViewModel model)
        {
            try
            {
                var reservation = await _context.DatBans.FindAsync(id);
                if (reservation == null)
                {
                    return false;
                }

                // Check table availability (excluding current reservation)
                if (!await CheckTableConflictAsync(model.MaBan, model.NgayDat, model.ThoiGianDat, id))
                {
                    return false;
                }

                reservation.MaBan = model.MaBan;
                reservation.NgayDat = model.NgayDat;
                reservation.ThoiGianDat = model.NgayDat.Date.Add(model.ThoiGianDat);
                reservation.SoNguoi = model.SoNguoi;
                reservation.GhiChu = model.GhiChu?.Trim();

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteReservationAsync(int id)
        {
            try
            {
                var reservation = await _context.DatBans.FindAsync(id);
                if (reservation == null)
                {
                    return false;
                }

                _context.DatBans.Remove(reservation);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Reservation Status Management

        public async Task<bool> UpdateReservationStatusAsync(int id, string status)
        {
            try
            {
                var reservation = await _context.DatBans.FindAsync(id);
                if (reservation == null)
                {
                    return false;
                }

                // Validate status
                var validStatuses = new[] { "Chờ", "Đã đặt", "Hoàn thành", "Đã hủy" };
                if (!validStatuses.Contains(status))
                {
                    return false;
                }

                reservation.TrangThai = status;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ConfirmReservationAsync(int id)
        {
            return await UpdateReservationStatusAsync(id, "Đã đặt");
        }

        public async Task<bool> CancelReservationAsync(int id)
        {
            return await UpdateReservationStatusAsync(id, "Đã hủy");
        }

        public async Task<bool> CompleteReservationAsync(int id)
        {
            return await UpdateReservationStatusAsync(id, "Hoàn thành");
        }

        #endregion

        #region Reservation Search and Filtering

        public async Task<IEnumerable<DatBan>> GetReservationsByStatusAsync(string status)
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .Where(d => d.TrangThai == status)
                .OrderByDescending(d => d.NgayDat)
                .ThenByDescending(d => d.ThoiGianDat)
                .ToListAsync();
        }

        public async Task<IEnumerable<DatBan>> GetReservationsByDateAsync(DateTime date)
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .Where(d => d.NgayDat.Date == date.Date)
                .OrderBy(d => d.ThoiGianDat)
                .ToListAsync();
        }

        public async Task<IEnumerable<DatBan>> GetReservationsByCustomerAsync(int customerId)
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .Where(d => d.MaKhachHang == customerId)
                .OrderByDescending(d => d.NgayDat)
                .ThenByDescending(d => d.ThoiGianDat)
                .ToListAsync();
        }

        public async Task<IEnumerable<DatBan>> GetReservationsByTableAsync(int tableId)
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .Where(d => d.MaBan == tableId)
                .OrderByDescending(d => d.NgayDat)
                .ThenByDescending(d => d.ThoiGianDat)
                .ToListAsync();
        }

        #endregion

        #region Table Availability

        public async Task<IEnumerable<Ban>> GetAvailableTablesAsync(DateTime date, TimeSpan time)
        {
            // Get tables that already have reservations at this date/time
            var reservedTableIds = await _context.DatBans
                .Where(d => d.NgayDat.Date == date.Date &&
                           d.ThoiGianDat.TimeOfDay == time &&
                           (d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"))
                .Select(d => d.MaBan)
                .ToListAsync();

            // Get tables that have active orders (currently being used)
            var occupiedTableIds = await _context.HoaDons
                .Where(h => h.TrangThai == "Đang phục vụ" || h.TrangThai == "Chưa thanh toán")
                .Select(h => h.MaBan)
                .Where(maBan => maBan.HasValue)
                .Select(maBan => maBan!.Value)
                .Distinct()
                .ToListAsync();

            // Combine both lists
            var unavailableTableIds = reservedTableIds.Concat(occupiedTableIds).Distinct().ToList();

            return await _context.Bans
                .Where(b => !unavailableTableIds.Contains(b.MaBan))
                .OrderBy(b => b.TenBan)
                .ToListAsync();
        }

        public async Task<bool> IsTableAvailableAsync(int tableId, DateTime date, TimeSpan time)
        {
            var conflict = await _context.DatBans
                .AnyAsync(d => d.MaBan == tableId &&
                              d.NgayDat.Date == date.Date &&
                              d.ThoiGianDat.TimeOfDay == time &&
                              (d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"));

            return !conflict;
        }

        public async Task<bool> CheckTableConflictAsync(int tableId, DateTime date, TimeSpan time, int? excludeReservationId = null)
        {
            var query = _context.DatBans
                .Where(d => d.MaBan == tableId &&
                           d.NgayDat.Date == date.Date &&
                           d.ThoiGianDat.TimeOfDay == time &&
                           (d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"));

            if (excludeReservationId.HasValue)
            {
                query = query.Where(d => d.MaDatBan != excludeReservationId.Value);
            }

            var hasConflict = await query.AnyAsync();
            return !hasConflict;
        }

        #endregion

        #region Reservation Management Views

        public async Task<IEnumerable<ReservationListViewModel>> GetReservationsForListAsync()
        {
            var reservations = await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .OrderByDescending(d => d.NgayDat)
                .ThenByDescending(d => d.ThoiGianDat)
                .ToListAsync();

            return reservations.Select(d => new ReservationListViewModel
            {
                MaDatBan = d.MaDatBan,
                TenKhachHang = d.KhachHang?.TenKhachHang ?? "N/A",
                SoDienThoai = d.KhachHang?.SoDienThoai ?? "N/A",
                TenBan = d.Ban?.TenBan ?? "N/A",
                NgayDat = d.NgayDat,
                ThoiGianDat = d.ThoiGianDat,
                SoNguoi = d.SoNguoi,
                TrangThai = d.TrangThai,
                StatusColor = GetReservationStatusColor(d.TrangThai),
                StatusIcon = GetReservationStatusIcon(d.TrangThai),
                GhiChu = d.GhiChu,
                CanEdit = CanEditReservation(d.TrangThai, d.ThoiGianDat),
                CanCancel = CanCancelReservation(d.TrangThai, d.ThoiGianDat),
                IsUpcoming = d.ThoiGianDat > DateTime.Now,
                IsToday = d.NgayDat.Date == DateTime.Today
            }).ToList();
        }

        public async Task<ReservationDetailsViewModel?> GetReservationDetailsAsync(int id)
        {
            var reservation = await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .FirstOrDefaultAsync(d => d.MaDatBan == id);

            if (reservation == null)
            {
                return null;
            }

            // Get customer's reservation history
            var customerHistory = await _context.DatBans
                .Include(d => d.Ban)
                .Where(d => d.MaKhachHang == reservation.MaKhachHang && d.MaDatBan != id)
                .OrderByDescending(d => d.NgayDat)
                .Take(5)
                .Select(d => new CustomerReservationHistoryViewModel
                {
                    MaDatBan = d.MaDatBan,
                    TenBan = d.Ban!.TenBan,
                    NgayDat = d.NgayDat,
                    ThoiGianDat = d.ThoiGianDat,
                    SoNguoi = d.SoNguoi,
                    TrangThai = d.TrangThai,
                    StatusColor = GetReservationStatusColor(d.TrangThai)
                }).ToListAsync();

            return new ReservationDetailsViewModel
            {
                MaDatBan = reservation.MaDatBan,
                MaKhachHang = reservation.MaKhachHang,
                TenKhachHang = reservation.KhachHang?.TenKhachHang ?? "N/A",
                SoDienThoai = reservation.KhachHang?.SoDienThoai ?? "N/A",
                DiaChi = reservation.KhachHang?.DiaChi,
                Email = reservation.KhachHang?.Email,
                MaBan = reservation.MaBan,
                TenBan = reservation.Ban?.TenBan ?? "N/A",
                NgayDat = reservation.NgayDat,
                ThoiGianDat = reservation.ThoiGianDat,
                SoNguoi = reservation.SoNguoi,
                TrangThai = reservation.TrangThai,
                StatusColor = GetReservationStatusColor(reservation.TrangThai),
                StatusIcon = GetReservationStatusIcon(reservation.TrangThai),
                GhiChu = reservation.GhiChu,
                NgayTao = reservation.NgayTao,
                CanEdit = CanEditReservation(reservation.TrangThai, reservation.ThoiGianDat),
                CanCancel = CanCancelReservation(reservation.TrangThai, reservation.ThoiGianDat),
                CanConfirm = reservation.TrangThai == "Chờ",
                CanComplete = reservation.TrangThai == "Đã đặt" && reservation.ThoiGianDat <= DateTime.Now,
                AvailableStatuses = GetAvailableStatuses(reservation.TrangThai, reservation.ThoiGianDat),
                CustomerHistory = customerHistory
            };
        }

        public async Task<ReservationStatsViewModel> GetReservationStatsAsync()
        {
            var totalReservations = await _context.DatBans.CountAsync();
            var todayReservations = await _context.DatBans
                .CountAsync(d => d.NgayDat.Date == DateTime.Today);
            var upcomingReservations = await _context.DatBans
                .CountAsync(d => d.ThoiGianDat > DateTime.Now && 
                               (d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"));
            var pendingReservations = await _context.DatBans
                .CountAsync(d => d.TrangThai == "Chờ");
            var confirmedReservations = await _context.DatBans
                .CountAsync(d => d.TrangThai == "Đã đặt");
            var completedReservations = await _context.DatBans
                .CountAsync(d => d.TrangThai == "Hoàn thành");
            var cancelledReservations = await _context.DatBans
                .CountAsync(d => d.TrangThai == "Đã hủy");

            return new ReservationStatsViewModel
            {
                TotalReservations = totalReservations,
                TodayReservations = todayReservations,
                UpcomingReservations = upcomingReservations,
                PendingReservations = pendingReservations,
                ConfirmedReservations = confirmedReservations,
                CompletedReservations = completedReservations,
                CancelledReservations = cancelledReservations
            };
        }

        public async Task<IEnumerable<ReservationCalendarViewModel>> GetReservationsForCalendarAsync(DateTime date)
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .Where(d => d.NgayDat.Date == date.Date)
                .OrderBy(d => d.ThoiGianDat)
                .Select(d => new ReservationCalendarViewModel
                {
                    MaDatBan = d.MaDatBan,
                    TenKhachHang = d.KhachHang!.TenKhachHang,
                    TenBan = d.Ban!.TenBan,
                    ThoiGianDat = d.ThoiGianDat,
                    SoNguoi = d.SoNguoi,
                    TrangThai = d.TrangThai,
                    StatusColor = GetReservationStatusColor(d.TrangThai)
                }).ToListAsync();
        }

        #endregion

        #region Customer Integration

        public async Task<KhachHang?> FindOrCreateCustomerAsync(string phone, string name)
        {
            try
            {
                // Try to find existing customer by phone
                var existingCustomer = await _context.KhachHangs
                    .FirstOrDefaultAsync(k => k.SoDienThoai == phone.Trim());

                if (existingCustomer != null)
                {
                    // Update name if different
                    if (existingCustomer.TenKhachHang != name.Trim())
                    {
                        existingCustomer.TenKhachHang = name.Trim();
                        await _context.SaveChangesAsync();
                    }
                    return existingCustomer;
                }

                // Create new customer
                var newCustomer = new KhachHang
                {
                    TenKhachHang = name.Trim(),
                    SoDienThoai = phone.Trim(),
                    NgayTao = DateTime.Now
                };

                _context.KhachHangs.Add(newCustomer);
                await _context.SaveChangesAsync();
                return newCustomer;
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<DatBan>> GetUpcomingReservationsAsync()
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .Where(d => d.ThoiGianDat > DateTime.Now && 
                           (d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"))
                .OrderBy(d => d.ThoiGianDat)
                .ToListAsync();
        }

        public async Task<IEnumerable<DatBan>> GetTodayReservationsAsync()
        {
            return await _context.DatBans
                .Include(d => d.KhachHang)
                .Include(d => d.Ban)
                .Where(d => d.NgayDat.Date == DateTime.Today)
                .OrderBy(d => d.ThoiGianDat)
                .ToListAsync();
        }

        #endregion

        #region Helper Methods

        private static string GetReservationStatusColor(string status)
        {
            return status switch
            {
                "Chờ" => "warning",
                "Đã đặt" => "success",
                "Hoàn thành" => "info",
                "Đã hủy" => "danger",
                _ => "secondary"
            };
        }

        private static string GetReservationStatusIcon(string status)
        {
            return status switch
            {
                "Chờ" => "fas fa-clock",
                "Đã đặt" => "fas fa-check-circle",
                "Hoàn thành" => "fas fa-flag-checkered",
                "Đã hủy" => "fas fa-times-circle",
                _ => "fas fa-question-circle"
            };
        }

        private static bool CanEditReservation(string status, DateTime reservationTime)
        {
            // Can edit if not cancelled/completed and reservation is in the future
            return (status == "Chờ" || status == "Đã đặt") && reservationTime > DateTime.Now;
        }

        private static bool CanCancelReservation(string status, DateTime reservationTime)
        {
            // Can cancel if not already cancelled/completed and reservation is in the future
            return (status == "Chờ" || status == "Đã đặt") && reservationTime > DateTime.Now;
        }

        private static List<string> GetAvailableStatuses(string currentStatus, DateTime reservationTime)
        {
            var statuses = new List<string>();

            switch (currentStatus)
            {
                case "Chờ":
                    statuses.AddRange(new[] { "Đã đặt", "Đã hủy" });
                    break;
                case "Đã đặt":
                    if (reservationTime <= DateTime.Now)
                    {
                        statuses.Add("Hoàn thành");
                    }
                    if (reservationTime > DateTime.Now)
                    {
                        statuses.Add("Đã hủy");
                    }
                    break;
                case "Hoàn thành":
                case "Đã hủy":
                    // No status changes allowed for completed/cancelled reservations
                    break;
            }

            return statuses;
        }

        #endregion
    }
}