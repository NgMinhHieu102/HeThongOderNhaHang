using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Helpers;
using RestaurantManagement.Middleware;

namespace RestaurantManagement.Controllers
{
    /// <summary>
    /// Base controller with common validation and error handling functionality
    /// </summary>
    public abstract class BaseController : Controller
    {
        protected readonly IValidationService _validationService;

        protected BaseController(IValidationService validationService)
        {
            _validationService = validationService;
        }

        /// <summary>
        /// Validates a model and adds errors to ModelState
        /// </summary>
        protected async Task<bool> ValidateModelAsync<T>(T model) where T : class
        {
            var validationResult = await _validationService.ValidateAsync(model);
            
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
            }

            return validationResult.IsValid;
        }

        /// <summary>
        /// Sets a success message to be displayed to the user
        /// </summary>
        protected void SetSuccessMessage(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        /// <summary>
        /// Sets an error message to be displayed to the user
        /// </summary>
        protected void SetErrorMessage(string message)
        {
            TempData["ErrorMessage"] = message;
        }

        /// <summary>
        /// Sets a warning message to be displayed to the user
        /// </summary>
        protected void SetWarningMessage(string message)
        {
            TempData["WarningMessage"] = message;
        }

        /// <summary>
        /// Sets an info message to be displayed to the user
        /// </summary>
        protected void SetInfoMessage(string message)
        {
            TempData["InfoMessage"] = message;
        }

        /// <summary>
        /// Returns a JSON result with validation errors
        /// </summary>
        protected JsonResult ValidationErrorJson(string message = "Dữ liệu không hợp lệ")
        {
            var errors = ValidationHelper.GetValidationErrors(ModelState);
            return Json(new
            {
                success = false,
                message = message,
                errors = errors
            });
        }

        /// <summary>
        /// Returns a JSON result for success
        /// </summary>
        protected JsonResult SuccessJson(string message, object? data = null)
        {
            return Json(new
            {
                success = true,
                message = message,
                data = data
            });
        }

        /// <summary>
        /// Returns a JSON result for errors
        /// </summary>
        protected JsonResult ErrorJson(string message, object? data = null)
        {
            return Json(new
            {
                success = false,
                message = message,
                data = data
            });
        }

        /// <summary>
        /// Handles exceptions and returns appropriate response
        /// </summary>
        protected IActionResult HandleException(Exception ex, string defaultMessage = "Đã xảy ra lỗi không mong muốn")
        {
            // Log the exception (you might want to inject ILogger here)
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return ErrorJson(GetUserFriendlyErrorMessage(ex, defaultMessage));
            }

            SetErrorMessage(GetUserFriendlyErrorMessage(ex, defaultMessage));
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Gets user-friendly error message based on exception type
        /// </summary>
        private string GetUserFriendlyErrorMessage(Exception ex, string defaultMessage)
        {
            return ex switch
            {
                ValidationException => ex.Message,
                ArgumentException => "Dữ liệu đầu vào không hợp lệ",
                InvalidOperationException => "Thao tác không được phép thực hiện",
                UnauthorizedAccessException => "Bạn không có quyền thực hiện thao tác này",
                KeyNotFoundException => "Không tìm thấy dữ liệu yêu cầu",
                _ => defaultMessage
            };
        }

        /// <summary>
        /// Validates required fields and adds errors to ModelState
        /// </summary>
        protected void ValidateRequiredFields(Dictionary<string, object?> fields)
        {
            ValidationHelper.ValidateRequiredFields(ModelState, fields);
        }

        /// <summary>
        /// Checks if the current request is an AJAX request
        /// </summary>
        protected bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                   Request.Headers["Content-Type"].ToString().Contains("application/json");
        }

        /// <summary>
        /// Returns appropriate response based on request type (AJAX or regular)
        /// </summary>
        protected IActionResult ResponseBasedOnRequestType(
            Func<IActionResult> ajaxResponse, 
            Func<IActionResult> regularResponse)
        {
            return IsAjaxRequest() ? ajaxResponse() : regularResponse();
        }
    }
}