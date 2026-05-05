using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;
using RestaurantManagement.Helpers;

namespace RestaurantManagement.Controllers
{
    /// <summary>
    /// Public-facing controller for table reservations without authentication
    /// Requirements: 3.1, 3.2, 11.1, 11.2, 11.3, 11.4
    /// </summary>
    [AllowAnonymous]
    public class PublicReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly ICustomerService _customerService;
        private readonly ITableService _tableService;
        private readonly IMenuService _menuService;
        private readonly IOrderService _orderService;
        private readonly RestaurantDbContext _context;
        private readonly ILogger<PublicReservationController> _logger;

        public PublicReservationController(
            IReservationService reservationService,
            ICustomerService customerService,
            ITableService tableService,
            IMenuService menuService,
            IOrderService orderService,
            RestaurantDbContext context,
            ILogger<PublicReservationController> logger)
        {
            _reservationService = reservationService;
            _customerService = customerService;
            _tableService = tableService;
            _menuService = menuService;
            _orderService = orderService;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Display reservation form for public access
        /// Requirements: 3.1, 3.2
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new PublicReservationViewModel
            {
                NgayDat = DateTime.Today,
                ThoiGianDat = new TimeSpan(18, 0, 0), // Default to 6 PM
                SoNguoi = 2
            };

            // Load menu for pre-ordering
            await LoadMenuForReservation();

            return View(model);
        }

        /// <summary>
        /// Process reservation submission with full validation, customer management, and error handling
        /// Requirements: 3.1, 3.2, 3.3, 7.1, 7.2, 7.3, 7.5, 9.1, 10.6
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("reservation-limiter")]
        public async Task<IActionResult> Create(PublicReservationViewModel model)
        {
            try
            {
                // Validate ModelState for all required fields
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // Sanitize all text inputs using ValidationHelper.SanitizeInput
                model.TenKhachHang = ValidationHelper.SanitizeInput(model.TenKhachHang);
                model.SoDienThoai = ValidationHelper.SanitizeInput(model.SoDienThoai);
                model.GhiChu = ValidationHelper.SanitizeInput(model.GhiChu);

                // Call ValidateReservationDateTime to check date/time
                var dateTimeErrors = ValidateReservationDateTime(model.NgayDat, model.ThoiGianDat);
                if (dateTimeErrors.Any())
                {
                    foreach (var error in dateTimeErrors)
                    {
                        ModelState.AddModelError(error.Key, error.Value);
                    }
                    return View(model);
                }

                // Call CheckTableAvailability to verify table availability
                var isAvailable = await CheckTableAvailability(model.NgayDat, model.ThoiGianDat, model.SoNguoi);
                if (!isAvailable)
                {
                    ModelState.AddModelError("", "Không có bàn trống vào thời gian này");
                    return View(model);
                }

                // Call FindOrCreateCustomer to get/create customer record
                int customerId = await FindOrCreateCustomer(model.SoDienThoai, model.TenKhachHang);

                // Get an available table to assign to the reservation
                var availableTables = await _reservationService.GetAvailableTablesAsync(model.NgayDat, model.ThoiGianDat);
                var assignedTable = availableTables.FirstOrDefault();

                if (assignedTable == null)
                {
                    ModelState.AddModelError("", "Không có bàn trống vào thời gian này");
                    return View(model);
                }

                // Create CreateReservationViewModel
                var createReservationModel = new CreateReservationViewModel
                {
                    MaBan = assignedTable.MaBan,
                    TenKhachHang = model.TenKhachHang,
                    SoDienThoai = model.SoDienThoai,
                    NgayDat = model.NgayDat,
                    ThoiGianDat = model.ThoiGianDat,
                    SoNguoi = model.SoNguoi,
                    GhiChu = model.GhiChu
                };

                // Call IReservationService.CreateReservationAsync with status "Chờ"
                var created = await _reservationService.CreateReservationAsync(createReservationModel);

                if (!created)
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra khi tạo đặt bàn. Vui lòng thử lại.");
                    return View(model);
                }

                // Get the newly created reservation to retrieve its ID
                var reservations = await _reservationService.GetReservationsByCustomerAsync(customerId);
                var newReservation = reservations
                    .Where(r => r.NgayDat.Date == model.NgayDat.Date && 
                               r.ThoiGianDat.TimeOfDay == model.ThoiGianDat)
                    .OrderByDescending(r => r.MaDatBan)
                    .FirstOrDefault();

                if (newReservation == null)
                {
                    _logger.LogWarning("Reservation created but could not be retrieved for customer {CustomerId}", customerId);
                    ModelState.AddModelError("", "Đặt bàn thành công nhưng không thể hiển thị xác nhận. Vui lòng liên hệ nhà hàng.");
                    await LoadMenuForReservation();
                    return View(model);
                }

                // Create order if customer selected menu items
                if (model.OrderItems != null && model.OrderItems.Any(item => item.SoLuong > 0))
                {
                    try
                    {
                        // Create order directly for pre-order (bypass table status check)
                        var order = new HoaDon
                        {
                            NgayLap = DateTime.Now,
                            TrangThai = "Chưa thanh toán",
                            MaBan = assignedTable.MaBan,
                            MaKhachHang = customerId,
                            MaNV = null // No employee assigned yet
                        };

                        _context.HoaDons.Add(order);
                        await _context.SaveChangesAsync();

                        // Add menu items to the order
                        decimal totalAmount = 0;
                        foreach (var item in model.OrderItems.Where(i => i.SoLuong > 0))
                        {
                            var menuItem = await _menuService.GetMenuItemByIdAsync(item.MaMon);
                            if (menuItem != null)
                            {
                                var orderDetail = new ChiTietHoaDon
                                {
                                    MaHoaDon = order.MaHoaDon,
                                    MaMon = item.MaMon,
                                    SoLuong = item.SoLuong,
                                    DonGia = menuItem.Gia
                                };

                                _context.ChiTietHoaDons.Add(orderDetail);
                                totalAmount += menuItem.Gia * item.SoLuong;
                            }
                        }

                        await _context.SaveChangesAsync();
                        
                        _logger.LogInformation("Pre-order created successfully for reservation {ReservationId}, Order {OrderId}, Total: {Total}", 
                            newReservation.MaDatBan, order.MaHoaDon, totalAmount);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error creating order for reservation {ReservationId}", newReservation.MaDatBan);
                        // Continue anyway - reservation is created
                    }
                }

                // Redirect to Confirmation action with reservation ID
                return RedirectToAction("Confirmation", new { id = newReservation.MaDatBan });
            }
            catch (DbUpdateException ex)
            {
                // Catch DbUpdateException and log database errors
                _logger.LogError(ex, "Database error creating reservation for customer {CustomerName}, phone {Phone}", 
                    model.TenKhachHang, model.SoDienThoai);
                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo đặt bàn. Vui lòng thử lại.");
                await LoadMenuForReservation();
                return View(model);
            }
            catch (Exception ex)
            {
                // Catch general exceptions and log unexpected errors
                _logger.LogError(ex, "Unexpected error creating reservation for customer {CustomerName}, phone {Phone}", 
                    model.TenKhachHang, model.SoDienThoai);
                ModelState.AddModelError("", "Có lỗi hệ thống. Vui lòng liên hệ nhà hàng.");
                await LoadMenuForReservation();
                return View(model);
            }
        }

        /// <summary>
        /// AJAX endpoint to check table availability for a given date, time, and party size
        /// Requirements: 5.2, 5.3
        /// </summary>
        /// <param name="date">Reservation date</param>
        /// <param name="time">Reservation time</param>
        /// <param name="partySize">Number of people</param>
        /// <returns>JSON with availability status and message</returns>
        [HttpGet]
        public async Task<IActionResult> CheckAvailability(DateTime date, TimeSpan time, int partySize)
        {
            try
            {
                // Validate date and time
                var validationErrors = ValidateReservationDateTime(date, time);
                if (validationErrors.Any())
                {
                    return Json(new
                    {
                        available = false,
                        message = string.Join(". ", validationErrors.Values)
                    });
                }

                // Validate party size
                if (partySize < 1 || partySize > 20)
                {
                    return Json(new
                    {
                        available = false,
                        message = "Số người phải từ 1 đến 20"
                    });
                }

                // Check table availability
                var isAvailable = await CheckTableAvailability(date, time, partySize);

                if (isAvailable)
                {
                    return Json(new
                    {
                        available = true,
                        message = "Có bàn trống cho thời gian này"
                    });
                }
                else
                {
                    return Json(new
                    {
                        available = false,
                        message = "Không có bàn trống vào thời gian này. Vui lòng chọn thời gian khác."
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking table availability");
                return Json(new
                {
                    available = false,
                    message = "Có lỗi xảy ra khi kiểm tra bàn trống. Vui lòng thử lại."
                });
            }
        }

        /// <summary>
        /// Display reservation confirmation page with all reservation details
        /// Requirements: 8.1, 8.2, 8.3, 8.4, 8.5
        /// </summary>
        /// <param name="id">Reservation ID</param>
        /// <returns>Confirmation view with reservation details</returns>
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            try
            {
                // Call IReservationService.GetReservationByIdAsync(id)
                var reservation = await _reservationService.GetReservationByIdAsync(id);

                // If reservation not found, redirect to Create
                if (reservation == null)
                {
                    _logger.LogWarning("Reservation with ID {ReservationId} not found", id);
                    return RedirectToAction("Create");
                }

                // Map reservation to ReservationConfirmationViewModel
                var confirmationModel = new ReservationConfirmationViewModel
                {
                    MaDatBan = reservation.MaDatBan,
                    TenKhachHang = reservation.KhachHang?.TenKhachHang ?? "N/A",
                    SoDienThoai = reservation.KhachHang?.SoDienThoai ?? "N/A",
                    NgayDat = reservation.NgayDat,
                    ThoiGianDat = reservation.ThoiGianDat.TimeOfDay,
                    SoNguoi = reservation.SoNguoi,
                    TenBan = reservation.Ban?.TenBan ?? "N/A",
                    TrangThai = reservation.TrangThai,
                    GhiChu = reservation.GhiChu
                };

                // Load order items if exists
                if (reservation.Ban != null)
                {
                    var orders = await _orderService.GetOrdersByTableAsync(reservation.Ban.MaBan);
                    var recentOrder = orders
                        .Where(o => o.NgayLap.Date == reservation.NgayDat.Date)
                        .OrderByDescending(o => o.MaHoaDon)
                        .FirstOrDefault();

                    if (recentOrder != null)
                    {
                        confirmationModel.MaHoaDon = recentOrder.MaHoaDon;
                        var orderDetails = await _orderService.GetOrderDetailsAsync(recentOrder.MaHoaDon);
                        
                        if (orderDetails != null)
                        {
                            confirmationModel.OrderItems = orderDetails.Items.Select(item => new ReservationOrderItemViewModel
                            {
                                MaMon = item.MaMon,
                                TenMon = item.TenMon,
                                Gia = item.DonGia,
                                SoLuong = item.SoLuong
                            }).ToList();
                        }
                    }
                }

                // Return view with ReservationConfirmationViewModel
                return View(confirmationModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reservation confirmation for ID {ReservationId}", id);
                return RedirectToAction("Create");
            }
        }

        /// <summary>
        /// Validates reservation date and time against business rules
        /// Requirements: 3.4, 3.5, 9.5
        /// </summary>
        /// <param name="date">Reservation date</param>
        /// <param name="time">Reservation time</param>
        /// <returns>Dictionary of validation errors (empty if valid)</returns>
        private Dictionary<string, string> ValidateReservationDateTime(DateTime date, TimeSpan time)
        {
            var errors = new Dictionary<string, string>();

            // Combine date and time for validation
            var reservationDateTime = date.Date.Add(time);

            // Check if date is today or in the future
            if (date.Date < DateTime.Today)
            {
                errors.Add("NgayDat", "Ngày đặt phải từ hôm nay trở đi");
            }

            // Check if time is between 10:00 and 22:00
            if (time < new TimeSpan(10, 0, 0) || time > new TimeSpan(22, 0, 0))
            {
                errors.Add("ThoiGianDat", "Thời gian đặt bàn phải trong giờ hoạt động (10:00 - 22:00)");
            }
            // Check if time is at least 1 hour from current time (only if time is within business hours)
            else
            {
                var minimumDateTime = DateTime.Now.AddHours(1);
                if (reservationDateTime < minimumDateTime)
                {
                    errors.Add("ThoiGianDat", "Thời gian đặt bàn phải sau thời điểm hiện tại ít nhất 1 giờ");
                }
            }

            return errors;
        }

        /// <summary>
        /// Finds an existing customer by phone number or creates a new customer record
        /// Requirements: 6.1, 6.2, 6.3, 6.4, 6.5
        /// </summary>
        /// <param name="phone">Customer phone number</param>
        /// <param name="name">Customer name</param>
        /// <returns>Customer ID</returns>
        private async Task<int> FindOrCreateCustomer(string phone, string name)
        {
            // Try to find existing customer by phone number
            var existingCustomer = await _customerService.GetCustomerByPhoneAsync(phone);

            if (existingCustomer != null)
            {
                // Customer exists - check if name differs and update if needed
                if (existingCustomer.TenKhachHang != name.Trim())
                {
                    var updateModel = new UpdateCustomerViewModel
                    {
                        TenKhachHang = name.Trim(),
                        SoDienThoai = phone.Trim(),
                        DiaChi = existingCustomer.DiaChi,
                        Email = existingCustomer.Email
                    };

                    await _customerService.UpdateCustomerAsync(existingCustomer.MaKhachHang, updateModel);
                }

                return existingCustomer.MaKhachHang;
            }
            else
            {
                // Customer doesn't exist - create new customer record
                var createModel = new CreateCustomerViewModel
                {
                    TenKhachHang = name.Trim(),
                    SoDienThoai = phone.Trim()
                };

                var created = await _customerService.CreateCustomerAsync(createModel);

                if (!created)
                {
                    throw new InvalidOperationException("Failed to create customer record");
                }

                // Retrieve the newly created customer to get the ID
                var newCustomer = await _customerService.GetCustomerByPhoneAsync(phone);
                
                if (newCustomer == null)
                {
                    throw new InvalidOperationException("Failed to retrieve newly created customer");
                }

                return newCustomer.MaKhachHang;
            }
        }

        /// <summary>
        /// Checks if tables are available for the requested date, time, and party size
        /// Requirements: 5.1, 5.2, 5.4, 5.5
        /// </summary>
        /// <param name="date">Reservation date</param>
        /// <param name="time">Reservation time</param>
        /// <param name="partySize">Number of people</param>
        /// <returns>True if at least one table is available, false otherwise</returns>
        private async Task<bool> CheckTableAvailability(DateTime date, TimeSpan time, int partySize)
        {
            // Get available tables for the requested date and time
            var availableTables = await _reservationService.GetAvailableTablesAsync(date, time);

            // Note: The current system doesn't have explicit table capacity fields.
            // In a real implementation, you would filter by capacity >= partySize.
            // For now, we check if any tables are available.
            // Future enhancement: Add SucChua (capacity) field to Ban model and filter accordingly.
            
            return availableTables.Any();
        }

        /// <summary>
        /// Load menu items for reservation pre-ordering
        /// </summary>
        private async Task LoadMenuForReservation()
        {
            var categories = await _menuService.GetAllCategoriesAsync();
            var menuItems = await _menuService.GetAllMenuItemsAsync();

            var menuByCategory = categories.Select(cat => new
            {
                Category = cat,
                Items = menuItems.Where(item => item.MaDanhMuc == cat.MaDanhMuc).ToList()
            }).ToList();

            ViewBag.MenuByCategory = menuByCategory;
        }
    }
}
