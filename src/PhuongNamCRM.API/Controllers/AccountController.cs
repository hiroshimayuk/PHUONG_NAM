using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using System.Security.Claims;

namespace PhuongNamCRM.API.Controllers;

/// <summary>
/// Quản lý tài khoản cá nhân: xem profile, cập nhật thông tin, đổi mật khẩu.
/// </summary>
[ApiController]
[Route("api/v1/account")]
[Authorize]
public class AccountController(
    IUserRepository userRepo,
    IPasswordHasher hasher) : ControllerBase
{
    private int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    // ── GET /api/v1/account/profile ──────────────────────────────────────────
    /// <summary>Lấy thông tin tài khoản của user đang đăng nhập.</summary>
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var user = await userRepo.GetByIdAsync(CurrentUserId, ct);
        if (user is null) return NotFound(ApiResponse.Fail("Không tìm thấy tài khoản."));

        var dto = new UserProfileDto(
            user.UserId,
            user.FullName,
            user.Email,
            user.PhoneNumber,
            user.AvatarUrl,
            user.Role.RoleName,
            user.CreatedAt,
            user.UpdatedAt
        );

        return Ok(ApiResponse.Ok(dto));
    }

    // ── PATCH /api/v1/account/profile ────────────────────────────────────────
    /// <summary>Cập nhật tên, số điện thoại, avatar URL.</summary>
    [HttpPatch("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return BadRequest(ApiResponse.Fail("Họ tên không được để trống."));

        var ok = await userRepo.UpdateProfileAsync(
            CurrentUserId, dto.FullName.Trim(), dto.PhoneNumber?.Trim(), dto.AvatarUrl?.Trim(), ct);

        return ok
            ? Ok(ApiResponse.OkMsg("Cập nhật thông tin thành công."))
            : NotFound(ApiResponse.Fail("Không tìm thấy tài khoản."));
    }

    // ── POST /api/v1/account/change-password ─────────────────────────────────
    /// <summary>Đổi mật khẩu — xác thực mật khẩu hiện tại trước khi đổi.</summary>
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto, CancellationToken ct)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
            string.IsNullOrWhiteSpace(dto.NewPassword))
            return BadRequest(ApiResponse.Fail("Mật khẩu không hợp lệ."));

        if (dto.NewPassword != dto.ConfirmPassword)
            return BadRequest(ApiResponse.Fail("Mật khẩu mới và xác nhận không khớp."));

        if (dto.NewPassword.Length < 6)
            return BadRequest(ApiResponse.Fail("Mật khẩu mới phải ít nhất 6 ký tự."));

        // Lấy user và verify mật khẩu hiện tại
        var user = await userRepo.GetByIdAsync(CurrentUserId, ct);
        if (user is null) return NotFound(ApiResponse.Fail("Không tìm thấy tài khoản."));

        if (!hasher.Verify(dto.CurrentPassword, user.PasswordHash))
            return BadRequest(ApiResponse.Fail("Mật khẩu hiện tại không đúng."));

        if (dto.NewPassword == dto.CurrentPassword)
            return BadRequest(ApiResponse.Fail("Mật khẩu mới phải khác mật khẩu cũ."));

        // Hash và lưu mật khẩu mới — RefreshToken bị invalidate tự động trong repo
        var newHash = hasher.Hash(dto.NewPassword);
        await userRepo.ChangePasswordAsync(CurrentUserId, newHash, ct);

        return Ok(ApiResponse.OkMsg("Đổi mật khẩu thành công. Vui lòng đăng nhập lại."));
    }
}
