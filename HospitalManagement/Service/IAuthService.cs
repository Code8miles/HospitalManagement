// Service/IAuthService.cs
using HospitalManagement.DTOs;

namespace HospitalManagement.Service {
    public interface IAuthService {
        Task<(bool Success, string Error)> RegisterAsync(RegisterDto dto, string confirmCallbackUrl);
        Task<(bool Success, string Error)> LoginAsync(LoginDto dto);
        
        Task<(bool Success, string Error, string? UserEmail)> ConfirmEmailAsync(string userId, string token);
        Task<(bool Success, string Error)> ResendConfirmationAsync(string email, string callbackUrl);
        Task<(bool Success, string Error)> ForgotPasswordAsync(string email, string resetCallbackUrl);
        Task<(bool Success, string Error)> ResetPasswordAsync(ResetPasswordDto dto);
        Task LogoutAsync();
        }
    }