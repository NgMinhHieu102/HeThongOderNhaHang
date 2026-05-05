using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin")]
    public class RevenueController : Controller
    {
        private readonly IRevenueService _revenueService;
        private readonly IEmployeeService _employeeService;
        private readonly IMenuService _menuService;

        public RevenueController(IRevenueService revenueService, IEmployeeService employeeService, IMenuService menuService)
        {
            _revenueService = revenueService;
            _employeeService = employeeService;
            _menuService = menuService;
        }

        // GET: Revenue
        public async Task<IActionResult> Index()
        {
            var dashboard = await _revenueService.GetRevenueDashboardAsync();
            return View(dashboard);
        }

        // GET: Revenue/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var dashboard = await _revenueService.GetRevenueDashboardAsync();
            var kpis = await _revenueService.GetRevenueKPIsAsync(DateTime.Today.AddDays(-30), DateTime.Today);
            
            ViewBag.KPIs = kpis;
            return View(dashboard);
        }

        // GET: Revenue/Daily
        public async Task<IActionResult> Daily(DateTime? date = null)
        {
            var selectedDate = date ?? DateTime.Today;
            var dailyRevenue = await _revenueService.GetDailyRevenueAsync(selectedDate);
            var hourlyRevenue = await _revenueService.GetHourlyRevenueAsync(selectedDate);
            
            ViewBag.SelectedDate = selectedDate;
            ViewBag.HourlyRevenue = hourlyRevenue;
            
            return View(dailyRevenue);
        }

        // GET: Revenue/Monthly
        public async Task<IActionResult> Monthly(int? year = null, int? month = null)
        {
            var selectedYear = year ?? DateTime.Today.Year;
            var selectedMonth = month ?? DateTime.Today.Month;
            
            var monthlyRevenue = await _revenueService.GetMonthlyRevenueAsync(selectedYear, selectedMonth);
            
            ViewBag.SelectedYear = selectedYear;
            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.Years = Enumerable.Range(DateTime.Today.Year - 2, 5).Select(y => new SelectListItem { Value = y.ToString(), Text = y.ToString() });
            ViewBag.Months = Enumerable.Range(1, 12).Select(m => new SelectListItem { Value = m.ToString(), Text = new DateTime(2000, m, 1).ToString("MMMM", new System.Globalization.CultureInfo("vi-VN")) });
            
            return View(monthlyRevenue);
        }

        // GET: Revenue/Analytics
        public async Task<IActionResult> Analytics(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;
            
            var analytics = await _revenueService.GetRevenueAnalyticsAsync(from, to);
            
            ViewBag.FromDate = from;
            ViewBag.ToDate = to;
            
            return View(analytics);
        }

        // GET: Revenue/Reports
        public async Task<IActionResult> Reports()
        {
            // Get today's revenue
            var today = DateTime.Today;
            var todayRevenue = await _revenueService.GetDailyRevenueAsync(today);
            
            // Get month revenue
            var monthRevenue = await _revenueService.GetMonthlyRevenueAsync(today.Year, today.Month);
            
            // Get today's orders count
            var todayOrders = todayRevenue?.TotalOrders ?? 0;
            var avgOrderValue = todayOrders > 0 ? (todayRevenue?.TotalRevenue ?? 0) / todayOrders : 0;
            
            ViewBag.TodayRevenue = todayRevenue?.TotalRevenue ?? 0;
            ViewBag.MonthRevenue = monthRevenue?.TotalRevenue ?? 0;
            ViewBag.TodayOrders = todayOrders;
            ViewBag.AvgOrderValue = avgOrderValue;
            
            var filter = new RevenueFilterViewModel();
            await PopulateFilterDropdowns();
            return View(filter);
        }

        // POST: Revenue/Reports
        [HttpPost]
        public async Task<IActionResult> Reports(RevenueFilterViewModel filter)
        {
            if (ModelState.IsValid)
            {
                var report = await _revenueService.GenerateRevenueReportAsync(filter.FromDate, filter.ToDate, filter.ReportType);
                
                ViewBag.Report = report;
                ViewBag.Filter = filter;
            }
            
            await PopulateFilterDropdowns();
            return View(filter);
        }

        // GET: Revenue/Comparison
        public async Task<IActionResult> Comparison(DateTime? currentFromDate = null, DateTime? currentToDate = null, 
                                                   DateTime? previousFromDate = null, DateTime? previousToDate = null)
        {
            var currentFrom = currentFromDate ?? DateTime.Today.AddDays(-30);
            var currentTo = currentToDate ?? DateTime.Today;
            var previousFrom = previousFromDate ?? currentFrom.AddDays(-31);
            var previousTo = previousToDate ?? currentTo.AddDays(-31);
            
            var comparison = await _revenueService.GetRevenueComparisonAsync(currentFrom, currentTo, previousFrom, previousTo);
            
            ViewBag.CurrentFromDate = currentFrom;
            ViewBag.CurrentToDate = currentTo;
            ViewBag.PreviousFromDate = previousFrom;
            ViewBag.PreviousToDate = previousTo;
            
            return View(comparison);
        }

        // GET: Revenue/TopItems
        public async Task<IActionResult> TopItems(DateTime? fromDate = null, DateTime? toDate = null, int topCount = 10)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;
            
            var topItems = await _revenueService.GetTopSellingItemsAsync(from, to, topCount);
            
            ViewBag.FromDate = from;
            ViewBag.ToDate = to;
            ViewBag.TopCount = topCount;
            
            return View(topItems);
        }

        // GET: Revenue/Categories
        public async Task<IActionResult> Categories(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;
            
            var categories = await _revenueService.GetCategoryRevenueAsync(from, to);
            
            ViewBag.FromDate = from;
            ViewBag.ToDate = to;
            
            return View(categories);
        }

        // GET: Revenue/Employees
        public async Task<IActionResult> Employees(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;
            
            var employees = await _revenueService.GetEmployeeRevenueAsync(from, to);
            
            ViewBag.FromDate = from;
            ViewBag.ToDate = to;
            
            return View(employees);
        }

        // GET: Revenue/Trends
        public async Task<IActionResult> Trends(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-90);
            var to = toDate ?? DateTime.Today;
            
            var trends = await _revenueService.GetRevenueTrendAsync(from, to);
            
            ViewBag.FromDate = from;
            ViewBag.ToDate = to;
            
            return View(trends);
        }

        // GET: Revenue/Forecast
        public async Task<IActionResult> Forecast(DateTime? fromDate = null, int forecastDays = 30)
        {
            var from = fromDate ?? DateTime.Today.AddDays(1);
            
            var forecast = await _revenueService.GetRevenueForecastAsync(from, forecastDays);
            
            ViewBag.FromDate = from;
            ViewBag.ForecastDays = forecastDays;
            
            return View(forecast);
        }

        // GET: Revenue/PaymentMethods
        public async Task<IActionResult> PaymentMethods(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;
            
            var paymentMethods = await _revenueService.GetPaymentMethodRevenueAsync(from, to);
            
            ViewBag.FromDate = from;
            ViewBag.ToDate = to;
            
            return View(paymentMethods);
        }

        // POST: Revenue/Export
        [HttpPost]
        public async Task<IActionResult> Export(RevenueExportViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _revenueService.ExportRevenueDataAsync(model.FromDate, model.ToDate, model.Format);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Xuất dữ liệu thành công!";
                    
                    // In a real application, you would return the file
                    // return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", model.FileName);
                }
                else
                {
                    TempData["ErrorMessage"] = "Không thể xuất dữ liệu. Vui lòng thử lại.";
                }
            }
            
            return RedirectToAction(nameof(Reports));
        }

        // API endpoints for AJAX calls
        [HttpGet]
        public async Task<IActionResult> GetDailyRevenueData(DateTime fromDate, DateTime toDate)
        {
            var dailyData = await _revenueService.GetDailyRevenueRangeAsync(fromDate, toDate);
            return Json(dailyData);
        }

        [HttpGet]
        public async Task<IActionResult> GetHourlyRevenueData(DateTime date)
        {
            var hourlyData = await _revenueService.GetHourlyRevenueAsync(date);
            return Json(hourlyData);
        }

        [HttpGet]
        public async Task<IActionResult> GetCategoryRevenueData(DateTime fromDate, DateTime toDate)
        {
            var categoryData = await _revenueService.GetCategoryRevenueAsync(fromDate, toDate);
            return Json(categoryData);
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeRevenueData(DateTime fromDate, DateTime toDate)
        {
            var employeeData = await _revenueService.GetEmployeeRevenueAsync(fromDate, toDate);
            return Json(employeeData);
        }

        [HttpGet]
        public async Task<IActionResult> GetRevenueSummary(DateTime fromDate, DateTime toDate)
        {
            var summary = await _revenueService.GetRevenueSummaryAsync(fromDate, toDate);
            return Json(summary);
        }

        [HttpGet]
        public async Task<IActionResult> GetRevenueKPIs(DateTime fromDate, DateTime toDate)
        {
            var kpis = await _revenueService.GetRevenueKPIsAsync(fromDate, toDate);
            return Json(kpis);
        }

        // Helper methods
        private async Task PopulateFilterDropdowns()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            var categories = await _menuService.GetAllCategoriesAsync();
            
            ViewBag.Employees = new SelectList(employees.Select(e => new { 
                Value = e.MaNV, 
                Text = e.TenNV 
            }), "Value", "Text");
            
            ViewBag.Categories = new SelectList(categories.Select(c => new { 
                Value = c.MaDanhMuc, 
                Text = c.TenDanhMuc 
            }), "Value", "Text");
            
            ViewBag.ReportTypes = new SelectList(new[]
            {
                new { Value = "daily", Text = "Báo cáo theo ngày" },
                new { Value = "monthly", Text = "Báo cáo theo tháng" },
                new { Value = "summary", Text = "Báo cáo tổng hợp" },
                new { Value = "detailed", Text = "Báo cáo chi tiết" }
            }, "Value", "Text");
            
            ViewBag.PaymentMethods = new SelectList(new[]
            {
                new { Value = "cash", Text = "Tiền mặt" },
                new { Value = "card", Text = "Thẻ tín dụng" },
                new { Value = "transfer", Text = "Chuyển khoản" }
            }, "Value", "Text");
        }
    }
}