using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Enums;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/properties")]
[Authorize]
public class PropertiesController(IPropertyRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PropertyFilter filter, CancellationToken ct)
    {
        var (items, total) = await repo.GetPagedAsync(filter, ct);
        var dtos = items.Select(MapToListDto);
        var totalPages = (int)Math.Ceiling((double)total / filter.PageSize);

        return Ok(ApiResponse.Ok(new PagedResultDto<PropertyListItemDto>(dtos, total, filter.Page, filter.PageSize, totalPages)));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var prop = await repo.GetByIdWithHistoryAsync(id, ct);
        if (prop is null) return NotFound(ApiResponse.Fail("Không tìm thấy bất động sản."));

        return Ok(ApiResponse.Ok(MapToDetailDto(prop)));
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "GiamDoc,QuanLy")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdatePropertyStatusDto dto, CancellationToken ct)
    {
        if (!Enum.TryParse<SaleStatus>(dto.NewStatus, true, out var newStatus))
            return BadRequest(ApiResponse.Fail($"Trạng thái '{dto.NewStatus}' không hợp lệ."));

        var prop = await repo.GetByIdAsync(id, ct);
        if (prop is null) return NotFound(ApiResponse.Fail("Không tìm thấy bất động sản."));

        // State machine validation
        var valid = (prop.SaleStatus, newStatus) switch
        {
            (SaleStatus.Available, SaleStatus.Reserved) => true,
            (SaleStatus.Available, SaleStatus.Locked) => true,
            (SaleStatus.Reserved, SaleStatus.Deposited) => true,
            (SaleStatus.Reserved, SaleStatus.Available) => true,
            (SaleStatus.Deposited, SaleStatus.Sold) => true,
            (SaleStatus.Locked, SaleStatus.Available) => true,
            _ => false
        };

        if (!valid)
            return BadRequest(ApiResponse.Fail($"Không thể chuyển từ {prop.SaleStatus} sang {newStatus}."));

        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        await repo.UpdateStatusAsync(id, newStatus, userId, dto.Reason, ct);

        return Ok(ApiResponse.Ok(new { PropertyId = id, OldStatus = prop.SaleStatus.ToString(), NewStatus = newStatus.ToString() }));
    }

    [HttpGet("statistics")]
    [Authorize(Roles = "GiamDoc,QuanLy")]
    public async Task<IActionResult> Statistics([FromQuery] int? projectId, CancellationToken ct)
    {
        var stats = await repo.GetStatisticsBySubdivisionAsync(projectId, ct);
        var dtos = stats.Select(s => new PropertyStatsDto(s.SubdivisionId, s.SubdivisionName, s.Total,
            s.Available, s.Reserved, s.Deposited, s.Sold, s.TotalRevenue));
        return Ok(ApiResponse.Ok(dtos));
    }

    private static PropertyListItemDto MapToListDto(Domain.Entities.Property p) => new(
        p.PropertyId, p.TechnicalCode, p.CommercialCode,
        p.Subdivision.SubdivisionName, p.Subdivision.Project.ProjectName,
        p.PropertyType.TypeName,
        p.LandArea, p.FloorArea, p.Frontage, p.Direction,
        p.OfficialPrice,
        p.LandArea.HasValue && p.LandArea > 0 && p.OfficialPrice.HasValue ? Math.Round(p.OfficialPrice.Value / p.LandArea.Value, 0) : null,
        p.PriceRumorMin, p.PriceRumorMax,
        p.SaleStatus.ToString(), p.ConstructionStatus.StatusName,
        p.LegalStatus, p.Notes
    );

    private static PropertyDetailDto MapToDetailDto(Domain.Entities.Property p) => new(
        p.PropertyId, p.TechnicalCode, p.CommercialCode,
        new ProjectRefDto(p.Subdivision.Project.ProjectId, p.Subdivision.Project.ProjectName),
        new SubdivisionRefDto(p.SubdivisionId, p.Subdivision.SubdivisionName),
        p.PropertyType.TypeName, p.ConstructionStatus.StatusName,
        p.LandArea, p.FloorArea, p.Frontage, p.Direction,
        p.OfficialPrice, p.PriceRumorMin, p.PriceRumorMax,
        p.SaleStatus.ToString(), p.LegalStatus, p.Notes,
        p.StatusHistory.Select(h => new StatusHistoryDto(h.OldStatus, h.NewStatus, h.ChangedByUser.FullName, h.ChangedAt, h.Reason))
    );
}
