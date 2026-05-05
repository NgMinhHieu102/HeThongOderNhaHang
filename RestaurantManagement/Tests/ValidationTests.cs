using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Models;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Tests
{
    /// <summary>
    /// Simple validation tests to demonstrate the new validation system
    /// </summary>
    public class ValidationTests
    {
        /// <summary>
        /// Test that validates MonAn model with comprehensive validation attributes
        /// </summary>
        public static void TestMonAnValidation()
        {
            Console.WriteLine("=== Testing MonAn Validation ===");

            // Test valid MonAn
            var validMonAn = new MonAn
            {
                TenMon = "Lẩu Thái",
                Gia = 150000,
                MaDanhMuc = 1
            };

            var validationResults = ValidateModel(validMonAn);
            Console.WriteLine($"Valid MonAn - Validation Results: {validationResults.Count} errors");

            // Test invalid MonAn - negative price
            var invalidMonAn = new MonAn
            {
                TenMon = "", // Empty name
                Gia = -50000, // Negative price
                MaDanhMuc = 0 // Invalid category
            };

            validationResults = ValidateModel(invalidMonAn);
            Console.WriteLine($"Invalid MonAn - Validation Results: {validationResults.Count} errors");
            foreach (var result in validationResults)
            {
                Console.WriteLine($"  - {result.ErrorMessage}");
            }
        }

        /// <summary>
        /// Test that validates KhachHang model with phone number validation
        /// </summary>
        public static void TestKhachHangValidation()
        {
            Console.WriteLine("\n=== Testing KhachHang Validation ===");

            // Test valid KhachHang
            var validKhachHang = new KhachHang
            {
                TenKhachHang = "Nguyễn Văn A",
                SoDienThoai = "0987654321",
                Email = "test@example.com"
            };

            var validationResults = ValidateModel(validKhachHang);
            Console.WriteLine($"Valid KhachHang - Validation Results: {validationResults.Count} errors");

            // Test invalid KhachHang - invalid phone
            var invalidKhachHang = new KhachHang
            {
                TenKhachHang = "123", // Invalid name format
                SoDienThoai = "123456", // Invalid phone format
                Email = "invalid-email" // Invalid email format
            };

            validationResults = ValidateModel(invalidKhachHang);
            Console.WriteLine($"Invalid KhachHang - Validation Results: {validationResults.Count} errors");
            foreach (var result in validationResults)
            {
                Console.WriteLine($"  - {result.ErrorMessage}");
            }
        }

        /// <summary>
        /// Test that validates TaiKhoan model with role validation
        /// </summary>
        public static void TestTaiKhoanValidation()
        {
            Console.WriteLine("\n=== Testing TaiKhoan Validation ===");

            // Test valid TaiKhoan
            var validTaiKhoan = new TaiKhoan
            {
                Username = "admin123",
                Password = "password123",
                Role = "Admin"
            };

            var validationResults = ValidateModel(validTaiKhoan);
            Console.WriteLine($"Valid TaiKhoan - Validation Results: {validationResults.Count} errors");

            // Test invalid TaiKhoan - invalid role
            var invalidTaiKhoan = new TaiKhoan
            {
                Username = "ab", // Too short
                Password = "123", // Too short
                Role = "InvalidRole" // Invalid role
            };

            validationResults = ValidateModel(invalidTaiKhoan);
            Console.WriteLine($"Invalid TaiKhoan - Validation Results: {validationResults.Count} errors");
            foreach (var result in validationResults)
            {
                Console.WriteLine($"  - {result.ErrorMessage}");
            }
        }

        /// <summary>
        /// Test that validates ChiTietHoaDon model with quantity validation
        /// </summary>
        public static void TestChiTietHoaDonValidation()
        {
            Console.WriteLine("\n=== Testing ChiTietHoaDon Validation ===");

            // Test valid ChiTietHoaDon
            var validChiTiet = new ChiTietHoaDon
            {
                MaHoaDon = 1,
                MaMon = 1,
                SoLuong = 2,
                DonGia = 150000
            };

            var validationResults = ValidateModel(validChiTiet);
            Console.WriteLine($"Valid ChiTietHoaDon - Validation Results: {validationResults.Count} errors");

            // Test invalid ChiTietHoaDon - zero quantity
            var invalidChiTiet = new ChiTietHoaDon
            {
                MaHoaDon = 0, // Invalid
                MaMon = 0, // Invalid
                SoLuong = 0, // Invalid - must be positive
                DonGia = -1000 // Invalid - negative price
            };

            validationResults = ValidateModel(invalidChiTiet);
            Console.WriteLine($"Invalid ChiTietHoaDon - Validation Results: {validationResults.Count} errors");
            foreach (var result in validationResults)
            {
                Console.WriteLine($"  - {result.ErrorMessage}");
            }
        }

        /// <summary>
        /// Helper method to validate a model using DataAnnotations
        /// </summary>
        private static List<ValidationResult> ValidateModel(object model)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(model);
            Validator.TryValidateObject(model, validationContext, validationResults, true);
            return validationResults;
        }

        /// <summary>
        /// Run all validation tests
        /// </summary>
        public static void RunAllTests()
        {
            Console.WriteLine("Running Validation Tests...\n");
            
            TestMonAnValidation();
            TestKhachHangValidation();
            TestTaiKhoanValidation();
            TestChiTietHoaDonValidation();
            
            Console.WriteLine("\n=== Validation Tests Completed ===");
        }
    }
}