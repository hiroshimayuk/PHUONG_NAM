using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;

namespace PhuongNamCRM.API.Controllers;

/// <summary>
/// Quản lý quy tắc hoa hồng theo loại BĐS — chỉ GiamDoc.
/// </summary>
[ApiController]
[Route("api/v1/commission-rules")]
[Authorize(Roles = "GiamDoc")]
public class CommissionRulesController(ICommissionRuleRepository repo) : ControllerBase
{
    private static CommissionRuleDto ToDto(CommissionRule r) => new(
        r.RuleId,
        r.PropertyTypeId,
        r.PropertyType?.TypeName,
        r.RuleName,
        r.Rate,
        $"{r.Rate * 100:F2}%",
        r.Description,
        r.IsActive,
        r.UpdatedAt
    );

    // ── GET /api/v1/commission-rules ─────────────────────────────────────────
    /// <summary>Danh sách tất cả quy tắc hoa hồng.</summary>
    [HttpGet]
    [Authorize(Roles = "GiamDoc,QuanLy")]   // QuanLy được xem, không được sửa
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var rules = await repo.GetAllAsync(ct);
        return Ok(ApiResponse.Ok(rules.Select(ToDto)));
    }

    // ── GET /api/v1/commission-rules/{id} ────────────────────────────────────
    [HttpGet("{id:int}")]
    [Authorize(Roles = "GiamDoc,QuanLy")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var rule = await repo.GetByIdAsync(id, ct);
        return rule is null
            ? NotFound(ApiResponse.Fail("Không tìm thấy quy tắc hoa hồng."))
            : Ok(ApiResponse.Ok(ToDto(rule)));
    }

    // ── POST /api/v1/commission-rules ────────────────────────────────────────
    /// <summary>Tạo quy tắc mới. PropertyTypeId = null → default rate.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCommissionRuleDto dto, CancellationToken ct)
    {
        if (dto.Rate <= 0 || dto.Rate > 1)
            return BadRequest(ApiResponse.Fail("Tỷ lệ hoa hồng phải từ 0.001 đến 1.0 (ví dụ: 0.02 = 2%)."));

        if (string.IsNullOrWhiteSpace(dto.RuleName))
            return BadRequest(ApiResponse.Fail("Tên quy tắc không được để trống."));

        var rule = new CommissionRule
        {
            PropertyTypeId = dto.PropertyTypeId,
            RuleName = dto.RuleName.Trim(),
            Rate = dto.Rate,
            Description = dto.Description?.Trim(),
            IsActive = true,
        };

        var created = await repo.CreateAsync(rule, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.RuleId },
            ApiResponse.Ok(ToDto(created), "Tạo quy tắc hoa hồng thành công."));
    }

    // ── PUT /api/v1/commission-rules/{id} ────────────────────────────────────
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCommissionRuleDto dto, CancellationToken ct)
    {
        if (dto.Rate <= 0 || dto.Rate > 1)
            return BadRequest(ApiResponse.Fail("Tỷ lệ hoa hồng phải từ 0.001 đến 1.0."));

        var existing = await repo.GetByIdAsync(id, ct);
        if (existing is null) return NotFound(ApiResponse.Fail("Không tìm thấy quy tắc."));

        existing.RuleName = dto.RuleName.Trim();
        existing.Rate = dto.Rate;
        existing.Description = dto.Description?.Trim();

        await repo.UpdateAsync(existing, ct);
        return Ok(ApiResponse.OkMsg("Cập nhật quy tắc hoa hồng thành công."));
    }

    // ── PATCH /api/v1/commission-rules/{id}/toggle ───────────────────────────
    [HttpPatch("{id:int}/toggle")]
    public async Task<IActionResult> Toggle(int id, [FromBody] bool isActive, CancellationToken ct)
    {
        var ok = await repo.ToggleActiveAsync(id, isActive, ct);
        return ok
            ? Ok(ApiResponse.OkMsg(isActive ? "Quy tắc đã được kích hoạt." : "Quy tắc đã bị tắt."))
            : NotFound(ApiResponse.Fail("Không tìm thấy quy tắc."));
    }
}
