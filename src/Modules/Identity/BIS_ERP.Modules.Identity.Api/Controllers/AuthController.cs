using BIS_ERP.Modules.Identity.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Identity.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public AuthController(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var (succeeded, userId) = await _identityService.RegisterUserAsync(request.Email, request.Password, request.FullName);
        if (!succeeded) return BadRequest("Registration failed");

        return Ok(new { UserId = userId });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var (succeeded, token, refreshToken) = await _identityService.LoginAsync(request.Email, request.Password);
        if (!succeeded) return Unauthorized("Invalid credentials");

        return Ok(new { Token = token, RefreshToken = refreshToken });
    }

    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { Message = "Identity Module API is working!" });
    }
}

public record RegisterRequest(string Email, string Password, string FullName);
public record LoginRequest(string Email, string Password);
