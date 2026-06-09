using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Infrastructure.Persistence;

namespace PhuongNamCRM.Infrastructure.Repositories;

public class CampaignRepository(AppDbContext db) : ICampaignRepository
{
    public async Task<(IEnumerable<Campaign> Items, int Total)> GetPagedAsync(CampaignFilter filter, CancellationToken ct = default)
    {
        var query = db.Campaigns
            .Include(c => c.CreatedByUser)
            .Include(c => c.CampaignLeads)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filter.Search))
            query = query.Where(c => c.Name.Contains(filter.Search) || (c.Description != null && c.Description.Contains(filter.Search)));

        if (!string.IsNullOrEmpty(filter.Status) && Enum.TryParse<CampaignStatus>(filter.Status, true, out var status))
            query = query.Where(c => c.Status == status);

        if (!string.IsNullOrEmpty(filter.Channel))
            query = query.Where(c => c.Channel == filter.Channel);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<Campaign?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.Campaigns
            .Include(c => c.CreatedByUser)
            .Include(c => c.CampaignLeads)
            .FirstOrDefaultAsync(c => c.CampaignId == id, ct);

    public async Task<Campaign?> GetByIdWithLeadsAsync(int id, CancellationToken ct = default) =>
        await db.Campaigns
            .Include(c => c.CreatedByUser)
            .Include(c => c.CampaignLeads)
                .ThenInclude(cl => cl.Customer)
            .FirstOrDefaultAsync(c => c.CampaignId == id, ct);

    public async Task<Campaign> CreateAsync(Campaign campaign, CancellationToken ct = default)
    {
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync(ct);
        return campaign;
    }

    public async Task UpdateAsync(Campaign campaign, CancellationToken ct = default)
    {
        campaign.UpdatedAt = DateTime.UtcNow;
        db.Campaigns.Update(campaign);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> AddLeadAsync(int campaignId, int customerId, string? note, CancellationToken ct = default)
    {
        // Check duplicate
        var exists = await db.CampaignLeads
            .AnyAsync(cl => cl.CampaignId == campaignId && cl.CustomerId == customerId, ct);
        if (exists) return false;

        // Verify customer exists
        var customerExists = await db.Customers.AnyAsync(c => c.CustomerId == customerId, ct);
        if (!customerExists) return false;

        var lead = new CampaignLead
        {
            CampaignId = campaignId,
            CustomerId = customerId,
            Note = note,
            AddedAt = DateTime.UtcNow
        };

        db.CampaignLeads.Add(lead);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> RemoveLeadAsync(int campaignId, int customerId, CancellationToken ct = default)
    {
        var lead = await db.CampaignLeads
            .FirstOrDefaultAsync(cl => cl.CampaignId == campaignId && cl.CustomerId == customerId, ct);
        if (lead is null) return false;

        db.CampaignLeads.Remove(lead);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<CampaignStatsSummary> GetStatsAsync(CancellationToken ct = default)
    {
        var campaigns = await db.Campaigns
            .Include(c => c.CampaignLeads)
            .ToListAsync(ct);

        return new CampaignStatsSummary(
            campaigns.Count,
            campaigns.Count(c => c.Status == CampaignStatus.Active),
            campaigns.Sum(c => c.Budget),
            campaigns.Sum(c => c.Spent),
            campaigns.Sum(c => c.CampaignLeads.Count)
        );
    }
}
