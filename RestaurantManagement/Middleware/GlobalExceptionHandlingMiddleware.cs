using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace RestaurantManagement.Middleware
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            var errorResponse = new ErrorResponse();

            switch (exception)
            {
                case ValidationException validationEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = "Dữ liệu không hợp lệ";
                    errorResponse.Details = validationEx.Message;
                    errorResponse.ErrorCode = "VALIDATION_ERROR";
                    break;

                case DbUpdateException dbEx when dbEx.InnerException?.Message.Contains("UNIQUE constraint failed") == true:
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    errorResponse.Message = GetUniqueConstraintErrorMessage(dbEx.InnerException.Message);
                    errorResponse.ErrorCode = "DUPLICATE_DATA";
                    break;

                case DbUpdateException dbEx when dbEx.InnerException?.Message.Contains("FOREIGN KEY constraint failed") == true:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = GetForeignKeyConstraintErrorMessage(dbEx.InnerException.Message);
                    errorResponse.ErrorCode = "FOREIGN_KEY_CONSTRAINT";
                    break;

                case DbUpdateException dbEx when dbEx.InnerException?.Message.Contains("CHECK constraint failed") == true:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = GetCheckConstraintErrorMessage(dbEx.InnerException.Message);
                    errorResponse.ErrorCode = "CHECK_CONSTRAINT";
                    break;

                case UnauthorizedAccessException:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    errorResponse.Message = "Bạn không có quyền truy cập tài nguyên này";
                    errorResponse.ErrorCode = "UNAUTHORIZED";
                    break;

                case ArgumentException argEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = "Tham số không hợp lệ: " + argEx.Message;
                    errorResponse.ErrorCode = "INVALID_ARGUMENT";
                    break;

                case InvalidOperationException invalidOpEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = "Thao tác không hợp lệ: " + invalidOpEx.Message;
                    errorResponse.ErrorCode = "INVALID_OPERATION";
                    break;

                case KeyNotFoundException:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    errorResponse.Message = "Không tìm thấy dữ liệu yêu cầu";
                    errorResponse.ErrorCode = "NOT_FOUND";
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    errorResponse.Message = "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.";
                    errorResponse.ErrorCode = "INTERNAL_SERVER_ERROR";
                    break;
            }

            errorResponse.TraceId = context.TraceIdentifier;
            errorResponse.Timestamp = DateTime.UtcNow;

            var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await response.WriteAsync(jsonResponse);
        }

        private static string GetUniqueConstraintErrorMessage(string constraintMessage)
        {
            if (constraintMessage.Contains("Username"))
                return "Tên đăng nhập đã tồn tại. Vui lòng chọn tên đăng nhập khác.";
            
            if (constraintMessage.Contains("SoDienThoai"))
                return "Số điện thoại đã được sử dụng. Vui lòng kiểm tra lại.";
            
            if (constraintMessage.Contains("TenDanhMuc"))
                return "Tên danh mục đã tồn tại. Vui lòng chọn tên khác.";
            
            if (constraintMessage.Contains("TenBan"))
                return "Tên bàn đã tồn tại. Vui lòng chọn tên khác.";

            return "Dữ liệu đã tồn tại trong hệ thống. Vui lòng kiểm tra lại.";
        }

        private static string GetForeignKeyConstraintErrorMessage(string constraintMessage)
        {
            if (constraintMessage.Contains("MaDanhMuc"))
                return "Không thể xóa danh mục này vì còn món ăn đang sử dụng.";
            
            if (constraintMessage.Contains("MaBan"))
                return "Không thể thực hiện thao tác vì bàn này đang được sử dụng.";
            
            if (constraintMessage.Contains("MaKhachHang"))
                return "Không thể xóa khách hàng này vì còn đơn hàng hoặc đặt bàn liên quan.";
            
            if (constraintMessage.Contains("MaNV"))
                return "Không thể xóa nhân viên này vì còn hóa đơn liên quan.";
            
            if (constraintMessage.Contains("MaMon"))
                return "Không thể xóa món ăn này vì còn trong hóa đơn.";

            return "Không thể thực hiện thao tác do ràng buộc dữ liệu. Vui lòng kiểm tra lại các liên kết dữ liệu.";
        }

        private static string GetCheckConstraintErrorMessage(string constraintMessage)
        {
            if (constraintMessage.Contains("Gia") || constraintMessage.Contains("price"))
                return "Giá phải là số dương và trong phạm vi cho phép.";
            
            if (constraintMessage.Contains("SoLuong") || constraintMessage.Contains("quantity"))
                return "Số lượng phải là số không âm và trong phạm vi cho phép.";
            
            if (constraintMessage.Contains("TrangThai") || constraintMessage.Contains("status"))
                return "Trạng thái không hợp lệ. Vui lòng chọn trạng thái đúng.";

            return "Dữ liệu không thỏa mãn các ràng buộc kiểm tra. Vui lòng kiểm tra lại giá trị nhập vào.";
        }
    }

    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public string ErrorCode { get; set; } = string.Empty;
        public string TraceId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public Dictionary<string, string[]>? ValidationErrors { get; set; }
    }

    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
        public ValidationException(string message, Exception innerException) : base(message, innerException) { }
    }
}