using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using PhuongNamCRM.Infrastructure.Persistence;

namespace PhuongNamCRM.Infrastructure.Repositories;

public class TransactionRepository(AppDbContext db, ICommissionRuleRepository commissionRules) : ITransactionRepository
{
    private IQueryable<Transaction> BaseQuery() =>
        db.Transactions
            .Include(t => t.Property).ThenInclude(p => p.Subdivision)
            .Include(t => t.Property).ThenInclude(p => p.PropertyType)
            .Include(t => t.Customer)
            .Include(t => t.SalesUser)
            .Include(t => t.ApprovedByUser)
            .Include(t => t.PaymentSchedules)
            .Include(t => t.Commissions).ThenInclude(c => c.SalesUser);

    public async Task<(IEnumerable<Transaction> Items, int Total)> GetPagedAsync(
        TransactionFilter filter, CancellationToken ct = default)
    {
        var query = BaseQuery();

        if (filter.CustomerId.HasValue)
            query = query.Where(t => t.CustomerId == filter.CustomerId);
            
        if (!string.IsNullOrEmpty(filter.Search))
        {
            var q = filter.Search.ToLower();
            query = query.Where(t => 
                t.TransactionId.ToString() == q ||
                (t.ContractNumber != null && t.ContractNumber.ToLower().Contains(q)) ||
                (t.Customer.FullName.ToLower().Contains(q)) ||
                (t.Property.CommercialCode != null && t.Property.CommercialCode.ToLower().Contains(q)) ||
                (t.Property.TechnicalCode.ToLower().Contains(q))
            );
        }

        if (filter.PropertyId.HasValue)
            query = query.Where(t => t.PropertyId == filter.PropertyId);
        if (filter.SalesUserId.HasValue)
            query = query.Where(t => t.SalesUserId == filter.SalesUserId);
        if (!string.IsNullOrEmpty(filter.Status) &&
            Enum.TryParse<TransactionStatus>(filter.Status, true, out var status))
            query = query.Where(t => t.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<Transaction?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await BaseQuery().FirstOrDefaultAsync(t => t.TransactionId == id, ct);

    public async Task<Transaction> CreateAsync(
        Transaction transaction,
        IEnumerable<PaymentSchedule> schedules,
        CancellationToken ct = default)
    {
        transaction.CreatedAt = DateTime.UtcNow;
        transaction.UpdatedAt = DateTime.UtcNow;
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync(ct); // get TransactionId

        foreach (var s in schedules)
        {
            s.TransactionId = transaction.TransactionId;
            s.CreatedAt = DateTime.UtcNow;
            db.PaymentSchedules.Add(s);
        }
        await db.SaveChangesAsync(ct);

        // Auto-create commission record — dùng tỷ lệ động từ CommissionRules
        var propertyTypeId = transaction.Property?.PropertyTypeId
            ?? (await db.Properties.FindAsync([transaction.PropertyId], ct))?.PropertyTypeId
            ?? 0;
        var rate = await commissionRules.GetRateAsync(propertyTypeId, transaction.FinalPrice, ct);
        
        // Chia tỷ lệ nếu có Co-Sales
        if (transaction.CoSalesUserId.HasValue && transaction.CoSalesSplitPercentage.HasValue)
        {
            var split = transaction.CoSalesSplitPercentage.Value;
            var mainSplit = 1m - split;

            db.Commissions.Add(new Commission
            {
                TransactionId = transaction.TransactionId,
                SalesUserId = transaction.SalesUserId,
                CommissionRate = rate * mainSplit,
                CommissionAmount = Math.Round(transaction.FinalPrice * rate * mainSplit, 0),
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            });

            db.Commissions.Add(new Commission
            {
                TransactionId = transaction.TransactionId,
                SalesUserId = transaction.CoSalesUserId.Value,
                CommissionRate = rate * split,
                CommissionAmount = Math.Round(transaction.FinalPrice * rate * split, 0),
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            var commission = new Commission
            {
                TransactionId = transaction.TransactionId,
                SalesUserId = transaction.SalesUserId,
                CommissionRate = rate,
                CommissionAmount = Math.Round(transaction.FinalPrice * rate, 0),
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            };
            db.Commissions.Add(commission);
        }
        await db.SaveChangesAsync(ct);

        return transaction;
    }

    public async Task UpdateStatusAsync(
        int transactionId, TransactionStatus status, int approvedByUserId,
        CancellationToken ct = default)
    {
        var tx = await db.Transactions.FindAsync([transactionId], ct)
            ?? throw new KeyNotFoundException($"Transaction {transactionId} not found.");
        tx.Status = status;
        tx.ApprovedByUserId = approvedByUserId;
        tx.ApprovedAt = DateTime.UtcNow;
        tx.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateContractUrlAsync(int transactionId, string contractUrl, CancellationToken ct = default)
    {
        var tx = await db.Transactions.FindAsync([transactionId], ct)
            ?? throw new KeyNotFoundException($"Transaction {transactionId} not found.");
        tx.ContractUrl = contractUrl;
        tx.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<Transaction>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default) =>
        await BaseQuery()
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<Commission>> GetCommissionsPagedAsync(
        int page, int pageSize, CancellationToken ct = default) =>
        await db.Commissions
            .Include(c => c.SalesUser)
            .Include(c => c.Transaction).ThenInclude(t => t.Property).ThenInclude(p => p.Subdivision)
            .Include(c => c.Transaction).ThenInclude(t => t.Customer)
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

    public async Task<int> GetTotalCommissionsCountAsync(CancellationToken ct = default) =>
        await db.Commissions.CountAsync(ct);
}

public class ProjectRepository(AppDbContext db) : IProjectRepository
{
    public async Task<IEnumerable<Project>> GetAllWithSubdivisionsAsync(CancellationToken ct = default) =>
        await db.Projects
            .Include(p => p.Subdivisions)
            .Where(p => p.IsActive)
            .OrderBy(p => p.ProjectId)
            .ToListAsync(ct);

    public async Task<Project?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.Projects
            .Include(p => p.Subdivisions)
            .FirstOrDefaultAsync(p => p.ProjectId == id, ct);

    public async Task<Project> CreateAsync(Project project, CancellationToken ct = default)
    {
        project.CreatedAt = DateTime.UtcNow;
        db.Projects.Add(project);
        await db.SaveChangesAsync(ct);
        return project;
    }

    public async Task<Subdivision> AddSubdivisionAsync(Subdivision subdivision, CancellationToken ct = default)
    {
        subdivision.CreatedAt = DateTime.UtcNow;
        db.Subdivisions.Add(subdivision);
        await db.SaveChangesAsync(ct);
        return subdivision;
    }

    public async Task<IEnumerable<Subdivision>> GetSubdivisionsAsync(int projectId, CancellationToken ct = default) =>
        await db.Subdivisions
            .Where(s => s.ProjectId == projectId)
            .OrderBy(s => s.SubdivisionId)
            .ToListAsync(ct);

    public async Task<IEnumerable<Subdivision>> GetAllSubdivisionsAsync(CancellationToken ct = default) =>
        await db.Subdivisions
            .OrderBy(s => s.SubdivisionId)
            .ToListAsync(ct);

    public async Task UpdateAsync(Project project, CancellationToken ct = default)
    {
        db.Projects.Update(project);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var project = await db.Projects.FindAsync([id], ct);
        if (project != null)
        {
            db.Projects.Remove(project);
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task UpdateSubdivisionAsync(Subdivision subdivision, CancellationToken ct = default)
    {
        db.Subdivisions.Update(subdivision);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteSubdivisionAsync(int id, CancellationToken ct = default)
    {
        var subdivision = await db.Subdivisions.FindAsync([id], ct);
        if (subdivision != null)
        {
            db.Subdivisions.Remove(subdivision);
            await db.SaveChangesAsync(ct);
        }
    }
}
