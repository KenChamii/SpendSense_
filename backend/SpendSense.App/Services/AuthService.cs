using SpendSense.App.DTOs.Auth;
using SpendSense.App.Helpers;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;

namespace SpendSense.App.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly JwtHelper _jwt;

    public AuthService(IUserRepository userRepo, JwtHelper jwt)
    {
        _userRepo = userRepo;
        _jwt = jwt;
    }

    public async Task<string?> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepo.GetByEmailAsync(request.Email) != null)
            return null;

        var user = await _userRepo.CreateAsync(new User
        {
            Email = request.Email,
            Name = request.Name,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password)
        });

        return _jwt.GenerateToken(user);
    }

    public async Task<string?> LoginAsync(LoginRequest request)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            return null;

        return _jwt.GenerateToken(user);
    }
}