using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using PhuongNamCRM.Infrastructure.Persistence;

namespace PhuongNamCRM.Infrastructure.Repositories;

public class PropertyRepository(AppDbContext db) : IPropertyRepository
{
    public async Task<(IEnumerable<Property> Items, int Total)> GetPagedAsync(PropertyFilter filter, CancellationToken ct = default)
    {
        var query = db.Properties
            .Include(p => p.Subdivision).ThenInclude(s => s.Project)
            .Include(p => p.PropertyType)
            .Include(p => p.ConstructionStatus)
            .Where(p => p.IsActive);

        if (filter.SubdivisionId.HasValue)
            query = query.Where(p => p.SubdivisionId == filter.SubdivisionId);

        if (filter.ProjectId.HasValue)
            query = query.Where(p => p.Subdivision.ProjectId == filter.ProjectId);

        if (!string.IsNullOrEmpty(filter.Search))
        {
            var q = filter.Search.ToLower();
            query = query.Where(p => 
                p.TechnicalCode.ToLower().Contains(q) || 
                (p.CommercialCode != null && p.CommercialCode.ToLower().Contains(q)) ||
                p.Subdivision.SubdivisionName.ToLower().Contains(q));
        }

        if (!string.IsNullOrEmpty(filter.SaleStatus) && Enum.TryParse<SaleStatus>(filter.SaleStatus, true, out var status))
            query = query.Where(p => p.SaleStatus == status);

        if (filter.PropertyTypeId.HasValue)
            query = query.Where(p => p.PropertyTypeId == filter.PropertyTypeId);

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.OfficialPrice >= filter.MinPrice);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.OfficialPrice <= filter.MaxPrice);

        var total = await query.CountAsync(ct);

        query = filter.SortBy.ToLower() switch
        {
            "price" => filter.SortDir == "desc" ? query.OrderByDescending(p => p.OfficialPrice) : query.OrderBy(p => p.OfficialPrice),
            "area" => filter.SortDir == "desc" ? query.OrderByDescending(p => p.LandArea) : query.OrderBy(p => p.LandArea),
            _ => query.OrderBy(p => p.PropertyId)
        };

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<Property?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.Properties
            .Include(p => p.Subdivision).ThenInclude(s => s.Project)
            .Include(p => p.PropertyType)
            .Include(p => p.ConstructionStatus)
            .FirstOrDefaultAsync(p => p.PropertyId == id && p.IsActive, ct);

    public async Task<Property?> GetByIdWithHistoryAsync(int id, CancellationToken ct = default) =>
        await db.Properties
            .Include(p => p.Subdivision).ThenInclude(s => s.Project)
            .Include(p => p.PropertyType)
            .Include(p => p.ConstructionStatus)
            .Include(p => p.StatusHistory).ThenInclude(h => h.ChangedByUser)
            .FirstOrDefaultAsync(p => p.PropertyId == id && p.IsActive, ct);

    public async Task UpdateStatusAsync(int propertyId, SaleStatus newStatus, int changedByUserId, string? reason, CancellationToken ct = default)
    {
        var property = await db.Properties.FindAsync([propertyId], ct)
            ?? throw new KeyNotFoundException($"Property {propertyId} not found.");

        var history = new PropertyStatusHistory
        {
            PropertyId = propertyId,
            ChangedByUserId = changedByUserId,
            OldStatus = property.SaleStatus.ToString(),
            NewStatus = newStatus.ToString(),
            Reason = reason,
            ChangedAt = DateTime.UtcNow
        };

        property.SaleStatus = newStatus;
        property.UpdatedAt = DateTime.UtcNow;

        db.PropertyStatusHistories.Add(history);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<PropertyStatsSummary>> GetStatisticsBySubdivisionAsync(int? projectId, CancellationToken ct = default)
    {
        var query = db.Properties.Include(p => p.Subdivision).Where(p => p.IsActive);
        if (projectId.HasValue)
            query = query.Where(p => p.Subdivision.ProjectId == projectId);

        return await query
            .GroupBy(p => new { p.SubdivisionId, p.Subdivision.SubdivisionName })
            .Select(g => new PropertyStatsSummary(
                g.Key.SubdivisionId,
                g.Key.SubdivisionName,
                g.Count(),
                g.Count(p => p.SaleStatus == SaleStatus.Available),
                g.Count(p => p.SaleStatus == SaleStatus.Reserved),
                g.Count(p => p.SaleStatus == SaleStatus.Deposited),
                g.Count(p => p.SaleStatus == SaleStatus.Sold),
                g.Where(p => p.SaleStatus == SaleStatus.Sold).Sum(p => p.OfficialPrice ?? 0)
            ))
            .ToListAsync(ct);
    }

    public async Task UpdateAsync(Property property, CancellationToken ct = default)
    {
        property.UpdatedAt = DateTime.UtcNow;
        db.Properties.Update(property);
        await db.SaveChangesAsync(ct);
    }

    public async Task AddRangeAsync(IEnumerable<Property> properties, CancellationToken ct = default)
    {
        await db.Properties.AddRangeAsync(properties, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<PropertyType>> GetPropertyTypesAsync(CancellationToken ct = default) =>
        await db.PropertyTypes.ToListAsync(ct);

    public async Task<IEnumerable<ConstructionStatus>> GetConstructionStatusesAsync(CancellationToken ct = default) =>
        await db.ConstructionStatuses.ToListAsync(ct);

    public async Task<HashSet<string>> GetExistingTechnicalCodesAsync(CancellationToken ct = default)
    {
        var codes = await db.Properties.Select(p => p.SubdivisionId + "_" + p.TechnicalCode).ToListAsync(ct);
        return new HashSet<string>(codes);
    }
}
