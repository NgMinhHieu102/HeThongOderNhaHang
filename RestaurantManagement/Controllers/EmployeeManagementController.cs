using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin")]
    public class EmployeeManagementController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeManagementController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET: EmployeeManagement
        public async Task<IActionResult> Index(string? role = null, string? status = null, bool hasAccountOnly = false, string? searchTerm = null)
        {
            var employees = await _employeeService.GetEmployeesForListAsync();
            var stats = await _employeeService.GetEmployeeStatsAsync();

            // Apply filters
            if (!string.IsNullOrEmpty(role))
            {
                employees = employees.Where(e => e.VaiTro == role);
            }

            if (!string.IsNullOrEmpty(status))
            {
                employees = employees.Where(e => e.AccountStatus == status);
            }

            if (hasAccountOnly)
            {
                employees = employees.Where(e => e.HasAccount);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                employees = employees.Where(e => e.TenNV.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                                (e.Username != null && e.Username.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
            }

            var viewModel = new EmployeeGridViewModel
            {
                Employees = employees.ToList(),
                Stats = stats,
                RoleFilter = role,
                StatusFilter = status,
                HasAccountFilter = hasAccountOnly,
                SearchTerm = searchTerm
            };

            // Populate filter dropdowns
            ViewBag.RoleList = new SelectList(new[]
            {
                new { Value = "", Text = "Tất cả vai trò" },
                new { Value = "Admin", Text = "Quản lý" },
                new { Value = "NhanVien", Text = "Nhân viên" }
            }, "Value", "Text", role);

            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "", Text = "Tất cả trạng thái" },
                new { Value = "Hoạt động", Text = "Hoạt động" },
                new { Value = "Vô hiệu hóa", Text = "Vô hiệu hóa" },
                new { Value = "Không có tài khoản", Text = "Không có tài khoản" }
            }, "Value", "Text", status);

            return View(viewModel);
        }

        // GET: EmployeeManagement/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeService.GetEmployeeDetailsAsync(id);
            if (employee == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nhân viên.";
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        // GET: EmployeeManagement/Create
        public async Task<IActionResult> Create()
        {
            var roles = await _employeeService.GetAvailableRolesAsync();
            ViewBag.Roles = new SelectList(roles.Select(r => new { Value = r, Text = GetRoleDisplayName(r) }), "Value", "Text");

            var model = new CreateEmployeeViewModel
            {
                NgayVaoLam = DateTime.Today,
                CreateAccount = true
            };

            return View(model);
        }

        // POST: EmployeeManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateEmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Validate username if creating account
                if (model.CreateAccount && !string.IsNullOrEmpty(model.Username))
                {
                    var isUsernameAvailable = await _employeeService.IsUsernameAvailableAsync(model.Username);
                    if (!isUsernameAvailable)
                    {
                        ModelState.AddModelError("Username", "Tên đăng nhập đã được sử dụng.");
                    }
                }

                if (ModelState.IsValid)
                {
                    var success = await _employeeService.CreateEmployeeAsync(model);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Thêm nhân viên thành công!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể thêm nhân viên. Vui lòng thử lại.");
                    }
                }
            }

            var roles = await _employeeService.GetAvailableRolesAsync();
            ViewBag.Roles = new SelectList(roles.Select(r => new { Value = r, Text = GetRoleDisplayName(r) }), "Value", "Text");

            return View(model);
        }

        // GET: EmployeeManagement/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nhân viên.";
                return RedirectToAction(nameof(Index));
            }

            var model = new UpdateEmployeeViewModel
            {
                TenNV = employee.TenNV,
                VaiTro = employee.VaiTro,
                NgayVaoLam = DateTime.Today // Simplified
            };

            var roles = await _employeeService.GetAvailableRolesAsync();
            ViewBag.Roles = new SelectList(roles.Select(r => new { Value = r, Text = GetRoleDisplayName(r) }), "Value", "Text");

            return View(model);
        }

        // POST: EmployeeManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateEmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _employeeService.UpdateEmployeeAsync(id, model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Cập nhật nhân viên thành công!";
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ModelState.AddModelError("", "Không thể cập nhật nhân viên. Vui lòng thử lại.");
                }
            }

            var roles = await _employeeService.GetAvailableRolesAsync();
            ViewBag.Roles = new SelectList(roles.Select(r => new { Value = r, Text = GetRoleDisplayName(r) }), "Value", "Text");

            return View(model);
        }

        // POST: EmployeeManagement/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _employeeService.DeleteEmployeeAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Xóa nhân viên thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa nhân viên. Nhân viên có thể đã có đơn hàng hoặc dữ liệu liên quan.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: EmployeeManagement/CreateAccount/5
        public async Task<IActionResult> CreateAccount(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nhân viên.";
                return RedirectToAction(nameof(Index));
            }

            if (await _employeeService.HasEmployeeAccountAsync(id))
            {
                TempData["ErrorMessage"] = "Nhân viên đã có tài khoản.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ViewBag.EmployeeName = employee.TenNV;
            ViewBag.EmployeeId = id;

            var roles = await _employeeService.GetAvailableRolesAsync();
            ViewBag.Roles = new SelectList(roles.Select(r => new { Value = r, Text = GetRoleDisplayName(r) }), "Value", "Text", employee.VaiTro);

            var model = new CreateEmployeeAccountViewModel
            {
                Role = employee.VaiTro
            };

            return View(model);
        }

        // POST: EmployeeManagement/CreateAccount/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAccount(int id, CreateEmployeeAccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                var isUsernameAvailable = await _employeeService.IsUsernameAvailableAsync(model.Username);
                if (!isUsernameAvailable)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập đã được sử dụng.");
                }
                else
                {
                    var success = await _employeeService.CreateEmployeeAccountAsync(id, model);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Tạo tài khoản thành công!";
                        return RedirectToAction(nameof(Details), new { id });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể tạo tài khoản. Vui lòng thử lại.");
                    }
                }
            }

            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            ViewBag.EmployeeName = employee?.TenNV;
            ViewBag.EmployeeId = id;

            var roles = await _employeeService.GetAvailableRolesAsync();
            ViewBag.Roles = new SelectList(roles.Select(r => new { Value = r, Text = GetRoleDisplayName(r) }), "Value", "Text");

            return View(model);
        }

        // GET: EmployeeManagement/EditAccount/5
        public async Task<IActionResult> EditAccount(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee?.TaiKhoan == null)
            {
                TempData["ErrorMessage"] = "Nhân viên không có tài khoản.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ViewBag.EmployeeName = employee.TenNV;
            ViewBag.EmployeeId = id;

            var roles = await _employeeService.GetAvailableRolesAsync();
            ViewBag.Roles = new SelectList(roles.Select(r => new { Value = r, Text = GetRoleDisplayName(r) }), "Value", "Text");

            var model = new UpdateEmployeeAccountViewModel
            {
                Username = employee.TaiKhoan.Username,
                Role = employee.TaiKhoan.Role,
                TrangThai = employee.TaiKhoan.TrangThai
            };

            return View(model);
        }

        // POST: EmployeeManagement/EditAccount/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAccount(int id, UpdateEmployeeAccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                var isUsernameAvailable = await _employeeService.IsUsernameAvailableAsync(model.Username, id);
                if (!isUsernameAvailable)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập đã được sử dụng.");
                }
                else
                {
                    var success = await _employeeService.UpdateEmployeeAccountAsync(id, model);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Cập nhật tài khoản thành công!";
                        return RedirectToAction(nameof(Details), new { id });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể cập nhật tài khoản. Vui lòng thử lại.");
                    }
                }
            }

            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            ViewBag.EmployeeName = employee?.TenNV;
            ViewBag.EmployeeId = id;

            var roles = await _employeeService.GetAvailableRolesAsync();
            ViewBag.Roles = new SelectList(roles.Select(r => new { Value = r, Text = GetRoleDisplayName(r) }), "Value", "Text");

            return View(model);
        }

        // GET: EmployeeManagement/ResetPassword/5
        public async Task<IActionResult> ResetPassword(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee?.TaiKhoan == null)
            {
                TempData["ErrorMessage"] = "Nhân viên không có tài khoản.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ViewBag.EmployeeName = employee.TenNV;
            ViewBag.EmployeeId = id;

            return View(new ResetPasswordViewModel());
        }

        // POST: EmployeeManagement/ResetPassword/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _employeeService.ResetEmployeePasswordAsync(id, model.NewPassword);
                if (success)
                {
                    TempData["SuccessMessage"] = "Đặt lại mật khẩu thành công!";
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ModelState.AddModelError("", "Không thể đặt lại mật khẩu. Vui lòng thử lại.");
                }
            }

            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            ViewBag.EmployeeName = employee?.TenNV;
            ViewBag.EmployeeId = id;

            return View(model);
        }

        // POST: EmployeeManagement/ActivateAccount/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateAccount(int id)
        {
            var success = await _employeeService.ActivateEmployeeAccountAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Kích hoạt tài khoản thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể kích hoạt tài khoản.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: EmployeeManagement/DeactivateAccount/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateAccount(int id)
        {
            var success = await _employeeService.DeactivateEmployeeAccountAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Vô hiệu hóa tài khoản thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể vô hiệu hóa tài khoản.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: EmployeeManagement/Performance
        public async Task<IActionResult> Performance(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var from = fromDate ?? DateTime.Now.AddDays(-30);
            var to = toDate ?? DateTime.Now;

            var performance = await _employeeService.GetEmployeePerformanceAsync(from, to);

            ViewBag.FromDate = from;
            ViewBag.ToDate = to;

            return View(performance);
        }

        // GET: EmployeeManagement/Reports
        public async Task<IActionResult> Reports()
        {
            var summaryReport = await _employeeService.GetEmployeeSummaryReportAsync();
            return View(summaryReport);
        }

        // API endpoints for AJAX calls
        [HttpGet]
        public async Task<IActionResult> CheckUsername(string username, int? employeeId = null)
        {
            if (string.IsNullOrEmpty(username))
            {
                return Json(true);
            }

            var isAvailable = await _employeeService.IsUsernameAvailableAsync(username, employeeId);
            return Json(isAvailable);
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeStats()
        {
            var stats = await _employeeService.GetEmployeeStatsAsync();
            return Json(stats);
        }

        // Helper methods
        private string GetRoleDisplayName(string role)
        {
            return role switch
            {
                "Admin" => "Quản lý",
                "NhanVien" => "Nhân viên",
                _ => role
            };
        }
    }
}