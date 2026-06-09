using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using System.Security.Claims;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/customers")]
[Authorize]
public class CustomersController(ICustomerRepository repo) : ControllerBase
{
    private int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private bool IsManager =>
        User.IsInRole("QuanLy") || User.IsInRole("GiamDoc");

    // GET /api/v1/customers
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

    // GET /api/v1/customers/{id}
    // Chỉ QuanLy/GiamDoc hoặc Sales được assign mới xem CCCD giải mã
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var c = await repo.GetByIdAsync(id, ct);
        if (c is null) return NotFound(ApiResponse.Fail("Không tìm thấy khách hàng."));

        // Che CCCD nếu không có quyền (Sales không được assign)
        string? identityNumber = c.IdentityNumber;
        if (!IsManager && c.AssignedSalesId != CurrentUserId)
            identityNumber = c.IdentityNumber is null ? null : "***";

        var dto = new
        {
            c.CustomerId,
            c.FullName,
            c.PhoneNumber,
            c.Email,
            IdentityNumber = identityNumber,
            c.DateOfBirth,
            c.Address,
            c.TaxCode,
            LeadStatus = c.LeadStatus.ToString(),
            Priority = c.Priority switch { CustomerPriority.Hot => "Hot", CustomerPriority.Warm => "Warm", _ => "Cold" },
            c.BudgetMin,
            c.BudgetMax,
            c.InterestedAreas,
            c.Notes,
            AssignedSalesName = c.AssignedSales?.FullName,
            c.CreatedAt,
            Activities = c.Activities?.Select(a => new
            {
                a.ActivityId,
                a.ActivityType,
                a.Subject,
                a.Description,
                a.ScheduledAt,
                a.CompletedAt,
                a.Outcome,
                a.NextAction,
                SalesName = a.SalesUser?.FullName,
                a.CreatedAt
            })
        };

        return Ok(ApiResponse.Ok(dto));
    }

    // POST /api/v1/customers
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto, CancellationToken ct)
    {
        var customer = new Customer
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            IdentityNumber = dto.IdentityNumber, // Sẽ được encrypt trong CustomerRepository.CreateAsync
            LeadSourceId = dto.LeadSourceId,
            BudgetMin = dto.BudgetMin,
            BudgetMax = dto.BudgetMax,
            InterestedAreas = dto.InterestedAreas,
            Priority = (CustomerPriority)dto.Priority,
            Notes = dto.Notes,
            AssignedSalesId = CurrentUserId > 0 ? CurrentUserId : null
        };

        var created = await repo.CreateAsync(customer, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.CustomerId },
            ApiResponse.Ok(created.CustomerId, "Tạo khách hàng thành công."));
    }

    // POST /api/v1/customers/{id}/activities
    [HttpPost("{id:int}/activities")]
    public async Task<IActionResult> LogActivity(int id, [FromBody] LogActivityDto dto, CancellationToken ct)
    {
        var customer = await repo.GetByIdAsync(id, ct);
        if (customer is null) return NotFound(ApiResponse.Fail("Không tìm thấy khách hàng."));

        if (!Enum.TryParse<ActivityType>(dto.ActivityType, true, out var actType))
            return BadRequest(ApiResponse.Fail("Loại hoạt động không hợp lệ."));

        var activity = new CustomerActivity
        {
            CustomerId = id,
            SalesUserId = CurrentUserId,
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
