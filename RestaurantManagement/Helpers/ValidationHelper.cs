using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text;
using Ganss.Xss;

namespace RestaurantManagement.Helpers
{
    /// <summary>
    /// Helper class for formatting and displaying validation errors
    /// </summary>
    public static class ValidationHelper
    {
        private static readonly HtmlSanitizer _sanitizer = new HtmlSanitizer();

        /// <summary>
        /// Sanitizes input to prevent XSS attacks by removing or encoding HTML tags and scripts
        /// Requirements: 10.4
        /// </summary>
        /// <param name="input">The input string to sanitize</param>
        /// <returns>Sanitized string safe for HTML rendering</returns>
        public static string SanitizeInput(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            // Remove HTML tags and scripts, encode potentially dangerous content
            return _sanitizer.Sanitize(input);
        }
        /// <summary>
        /// Formats ModelState errors into a user-friendly string
        /// </summary>
        public static string FormatModelStateErrors(ModelStateDictionary modelState)
        {
            var errorMessages = new List<string>();

            foreach (var modelError in modelState)
            {
                foreach (var error in modelError.Value.Errors)
                {
                    var errorMessage = string.IsNullOrEmpty(error.ErrorMessage) 
                        ? "Giá trị không hợp lệ" 
                        : error.ErrorMessage;
                    
                    errorMessages.Add($"• {errorMessage}");
                }
            }

            return string.Join("\n", errorMessages);
        }

        /// <summary>
        /// Gets all validation errors as a dictionary for JSON responses
        /// </summary>
        public static Dictionary<string, string[]> GetValidationErrors(ModelStateDictionary modelState)
        {
            var errors = new Dictionary<string, string[]>();

            foreach (var modelError in modelState)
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

            return errors;
        }

        /// <summary>
        /// Adds a custom validation error to ModelState
        /// </summary>
        public static void AddValidationError(ModelStateDictionary modelState, string key, string errorMessage)
        {
            modelState.AddModelError(key, errorMessage);
        }

        /// <summary>
        /// Adds multiple validation errors to ModelState
        /// </summary>
        public static void AddValidationErrors(ModelStateDictionary modelState, Dictionary<string, string> errors)
        {
            foreach (var error in errors)
            {
                modelState.AddModelError(error.Key, error.Value);
            }
        }

        /// <summary>
        /// Checks if ModelState has errors for a specific property
        /// </summary>
        public static bool HasErrorsForProperty(ModelStateDictionary modelState, string propertyName)
        {
            return modelState.ContainsKey(propertyName) && modelState[propertyName]!.Errors.Count > 0;
        }

        /// <summary>
        /// Gets the first error message for a specific property
        /// </summary>
        public static string? GetFirstErrorForProperty(ModelStateDictionary modelState, string propertyName)
        {
            if (HasErrorsForProperty(modelState, propertyName))
            {
                var error = modelState[propertyName]!.Errors.FirstOrDefault();
                return string.IsNullOrEmpty(error?.ErrorMessage) ? "Giá trị không hợp lệ" : error.ErrorMessage;
            }
            return null;
        }

        /// <summary>
        /// Creates a summary of all validation errors for display
        /// </summary>
        public static string CreateErrorSummary(ModelStateDictionary modelState)
        {
            if (!modelState.IsValid)
            {
                var sb = new StringBuilder();
                sb.AppendLine("Vui lòng sửa các lỗi sau:");
                
                foreach (var modelError in modelState)
                {
                    foreach (var error in modelError.Value.Errors)
                    {
                        var errorMessage = string.IsNullOrEmpty(error.ErrorMessage) 
                            ? "Giá trị không hợp lệ" 
                            : error.ErrorMessage;
                        
                        sb.AppendLine($"• {errorMessage}");
                    }
                }
                
                return sb.ToString();
            }
            
            return string.Empty;
        }

        /// <summary>
        /// Validates required fields and adds appropriate error messages
        /// </summary>
        public static void ValidateRequiredFields(ModelStateDictionary modelState, Dictionary<string, object?> fields)
        {
            foreach (var field in fields)
            {
                if (field.Value == null || 
                    (field.Value is string str && string.IsNullOrWhiteSpace(str)) ||
                    (field.Value is int intVal && intVal <= 0))
                {
                    var fieldDisplayName = GetFieldDisplayName(field.Key);
                    modelState.AddModelError(field.Key, $"{fieldDisplayName} là bắt buộc");
                }
            }
        }

        /// <summary>
        /// Gets user-friendly display name for field names
        /// </summary>
        private static string GetFieldDisplayName(string fieldName)
        {
            return fieldName switch
            {
                "TenMon" => "Tên món ăn",
                "Gia" => "Giá",
                "MaDanhMuc" => "Danh mục",
                "TenDanhMuc" => "Tên danh mục",
                "TenBan" => "Tên bàn",
                "TrangThai" => "Trạng thái",
                "TenKhachHang" => "Tên khách hàng",
                "SoDienThoai" => "Số điện thoại",
                "TenNV" => "Tên nhân viên",
                "VaiTro" => "Vai trò",
                "Username" => "Tên đăng nhập",
                "Password" => "Mật khẩu",
                "Role" => "Vai trò",
                "NgayDat" => "Ngày đặt",
                "ThoiGianDat" => "Thời gian đặt",
                "SoNguoi" => "Số người",
                "SoLuong" => "Số lượng",
                "DonGia" => "Đơn giá",
                "TenNguyenLieu" => "Tên nguyên liệu",
                "DonViTinh" => "Đơn vị tính",
                "GiaNhap" => "Giá nhập",
                "NgayNhap" => "Ngày nhập",
                "NhaCungCap" => "Nhà cung cấp",
                _ => fieldName
            };
        }
    }
}