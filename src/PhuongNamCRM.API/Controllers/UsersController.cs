using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using System.Security.Claims;

namespace PhuongNamCRM.API.Controllers;

/// <summary>
/// Quản lý tài khoản nhân viên — chỉ GiamDoc và QuanLy có quyền truy cập.
/// </summary>
[ApiController]
[Route("api/v1/users")]
[Authorize(Roles = "GiamDoc,QuanLy")]
public class UsersController(
    IUserRepository userRepo,
    IPasswordHasher hasher) : ControllerBase
{
    private int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    // ── GET /api/v1/users ────────────────────────────────────────────────────
    /// <summary>Danh sách tất cả nhân viên (bao gồm cả tài khoản bị khóa).</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var users = await userRepo.GetAllAsync(ct);
        var dtos = users.Select(u => new UserListItemDto(
            u.UserId, u.FullName, u.Email, u.PhoneNumber, u.AvatarUrl,
            u.Role.RoleName, u.RoleId, u.IsActive, u.CreatedAt, u.UpdatedAt));
        return Ok(ApiResponse.Ok(dtos));
    }

    // ── GET /api/v1/users/{id} ───────────────────────────────────────────────
    /// <summary>Chi tiết một nhân viên.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        // Dùng EF trực tiếp qua GetAllAsync vì GetByIdAsync filter IsActive
        var users = await userRepo.GetAllAsync(ct);
        var user = users.FirstOrDefault(u => u.UserId == id);
        if (user is null) return NotFound(ApiResponse.Fail("Không tìm thấy nhân viên."));

        var dto = new UserListItemDto(
            user.UserId, user.FullName, user.Email, user.PhoneNumber, user.AvatarUrl,
            user.Role.RoleName, user.RoleId, user.IsActive, user.CreatedAt, user.UpdatedAt);
        return Ok(ApiResponse.Ok(dto));
    }

    // ── POST /api/v1/users ───────────────────────────────────────────────────
    /// <summary>Tạo tài khoản nhân viên mới.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest(ApiResponse.Fail("Họ tên và email không được để trống."));

        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
            return BadRequest(ApiResponse.Fail("Mật khẩu phải ít nhất 6 ký tự."));

        if (await userRepo.EmailExistsAsync(dto.Email.Trim(), ct: ct))
            return Conflict(ApiResponse.Fail($"Email '{dto.Email}' đã được sử dụng."));

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            PasswordHash = hasher.Hash(dto.Password),
            RoleId = dto.RoleId,
            PhoneNumber = dto.PhoneNumber?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var newId = await userRepo.CreateAsync(user, ct);
        return CreatedAtAction(nameof(GetById), new { id = newId },
            ApiResponse.Ok(new { userId = newId }, "Tạo tài khoản thành công."));
    }

    // ── PUT /api/v1/users/{id} ───────────────────────────────────────────────
    /// <summary>Cập nhật thông tin nhân viên (admin).</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AdminUpdateUserDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest(ApiResponse.Fail("Họ tên và email không được để trống."));

        if (await userRepo.EmailExistsAsync(dto.Email.Trim(), excludeUserId: id, ct: ct))
            return Conflict(ApiResponse.Fail($"Email '{dto.Email}' đã được sử dụng bởi tài khoản khác."));

        var ok = await userRepo.AdminUpdateAsync(
            id, dto.FullName.Trim(), dto.Email.Trim().ToLowerInvariant(),
            dto.RoleId, dto.PhoneNumber?.Trim(), ct);

        return ok
            ? Ok(ApiResponse.OkMsg("Cập nhật thông tin thành công."))
            : NotFound(ApiResponse.Fail("Không tìm thấy nhân viên."));
    }

    // ── PATCH /api/v1/users/{id}/toggle-active ───────────────────────────────
    /// <summary>Kích hoạt hoặc khóa tài khoản nhân viên.</summary>
    [HttpPatch("{id:int}/toggle-active")]
    public async Task<IActionResult> ToggleActive(int id, [FromBody] bool isActive, CancellationToken ct)
    {
        // Không cho tự khóa chính mình
        if (id == CurrentUserId)
            return BadRequest(ApiResponse.Fail("Không thể tự khóa tài khoản của chính mình."));

        var ok = await userRepo.ToggleActiveAsync(id, isActive, ct);

        return ok
            ? Ok(ApiResponse.OkMsg(isActive ? "Tài khoản đã được kích hoạt." : "Tài khoản đã bị khóa."))
            : NotFound(ApiResponse.Fail("Không tìm thấy nhân viên."));
    }

    // ── POST /api/v1/users/{id}/reset-password ───────────────────────────────
    /// <summary>Admin đặt lại mật khẩu cho nhân viên (không cần biết mật khẩu cũ).</summary>
    [HttpPost("{id:int}/reset-password")]
    [Authorize(Roles = "GiamDoc")] // Chỉ GiamDoc mới được reset mật khẩu người khác
    public async Task<IActionResult> ResetPassword(int id, [FromBody] AdminResetPasswordDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 6)
            return BadRequest(ApiResponse.Fail("Mật khẩu mới phải ít nhất 6 ký tự."));

        var newHash = hasher.Hash(dto.NewPassword);
        var ok = await userRepo.AdminResetPasswordAsync(id, newHash, ct);

        return ok
            ? Ok(ApiResponse.OkMsg("Đặt lại mật khẩu thành công. Nhân viên cần đăng nhập lại."))
            : NotFound(ApiResponse.Fail("Không tìm thấy nhân viên."));
    }
}
