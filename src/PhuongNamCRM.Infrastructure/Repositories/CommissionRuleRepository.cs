using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Infrastructure.Persistence;

namespace PhuongNamCRM.Infrastructure.Repositories;

public class CommissionRuleRepository(AppDbContext db) : ICommissionRuleRepository
{
    public async Task<IEnumerable<CommissionRule>> GetAllAsync(CancellationToken ct = default) =>
        await db.CommissionRules
            .Include(r => r.PropertyType)
            .OrderBy(r => r.PropertyTypeId ?? 0)
            .ToListAsync(ct);

    public async Task<CommissionRule?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.CommissionRules
            .Include(r => r.PropertyType)
            .FirstOrDefaultAsync(r => r.RuleId == id, ct);

    public async Task<decimal> GetRateAsync(int propertyTypeId, decimal transactionValue, CancellationToken ct = default)
    {
        // Ưu tiên rule cụ thể theo PropertyTypeId (IsActive) và thỏa mãn MinTransactionValue
        // Lấy rate cao nhất thỏa mãn MinTransactionValue
        var specific = await db.CommissionRules
            .Where(r => r.PropertyTypeId == propertyTypeId && r.IsActive && transactionValue >= r.MinTransactionValue)
            .OrderByDescending(r => r.MinTransactionValue)
            .FirstOrDefaultAsync(ct);

        if (specific is not null) return specific.Rate;

        // Fallback: rule mặc định (PropertyTypeId = null) và thỏa mãn MinTransactionValue
        var defaultRule = await db.CommissionRules
            .Where(r => r.PropertyTypeId == null && r.IsActive && transactionValue >= r.MinTransactionValue)
            .OrderByDescending(r => r.MinTransactionValue)
            .FirstOrDefaultAsync(ct);

        return defaultRule?.Rate ?? 0.02m; // hardcode cuối cùng nếu DB không có rule nào
    }

    public async Task<CommissionRule> CreateAsync(CommissionRule rule, CancellationToken ct = default)
    {
        rule.CreatedAt = DateTime.UtcNow;
        rule.UpdatedAt = DateTime.UtcNow;
        db.CommissionRules.Add(rule);
        await db.SaveChangesAsync(ct);
        return rule;
    }

    public async Task<bool> UpdateAsync(CommissionRule rule, CancellationToken ct = default)
    {
        var existing = await db.CommissionRules.FindAsync([rule.RuleId], ct);
        if (existing is null) return false;

        existing.RuleName = rule.RuleName;
        existing.PropertyTypeId = rule.PropertyTypeId;
        existing.Rate = rule.Rate;
        existing.Description = rule.Description;
        existing.IsActive = rule.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int ruleId, bool isActive, CancellationToken ct = default)
    {
        var rule = await db.CommissionRules.FindAsync([ruleId], ct);
        if (rule is null) return false;

        rule.IsActive = isActive;
        rule.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}
