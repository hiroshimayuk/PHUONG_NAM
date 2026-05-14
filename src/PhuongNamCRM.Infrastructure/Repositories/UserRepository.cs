using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Infrastructure.Persistence;

namespace PhuongNamCRM.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email && u.IsActive, ct);

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id && u.IsActive, ct);

    public async Task UpdateRefreshTokenAsync(int userId, string? token, DateTime? expiry, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([userId], ct);
        if (user is null) return;
        user.RefreshToken = token;
        user.TokenExpiry = expiry;
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<User>> GetSalesUsersAsync(CancellationToken ct = default) =>
        await db.Users.Include(u => u.Role)
            .Where(u => u.Role.RoleName == "Sales" && u.IsActive)
            .ToListAsync(ct);
}

public class CustomerRepository(AppDbContext db) : ICustomerRepository
{
    public async Task<(IEnumerable<Customer> Items, int Total)> GetPagedAsync(CustomerFilter filter, CancellationToken ct = default)
    {
        var query = db.Customers.Include(c => c.AssignedSales).Include(c => c.LeadSource).Where(c => c.IsActive);

        if (!string.IsNullOrEmpty(filter.LeadStatus))
            query = query.Where(c => c.LeadStatus.ToString() == filter.LeadStatus);
        if (filter.AssignedSalesId.HasValue)
            query = query.Where(c => c.AssignedSalesId == filter.AssignedSalesId);
        if (!string.IsNullOrEmpty(filter.Search))
            query = query.Where(c => c.FullName.Contains(filter.Search) || c.PhoneNumber.Contains(filter.Search));

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(c => c.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.Customers.Include(c => c.AssignedSales).Include(c => c.Activities).ThenInclude(a => a.SalesUser)
            .FirstOrDefaultAsync(c => c.CustomerId == id && c.IsActive, ct);

    public async Task<Customer> CreateAsync(Customer customer, CancellationToken ct = default)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);
        return customer;
    }

    public async Task UpdateAsync(Customer customer, CancellationToken ct = default)
    {
        customer.UpdatedAt = DateTime.UtcNow;
        db.Customers.Update(customer);
        await db.SaveChangesAsync(ct);
    }

    public async Task AddActivityAsync(CustomerActivity activity, CancellationToken ct = default)
    {
        db.CustomerActivities.Add(activity);
        await db.SaveChangesAsync(ct);
    }
}
