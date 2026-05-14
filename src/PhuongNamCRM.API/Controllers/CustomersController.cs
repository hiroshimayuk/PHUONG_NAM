using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/customers")]
[Authorize]
public class CustomersController(ICustomerRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] CustomerFilter filter, CancellationToken ct)
    {
        var (items, total) = await repo.GetPagedAsync(filter, ct);
        var dtos = items.Select(c => new CustomerListItemDto(
            c.CustomerId, c.FullName, c.PhoneNumber, c.Email,
            c.LeadStatus.ToString(),
            c.Priority switch { CustomerPriority.Hot => "Hot", CustomerPriority.Warm => "Warm", _ => "Cold" },
            c.AssignedSales?.FullName, c.InterestedAreas, c.CreatedAt));

        return Ok(ApiResponse.Ok(new PagedResultDto<CustomerListItemDto>(dtos, total, filter.Page, filter.PageSize,
            (int)Math.Ceiling((double)total / filter.PageSize))));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto, CancellationToken ct)
    {
        var customer = new Customer
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            LeadSourceId = dto.LeadSourceId,
            BudgetMin = dto.BudgetMin,
            BudgetMax = dto.BudgetMax,
            InterestedAreas = dto.InterestedAreas,
            Priority = (CustomerPriority)dto.Priority,
            Notes = dto.Notes,
            AssignedSalesId = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : null
        };

        var created = await repo.CreateAsync(customer, ct);
        return CreatedAtAction(nameof(GetAll), new { id = created.CustomerId }, ApiResponse.Ok(created.CustomerId, "Tạo khách hàng thành công."));
    }

    [HttpPost("{id:int}/activities")]
    public async Task<IActionResult> LogActivity(int id, [FromBody] LogActivityDto dto, CancellationToken ct)
    {
        var customer = await repo.GetByIdAsync(id, ct);
        if (customer is null) return NotFound(ApiResponse.Fail("Không tìm thấy khách hàng."));

        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");

        if (!Enum.TryParse<ActivityType>(dto.ActivityType, true, out var actType))
            return BadRequest(ApiResponse.Fail("Loại hoạt động không hợp lệ."));

        var activity = new CustomerActivity
        {
            CustomerId = id,
            SalesUserId = userId,
            ActivityType = actType,
            Subject = dto.Subject,
            Description = dto.Description,
            ScheduledAt = dto.ScheduledAt,
            NextAction = dto.NextAction
        };

        await repo.AddActivityAsync(activity, ct);
        return Ok(ApiResponse.OkMsg("Ghi nhận hoạt động thành công."));
    }
}
