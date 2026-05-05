using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using System.Security.Cryptography;
using System.Text;

namespace RestaurantManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly RestaurantDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(RestaurantDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AuthResult> LoginAsync(string username, string password)
        {
            try
            {
                // Find user by username
                var user = await _context.TaiKhoans
                    .Include(t => t.NhanVien)
                    .FirstOrDefaultAsync(t => t.Username == username);

                if (user == null)
                {
                    return new AuthResult
                    {
                        Success = false,
                        Message = "Tên đăng nhập không tồn tại"
                    };
                }

                // Check if account is active
                if (user.TrangThai != "Hoạt động")
                {
                    return new AuthResult
                    {
                        Success = false,
                        Message = "Tài khoản đã bị khóa"
                    };
                }

                // Verify password
                if (!VerifyPassword(password, user.Password))
                {
                    return new AuthResult
                    {
                        Success = false,
                        Message = "Mật khẩu không chính xác"
                    };
                }

                // Create session
                var session = _httpContextAccessor.HttpContext?.Session;
                if (session != null)
                {
                    session.SetString("UserId", user.Id.ToString());
                    session.SetString("Username", user.Username);
                    session.SetString("Role", user.Role);
                    
                    if (user.NhanVien != null)
                    {
                        session.SetString("EmployeeId", user.NhanVien.MaNV.ToString());
                        session.SetString("EmployeeName", user.NhanVien.TenNV);
                    }
                }

                return new AuthResult
                {
                    Success = true,
                    Message = "Đăng nhập thành công",
                    User = user,
                    Employee = user.NhanVien
                };
            }
            catch (Exception ex)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Lỗi hệ thống: " + ex.Message
                };
            }
        }

        public async Task<bool> RegisterAsync(string username, string password, string role)
        {
            try
            {
                // Check if username already exists
                var existingUser = await _context.TaiKhoans
                    .FirstOrDefaultAsync(t => t.Username == username);

                if (existingUser != null)
                {
                    return false;
                }

                // Create new user
                var newUser = new TaiKhoan
                {
                    Username = username,
                    Password = HashPassword(password),
                    Role = role,
                    TrangThai = "Hoạt động"
                };

                _context.TaiKhoans.Add(newUser);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task LogoutAsync()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.Clear();
            }
            await Task.CompletedTask;
        }

        public async Task<bool> ValidateSessionAsync(string sessionId)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null)
            {
                return false;
            }

            var userId = session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return false;
            }

            // Check if user still exists and is active
            var user = await _context.TaiKhoans
                .FirstOrDefaultAsync(t => t.Id.ToString() == userId && t.TrangThai == "Hoạt động");

            return user != null;
        }

        public string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            var hashedInput = HashPassword(password);
            return hashedInput == hashedPassword;
        }
    }
}