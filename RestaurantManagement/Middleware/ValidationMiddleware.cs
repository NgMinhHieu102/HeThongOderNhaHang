using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Middleware
{
    /// <summary>
    /// Action filter to handle model validation errors and provide user-friendly error messages
    /// </summary>
    public class ValidationActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = new Dictionary<string, string[]>();
                
                foreach (var modelError in context.ModelState)
                {
                    var errorMessages = modelError.Value.Errors
                        .Select(error => string.IsNullOrEmpty(error.ErrorMessage) 
                            ? "Giá trị không hợp lệ" 
                            : error.ErrorMessage)
                        .ToArray();
                    
                    if (errorMessages.Length > 0)
                    {
                        errors[modelError.Key] = errorMessages;
                    }
                }

                // For AJAX requests, return JSON
                if (IsAjaxRequest(context.HttpContext.Request))
                {
                    var errorResponse = new
                    {
                        message = "Dữ liệu không hợp lệ",
                        errors = errors,
                        errorCode = "VALIDATION_ERROR"
                    };

                    context.Result = new BadRequestObjectResult(errorResponse);
                    return;
                }

                // For regular form submissions, add errors to TempData and redirect back
                var controller = context.Controller as Controller;
                if (controller != null)
                {
                    foreach (var error in errors)
                    {
                        foreach (var message in error.Value)
                        {
                            controller.ModelState.AddModelError(error.Key, message);
                        }
                    }
                }
            }

            base.OnActionExecuting(context);
        }

        private static bool IsAjaxRequest(HttpRequest request)
        {
            return request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                   request.Headers["Content-Type"].ToString().Contains("application/json");
        }
    }

    /// <summary>
    /// Custom validation service for complex business rule validation
    /// </summary>
    public interface IValidationService
    {
        Task<ValidationResult> ValidateAsync<T>(T model) where T : class;
        Task<ValidationResult> ValidateBusinessRulesAsync<T>(T model) where T : class;
    }

    public class ValidationService : IValidationService
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<ValidationResult> ValidateAsync<T>(T model) where T : class
        {
            var validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var validationContext = new ValidationContext(model, _serviceProvider, null);

            // Validate data annotations
            var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

            // Validate business rules
            var businessRuleResult = await ValidateBusinessRulesAsync(model);
            
            if (!businessRuleResult.IsValid)
            {
                validationResults.AddRange(businessRuleResult.Errors.Select(e => 
                    new System.ComponentModel.DataAnnotations.ValidationResult(e.ErrorMessage, new[] { e.PropertyName })));
                isValid = false;
            }

            return new ValidationResult
            {
                IsValid = isValid,
                Errors = validationResults.Select(vr => new ValidationError
                {
                    PropertyName = vr.MemberNames.FirstOrDefault() ?? string.Empty,
                    ErrorMessage = vr.ErrorMessage ?? "Validation error"
                }).ToList()
            };
        }

        public async Task<ValidationResult> ValidateBusinessRulesAsync<T>(T model) where T : class
        {
            var errors = new List<ValidationError>();

            // Add specific business rule validations based on model type
            switch (model)
            {
                case RestaurantManagement.Models.DatBan datBan:
                    await ValidateReservationBusinessRules(datBan, errors);
                    break;
                
                case RestaurantManagement.Models.HoaDon hoaDon:
                    await ValidateInvoiceBusinessRules(hoaDon, errors);
                    break;
                
                case RestaurantManagement.Models.ChiTietHoaDon chiTiet:
                    await ValidateInvoiceDetailBusinessRules(chiTiet, errors);
                    break;
                
                case RestaurantManagement.Models.MonAn monAn:
                    await ValidateMenuItemBusinessRules(monAn, errors);
                    break;
                
                case RestaurantManagement.Models.Kho kho:
                    await ValidateInventoryBusinessRules(kho, errors);
                    break;
                
                case RestaurantManagement.Models.TaiKhoan taiKhoan:
                    await ValidateAccountBusinessRules(taiKhoan, errors);
                    break;
            }

            return new ValidationResult
            {
                IsValid = errors.Count == 0,
                Errors = errors
            };
        }

        private async Task ValidateReservationBusinessRules(RestaurantManagement.Models.DatBan datBan, List<ValidationError> errors)
        {
            // Validate reservation time is not in the past (with some buffer)
            if (datBan.ThoiGianDat < DateTime.Now.AddMinutes(30))
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(datBan.ThoiGianDat),
                    ErrorMessage = "Thời gian đặt bàn phải ít nhất 30 phút từ bây giờ"
                });
            }

            // Validate reservation is within business hours (example: 10 AM - 10 PM)
            var hour = datBan.ThoiGianDat.Hour;
            if (hour < 10 || hour >= 22)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(datBan.ThoiGianDat),
                    ErrorMessage = "Thời gian đặt bàn phải trong giờ hoạt động (10:00 - 22:00)"
                });
            }

            // Validate reservation is not too far in the future (e.g., max 30 days)
            if (datBan.ThoiGianDat > DateTime.Now.AddDays(30))
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(datBan.ThoiGianDat),
                    ErrorMessage = "Không thể đặt bàn quá 30 ngày từ hôm nay"
                });
            }

            // Validate reasonable party size
            if (datBan.SoNguoi > 20)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(datBan.SoNguoi),
                    ErrorMessage = "Số người tối đa cho một đặt bàn là 20. Vui lòng liên hệ trực tiếp cho nhóm lớn hơn."
                });
            }

            await Task.CompletedTask; // Placeholder for async operations
        }

        private async Task ValidateInvoiceBusinessRules(RestaurantManagement.Models.HoaDon hoaDon, List<ValidationError> errors)
        {
            // Validate invoice date is not in the future
            if (hoaDon.NgayLap > DateTime.Now)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(hoaDon.NgayLap),
                    ErrorMessage = "Ngày lập hóa đơn không được là ngày trong tương lai"
                });
            }

            // Validate invoice date is not too old (e.g., max 7 days old for new invoices)
            if (hoaDon.NgayLap < DateTime.Now.AddDays(-7))
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(hoaDon.NgayLap),
                    ErrorMessage = "Không thể tạo hóa đơn cho ngày quá 7 ngày trước"
                });
            }

            await Task.CompletedTask; // Placeholder for async operations
        }

        private async Task ValidateInvoiceDetailBusinessRules(RestaurantManagement.Models.ChiTietHoaDon chiTiet, List<ValidationError> errors)
        {
            // Validate reasonable quantity limits
            if (chiTiet.SoLuong > 50)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(chiTiet.SoLuong),
                    ErrorMessage = "Số lượng tối đa cho một món là 50. Vui lòng tách thành nhiều dòng nếu cần."
                });
            }

            // Validate unit price is reasonable (not negative, not extremely high)
            if (chiTiet.DonGia < 0)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(chiTiet.DonGia),
                    ErrorMessage = "Đơn giá không được âm"
                });
            }

            if (chiTiet.DonGia > 10000000) // 10 million VND
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(chiTiet.DonGia),
                    ErrorMessage = "Đơn giá quá cao. Vui lòng kiểm tra lại."
                });
            }

            await Task.CompletedTask; // Placeholder for async operations
        }

        private async Task ValidateMenuItemBusinessRules(RestaurantManagement.Models.MonAn monAn, List<ValidationError> errors)
        {
            // Validate menu item price is reasonable
            if (monAn.Gia < 1000)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(monAn.Gia),
                    ErrorMessage = "Giá món ăn tối thiểu là 1,000 VNĐ"
                });
            }

            if (monAn.Gia > 5000000) // 5 million VND
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(monAn.Gia),
                    ErrorMessage = "Giá món ăn không được vượt quá 5,000,000 VNĐ"
                });
            }

            await Task.CompletedTask;
        }

        private async Task ValidateInventoryBusinessRules(RestaurantManagement.Models.Kho kho, List<ValidationError> errors)
        {
            // Validate inventory date is not too old
            if (kho.NgayNhap < DateTime.Now.AddYears(-2))
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(kho.NgayNhap),
                    ErrorMessage = "Ngày nhập không được quá 2 năm trước"
                });
            }

            // Validate reasonable quantity limits
            if (kho.SoLuong > 100000)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(kho.SoLuong),
                    ErrorMessage = "Số lượng kho không được vượt quá 100,000"
                });
            }

            // Validate reasonable price limits
            if (kho.GiaNhap > 100000000) // 100 million VND
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(kho.GiaNhap),
                    ErrorMessage = "Giá nhập không được vượt quá 100,000,000 VNĐ"
                });
            }

            await Task.CompletedTask;
        }

        private async Task ValidateAccountBusinessRules(RestaurantManagement.Models.TaiKhoan taiKhoan, List<ValidationError> errors)
        {
            // Validate username format (additional business rules)
            if (taiKhoan.Username.Length < 3)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(taiKhoan.Username),
                    ErrorMessage = "Tên đăng nhập phải có ít nhất 3 ký tự"
                });
            }

            // Validate password strength (basic check)
            if (taiKhoan.Password.Length < 6)
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(taiKhoan.Password),
                    ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự"
                });
            }

            // Validate role is appropriate
            var allowedRoles = new[] { "Admin", "NhanVien" };
            if (!allowedRoles.Contains(taiKhoan.Role))
            {
                errors.Add(new ValidationError
                {
                    PropertyName = nameof(taiKhoan.Role),
                    ErrorMessage = "Vai trò phải là Admin hoặc NhanVien"
                });
            }

            await Task.CompletedTask;
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<ValidationError> Errors { get; set; } = new List<ValidationError>();
    }

    public class ValidationError
    {
        public string PropertyName { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}