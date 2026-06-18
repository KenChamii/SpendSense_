using Microsoft.AspNetCore.Mvc;
using SpendSense.App.DTOs.Auth;
using SpendSense.App.Interfaces;

namespace SpendSense.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var token = await _auth.RegisterAsync(request);
        if (token == null)
            return Conflict(new { message = "An account with this email already exists." });
        return Ok(new { token });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var token = await _auth.LoginAsync(request);
        if (token == null)
            return Unauthorized(new { message = "Invalid email or password." });
        return Ok(new { token });
    }
}