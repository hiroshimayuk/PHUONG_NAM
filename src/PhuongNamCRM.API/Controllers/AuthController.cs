using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        var result = await authService.LoginAsync(dto.Email, dto.Password, ct);
        if (!result.Success)
            return Unauthorized(ApiResponse.Fail(result.ErrorMessage ?? "Đăng nhập thất bại."));

        return Ok(ApiResponse.Ok(new
        {
            result.AccessToken,
            result.RefreshToken,
            result.ExpiresIn,
            result.User
        }));
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto, CancellationToken ct)
    {
        var result = await authService.RefreshTokenAsync(dto.RefreshToken, ct);
        if (!result.Success)
            return Unauthorized(ApiResponse.Fail(result.ErrorMessage ?? "Token không hợp lệ."));

        return Ok(ApiResponse.Ok(new { result.AccessToken, result.ExpiresIn }));
    }

    [HttpPost("logout")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        await authService.LogoutAsync(userId, ct);
        return Ok(ApiResponse.OkMsg("Đăng xuất thành công."));
    }

    [HttpGet("me")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public IActionResult Me()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        return Ok(ApiResponse.Ok(new { userId, email, role }));
    }
}
