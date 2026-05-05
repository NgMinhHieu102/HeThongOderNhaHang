using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin", "NhanVien")]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly ITableService _tableService;
        private readonly ICustomerService _customerService;

        public ReservationController(
            IReservationService reservationService,
            ITableService tableService,
            ICustomerService customerService)
        {
            _reservationService = reservationService;
            _tableService = tableService;
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(string? status, DateTime? date)
        {
            var reservations = await _reservationService.GetReservationsForListAsync();
            var stats = await _reservationService.GetReservationStatsAsync();

            // Filter by status if specified
            if (!string.IsNullOrEmpty(status))
            {
                reservations = reservations.Where(r => r.TrangThai == status);
            }

            // Filter by date if specified
            if (date.HasValue)
            {
                reservations = reservations.Where(r => r.NgayDat.Date == date.Value.Date);
            }

            var viewModel = new ReservationGridViewModel
            {
                Reservations = reservations.ToList(),
                Stats = stats,
                StatusFilter = status,
                DateFilter = date
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateViewBags();
            
            var model = new CreateReservationViewModel
            {
                NgayDat = DateTime.Today,
                ThoiGianDat = new TimeSpan(18, 0, 0), // Default to 6 PM
                SoNguoi = 2
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReservationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateViewBags();
                return View(model);
            }

            // Validate reservation date/time
            var reservationDateTime = model.NgayDat.Date.Add(model.ThoiGianDat);
            if (reservationDateTime <= DateTime.Now)
            {
                ModelState.AddModelError("", "Thời gian đặt bàn phải sau thời điểm hiện tại");
                await PopulateViewBags();
                return View(model);
            }

            // Check table availability
            if (!await _reservationService.IsTableAvailableAsync(model.MaBan, model.NgayDat, model.ThoiGianDat))
            {
                ModelState.AddModelError("MaBan", "Bàn đã được đặt vào thời gian này");
                await PopulateViewBags();
                return View(model);
            }

            var result = await _reservationService.CreateReservationAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Tạo đặt bàn thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi tạo đặt bàn");
            await PopulateViewBags();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var reservation = await _reservationService.GetReservationByIdAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }

            var model = new UpdateReservationViewModel
            {
                MaBan = reservation.MaBan,
                NgayDat = reservation.NgayDat,
                ThoiGianDat = reservation.ThoiGianDat.TimeOfDay,
                SoNguoi = reservation.SoNguoi,
                GhiChu = reservation.GhiChu
            };

            await PopulateViewBags();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateReservationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateViewBags();
                return View(model);
            }

            // Validate reservation date/time
            var reservationDateTime = model.NgayDat.Date.Add(model.ThoiGianDat);
            if (reservationDateTime <= DateTime.Now)
            {
                ModelState.AddModelError("", "Thời gian đặt bàn phải sau thời điểm hiện tại");
                await PopulateViewBags();
                return View(model);
            }

            // Check table availability (excluding current reservation)
            if (!await _reservationService.CheckTableConflictAsync(model.MaBan, model.NgayDat, model.ThoiGianDat, id))
            {
                ModelState.AddModelError("MaBan", "Bàn đã được đặt vào thời gian này");
                await PopulateViewBags();
                return View(model);
            }

            var result = await _reservationService.UpdateReservationAsync(id, model);
            if (result)
            {
                TempData["SuccessMessage"] = "Cập nhật đặt bàn thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật đặt bàn");
            await PopulateViewBags();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var reservationDetails = await _reservationService.GetReservationDetailsAsync(id);
            if (reservationDetails == null)
            {
                return NotFound();
            }

            return View(reservationDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var result = await _reservationService.UpdateReservationStatusAsync(id, status);
            if (result)
            {
                TempData["SuccessMessage"] = "Cập nhật trạng thái đặt bàn thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật trạng thái đặt bàn";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            var result = await _reservationService.ConfirmReservationAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Xác nhận đặt bàn thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xác nhận đặt bàn";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _reservationService.CancelReservationAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Hủy đặt bàn thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi hủy đặt bàn";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var result = await _reservationService.CompleteReservationAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Hoàn thành đặt bàn thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi hoàn thành đặt bàn";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _reservationService.DeleteReservationAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Xóa đặt bàn thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa đặt bàn";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> CheckAvailability(int tableId, DateTime date, TimeSpan time)
        {
            var isAvailable = await _reservationService.IsTableAvailableAsync(tableId, date, time);
            return Json(new { available = isAvailable });
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableTables(DateTime date, TimeSpan time)
        {
            var tables = await _reservationService.GetAvailableTablesAsync(date, time);
            var result = tables.Select(t => new
            {
                id = t.MaBan,
                name = t.TenBan
            });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> Calendar(DateTime? date)
        {
            var selectedDate = date ?? DateTime.Today;
            var reservations = await _reservationService.GetReservationsForCalendarAsync(selectedDate);
            
            ViewBag.SelectedDate = selectedDate;
            return View(reservations);
        }

        [HttpGet]
        public async Task<IActionResult> Today()
        {
            var todayReservations = await _reservationService.GetTodayReservationsAsync();
            return View(todayReservations);
        }

        [HttpGet]
        public async Task<IActionResult> Upcoming()
        {
            var upcomingReservations = await _reservationService.GetUpcomingReservationsAsync();
            return View(upcomingReservations);
        }

        private async Task PopulateViewBags()
        {
            var tables = await _tableService.GetAllTablesAsync();
            ViewBag.Tables = new SelectList(tables, "MaBan", "TenBan");

            // Generate time slots (every 30 minutes from 10:00 to 22:00)
            var timeSlots = new List<SelectListItem>();
            for (int hour = 10; hour <= 22; hour++)
            {
                for (int minute = 0; minute < 60; minute += 30)
                {
                    var time = new TimeSpan(hour, minute, 0);
                    timeSlots.Add(new SelectListItem
                    {
                        Value = time.ToString(),
                        Text = time.ToString(@"hh\:mm")
                    });
                }
            }
            ViewBag.TimeSlots = timeSlots;
        }
    }
}