using SpendSense.App.DTOs.Auth;

namespace SpendSense.App.Interfaces;

public interface IAuthService
{
    Task<string?> RegisterAsync(RegisterRequest request);
    Task<string?> LoginAsync(LoginRequest request);
}