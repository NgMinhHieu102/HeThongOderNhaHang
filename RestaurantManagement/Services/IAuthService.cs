using RestaurantManagement.Models;

namespace RestaurantManagement.Services
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(string username, string password);
        Task<bool> RegisterAsync(string username, string password, string role);
        Task LogoutAsync();
        Task<bool> ValidateSessionAsync(string sessionId);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public TaiKhoan? User { get; set; }
        public NhanVien? Employee { get; set; }
    }
}