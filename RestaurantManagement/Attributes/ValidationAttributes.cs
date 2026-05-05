using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace RestaurantManagement.Attributes
{
    /// <summary>
    /// Validates that a phone number follows Vietnamese phone number format
    /// </summary>
    public class VietnamesePhoneAttribute : ValidationAttribute
    {
        private static readonly Regex PhoneRegex = new Regex(@"^(0[3|5|7|8|9])+([0-9]{8})$", RegexOptions.Compiled);

        public override bool IsValid(object? value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return false;

            return PhoneRegex.IsMatch(value.ToString()!);
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải là số điện thoại Việt Nam hợp lệ (10 số, bắt đầu bằng 03, 05, 07, 08, 09)";
        }
    }

    /// <summary>
    /// Validates that a phone number follows Vietnamese phone number format
    /// Removes spaces and formatting characters before validation
    /// Requirements: 4.1, 4.2, 4.4, 4.5
    /// </summary>
    public class VietnamesePhoneNumberAttribute : ValidationAttribute
    {
        private static readonly Regex PhoneRegex = new Regex(@"^0[35789]\d{8}$", RegexOptions.Compiled);
        private static readonly Regex FormattingCharsRegex = new Regex(@"[\s\-\(\)\.]", RegexOptions.Compiled);

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                // Let Required attribute handle null/empty validation
                return ValidationResult.Success;
            }

            // Remove spaces and formatting characters before validation
            string cleanedPhone = FormattingCharsRegex.Replace(value.ToString()!, "");

            // Validate 10-digit format starting with 0 and valid prefixes (03, 05, 07, 08, 09)
            if (PhoneRegex.IsMatch(cleanedPhone))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Số điện thoại không đúng định dạng Việt Nam");
        }
    }

    /// <summary>
    /// Validates that a status value is within allowed values
    /// </summary>
    public class AllowedStatusAttribute : ValidationAttribute
    {
        private readonly string[] _allowedValues;

        public AllowedStatusAttribute(params string[] allowedValues)
        {
            _allowedValues = allowedValues;
        }

        public override bool IsValid(object? value)
        {
            if (value == null)
                return true; // Let Required attribute handle null validation

            return _allowedValues.Contains(value.ToString());
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải là một trong các giá trị: {string.Join(", ", _allowedValues)}";
        }
    }

    /// <summary>
    /// Validates that a role value is within allowed roles
    /// </summary>
    public class AllowedRoleAttribute : ValidationAttribute
    {
        private static readonly string[] AllowedRoles = { "Admin", "NhanVien" };

        public override bool IsValid(object? value)
        {
            if (value == null)
                return false;

            return AllowedRoles.Contains(value.ToString());
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải là một trong các vai trò: {string.Join(", ", AllowedRoles)}";
        }
    }

    /// <summary>
    /// Validates that a date is not in the future (for creation dates)
    /// </summary>
    public class NotFutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime dateTime)
            {
                return dateTime <= DateTime.Now;
            }
            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} không được là ngày trong tương lai";
        }
    }

    /// <summary>
    /// Validates that a reservation date is not in the past
    /// </summary>
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime dateTime)
            {
                return dateTime >= DateTime.Today;
            }
            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} không được là ngày trong quá khứ";
        }
    }

    /// <summary>
    /// Validates that a positive integer is greater than zero
    /// </summary>
    public class PositiveIntegerAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is int intValue)
            {
                return intValue > 0;
            }
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải là số nguyên dương lớn hơn 0";
        }
    }

    /// <summary>
    /// Validates that a decimal value is non-negative
    /// </summary>
    public class NonNegativeDecimalAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is decimal decimalValue)
            {
                return decimalValue >= 0;
            }
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải lớn hơn hoặc bằng 0";
        }
    }

    /// <summary>
    /// Validates that a string contains only letters and spaces (for names)
    /// </summary>
    public class NameFormatAttribute : ValidationAttribute
    {
        private static readonly Regex NameRegex = new Regex(@"^[a-zA-ZÀ-ỹ\s]+$", RegexOptions.Compiled);

        public override bool IsValid(object? value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return true; // Let Required attribute handle empty validation

            return NameRegex.IsMatch(value.ToString()!.Trim());
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} chỉ được chứa chữ cái và khoảng trắng";
        }
    }

    /// <summary>
    /// Validates that a price is within reasonable business range
    /// </summary>
    public class BusinessPriceRangeAttribute : ValidationAttribute
    {
        private readonly decimal _minPrice;
        private readonly decimal _maxPrice;

        public BusinessPriceRangeAttribute(double minPrice = 0, double maxPrice = 999999999.99)
        {
            _minPrice = (decimal)minPrice;
            _maxPrice = (decimal)maxPrice;
        }

        public override bool IsValid(object? value)
        {
            if (value is decimal decimalValue)
            {
                return decimalValue >= _minPrice && decimalValue <= _maxPrice;
            }
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải từ {_minPrice:N0} đến {_maxPrice:N0} VNĐ";
        }
    }

    /// <summary>
    /// Validates that a quantity is within reasonable business range
    /// </summary>
    public class BusinessQuantityRangeAttribute : ValidationAttribute
    {
        private readonly int _minQuantity;
        private readonly int _maxQuantity;

        public BusinessQuantityRangeAttribute(int minQuantity = 0, int maxQuantity = 9999)
        {
            _minQuantity = minQuantity;
            _maxQuantity = maxQuantity;
        }

        public override bool IsValid(object? value)
        {
            if (value is int intValue)
            {
                return intValue >= _minQuantity && intValue <= _maxQuantity;
            }
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải từ {_minQuantity} đến {_maxQuantity}";
        }
    }

    /// <summary>
    /// Validates that a string doesn't contain potentially harmful characters
    /// </summary>
    public class SafeStringAttribute : ValidationAttribute
    {
        private static readonly Regex UnsafeCharsRegex = new Regex(@"[<>""'%;()&+]", RegexOptions.Compiled);

        public override bool IsValid(object? value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return true; // Let Required attribute handle empty validation

            return !UnsafeCharsRegex.IsMatch(value.ToString()!);
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} không được chứa các ký tự đặc biệt không an toàn";
        }
    }

    /// <summary>
    /// Validates that a reservation time is within business hours
    /// </summary>
    public class BusinessHoursAttribute : ValidationAttribute
    {
        private readonly int _openHour;
        private readonly int _closeHour;

        public BusinessHoursAttribute(int openHour = 10, int closeHour = 22)
        {
            _openHour = openHour;
            _closeHour = closeHour;
        }

        public override bool IsValid(object? value)
        {
            if (value is DateTime dateTime)
            {
                var hour = dateTime.Hour;
                return hour >= _openHour && hour < _closeHour;
            }
            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải trong giờ hoạt động ({_openHour:00}:00 - {_closeHour:00}:00)";
        }
    }

    /// <summary>
    /// Validates that a table capacity is reasonable
    /// </summary>
    public class TableCapacityAttribute : ValidationAttribute
    {
        private readonly int _minCapacity;
        private readonly int _maxCapacity;

        public TableCapacityAttribute(int minCapacity = 1, int maxCapacity = 20)
        {
            _minCapacity = minCapacity;
            _maxCapacity = maxCapacity;
        }

        public override bool IsValid(object? value)
        {
            if (value is int intValue)
            {
                return intValue >= _minCapacity && intValue <= _maxCapacity;
            }
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} phải từ {_minCapacity} đến {_maxCapacity} người";
        }
    }
}