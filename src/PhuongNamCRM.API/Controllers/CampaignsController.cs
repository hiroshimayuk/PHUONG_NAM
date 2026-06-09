using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using System.Security.Claims;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/campaigns")]
[Authorize]
public class CampaignsController(ICampaignRepository repo) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    // GET /api/v1/campaigns
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? channel,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var filter = new CampaignFilter(status, channel, search, page, pageSize);
        var (items, total) = await repo.GetPagedAsync(filter, ct);

        var dtos = items.Select(c => new CampaignListItemDto(
            c.CampaignId,
            c.Name,
            c.Description,
            c.Channel,
            c.Budget,
            c.Spent,
            c.CampaignLeads.Count,
            c.Status.ToString(),
            c.StartDate,
            c.EndDate,
            c.CreatedByUser?.FullName ?? "—",
            c.CreatedAt
        ));

        int totalPages = (int)Math.Ceiling(total / (double)pageSize);
        return Ok(ApiResponse.Ok(new PagedResultDto<CampaignListItemDto>(dtos, total, page, pageSize, totalPages)));
    }

    // GET /api/v1/campaigns/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken ct)
    {
        var summary = await repo.GetStatsAsync(ct);

        // Build channel breakdown from all campaigns
        var filter = new CampaignFilter(Page: 1, PageSize: 1000);
        var (allCampaigns, _) = await repo.GetPagedAsync(filter, ct);

        var byChannel = allCampaigns
            .GroupBy(c => c.Channel)
            .Select(g => new ChannelStatsDto(
                g.Key,
                g.Sum(c => c.CampaignLeads.Count),
                g.Count(),
                g.Sum(c => c.Spent)
            ))
            .OrderByDescending(c => c.LeadCount)
            .ToList();

        var statsDto = new CampaignStatsDto(
            summary.TotalCampaigns,
            summary.ActiveCampaigns,
            summary.TotalBudget,
            summary.TotalSpent,
            summary.TotalLeads,
            byChannel
        );

        return Ok(ApiResponse.Ok(statsDto));
    }

    // GET /api/v1/campaigns/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var campaign = await repo.GetByIdWithLeadsAsync(id, ct);
        if (campaign is null) return NotFound(ApiResponse.Fail("Không tìm thấy chiến dịch."));

        var dto = new CampaignDetailDto(
            campaign.CampaignId,
            campaign.Name,
            campaign.Description,
            campaign.Channel,
            campaign.Budget,
            campaign.Spent,
            campaign.Status.ToString(),
            campaign.StartDate,
            campaign.EndDate,
            campaign.CreatedByUser?.FullName ?? "—",
            campaign.CreatedAt,
            campaign.CampaignLeads.Select(cl => new CampaignLeadDto(
                cl.CampaignLeadId,
                cl.CustomerId,
                cl.Customer?.FullName ?? "—",
                cl.Customer?.PhoneNumber ?? "—",
                cl.Customer?.LeadStatus.ToString() ?? "—",
                cl.AddedAt,
                cl.Note
            ))
        );

        return Ok(ApiResponse.Ok(dto));
    }

    // POST /api/v1/campaigns
    [HttpPost]
    [Authorize(Roles = "QuanLy,GiamDoc,Marketing")]
    public async Task<IActionResult> Create([FromBody] CreateCampaignDto dto, CancellationToken ct)
    {
        var campaign = new Campaign
        {
            Name = dto.Name,
            Description = dto.Description,
            Channel = dto.Channel,
            Budget = dto.Budget,
            Spent = 0,
            Status = CampaignStatus.Active,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            CreatedByUserId = CurrentUserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await repo.CreateAsync(campaign, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.CampaignId },
            ApiResponse.Ok(created.CampaignId, "Tạo chiến dịch thành công."));
    }

    // PATCH /api/v1/campaigns/{id}
    [HttpPatch("{id:int}")]
    [Authorize(Roles = "QuanLy,GiamDoc,Marketing")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCampaignDto dto, CancellationToken ct)
    {
        var campaign = await repo.GetByIdAsync(id, ct);
        if (campaign is null) return NotFound(ApiResponse.Fail("Không tìm thấy chiến dịch."));

        if (dto.Name is not null) campaign.Name = dto.Name;
        if (dto.Description is not null) campaign.Description = dto.Description;
        if (dto.Channel is not null) campaign.Channel = dto.Channel;
        if (dto.Budget.HasValue) campaign.Budget = dto.Budget.Value;
        if (dto.Spent.HasValue) campaign.Spent = dto.Spent.Value;
        if (dto.EndDate.HasValue) campaign.EndDate = dto.EndDate.Value;
        if (dto.Status is not null && Enum.TryParse<CampaignStatus>(dto.Status, true, out var newStatus))
            campaign.Status = newStatus;

        await repo.UpdateAsync(campaign, ct);
        return Ok(ApiResponse.Ok((object?)null, "Cập nhật chiến dịch thành công."));
    }

    // POST /api/v1/campaigns/{id}/leads
    [HttpPost("{id:int}/leads")]
    public async Task<IActionResult> AddLead(int id, [FromBody] AddCampaignLeadDto dto, CancellationToken ct)
    {
        var campaign = await repo.GetByIdAsync(id, ct);
        if (campaign is null) return NotFound(ApiResponse.Fail("Không tìm thấy chiến dịch."));

        var added = await repo.AddLeadAsync(id, dto.CustomerId, dto.Note, ct);
        if (!added) return Conflict(ApiResponse.Fail("Khách hàng đã có trong chiến dịch hoặc không tồn tại."));

        return Ok(ApiResponse.Ok((object?)null, "Đã thêm lead vào chiến dịch."));
    }

    // DELETE /api/v1/campaigns/{id}/leads/{customerId}
    [HttpDelete("{id:int}/leads/{customerId:int}")]
    [Authorize(Roles = "QuanLy,GiamDoc,Marketing")]
    public async Task<IActionResult> RemoveLead(int id, int customerId, CancellationToken ct)
    {
        var removed = await repo.RemoveLeadAsync(id, customerId, ct);
        if (!removed) return NotFound(ApiResponse.Fail("Không tìm thấy lead trong chiến dịch."));

        return Ok(ApiResponse.Ok((object?)null, "Đã xóa lead khỏi chiến dịch."));
    }
}
