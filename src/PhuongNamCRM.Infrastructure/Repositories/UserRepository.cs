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

    public async Task<bool> UpdateProfileAsync(int userId, string fullName, string? phoneNumber, string? avatarUrl, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([userId], ct);
        if (user is null) return false;

        user.FullName = fullName;
        user.PhoneNumber = phoneNumber;
        if (avatarUrl is not null) user.AvatarUrl = avatarUrl;
        user.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string newPasswordHash, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([userId], ct);
        if (user is null) return false;

        user.PasswordHash = newPasswordHash;
        user.UpdatedAt = DateTime.UtcNow;
        // Invalidate refresh token khi đổi mật khẩu
        user.RefreshToken = null;
        user.TokenExpiry = null;

        await db.SaveChangesAsync(ct);
        return true;
    }

    // ── Admin User Management ────────────────────────────────────────────────

    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default) =>
        await db.Users.Include(u => u.Role)
            .OrderBy(u => u.RoleId).ThenBy(u => u.FullName)
            .ToListAsync(ct);

    public async Task<int> CreateAsync(User user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return user.UserId;
    }

    public async Task<bool> AdminUpdateAsync(int userId, string fullName, string email, int roleId, string? phoneNumber, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([userId], ct);
        if (user is null) return false;

        user.FullName = fullName;
        user.Email = email;
        user.RoleId = roleId;
        user.PhoneNumber = phoneNumber;
        user.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int userId, bool isActive, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([userId], ct);
        if (user is null) return false;

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;

        // Khi khóa tài khoản → invalidate session ngay lập tức
        if (!isActive)
        {
            user.RefreshToken = null;
            user.TokenExpiry = null;
        }

        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> AdminResetPasswordAsync(int userId, string newPasswordHash, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([userId], ct);
        if (user is null) return false;

        user.PasswordHash = newPasswordHash;
        user.RefreshToken = null;
        user.TokenExpiry = null;
        user.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null, CancellationToken ct = default) =>
        await db.Users.AnyAsync(u =>
            u.Email == email && (excludeUserId == null || u.UserId != excludeUserId), ct);
}

public class CustomerRepository(AppDbContext db, IEncryptionService enc) : ICustomerRepository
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

        // CCCD trong list view: che bớt, chỉ trả về masked (***)
        // Không decrypt toàn bộ list để tránh leak
        foreach (var c in items)
            if (enc.IsEncrypted(c.IdentityNumber))
                c.IdentityNumber = "***ENCRYPTED***";

        return (items, total);
    }

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var customer = await db.Customers
            .Include(c => c.AssignedSales)
            .Include(c => c.Activities).ThenInclude(a => a.SalesUser)
            .FirstOrDefaultAsync(c => c.CustomerId == id && c.IsActive, ct);

        if (customer is null) return null;

        // Decrypt CCCD cho detail view (chỉ user có quyền mới gọi endpoint này)
        if (enc.IsEncrypted(customer.IdentityNumber))
            customer.IdentityNumber = enc.Decrypt(customer.IdentityNumber);

        return customer;
    }

    public async Task<Customer> CreateAsync(Customer customer, CancellationToken ct = default)
    {
        // Encrypt CCCD trước khi lưu DB
        if (!string.IsNullOrEmpty(customer.IdentityNumber) && !enc.IsEncrypted(customer.IdentityNumber))
            customer.IdentityNumber = enc.Encrypt(customer.IdentityNumber);

        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);
        return customer;
    }

    public async Task UpdateAsync(Customer customer, CancellationToken ct = default)
    {
        // Encrypt CCCD nếu chưa được mã hóa (partial update)
        if (!string.IsNullOrEmpty(customer.IdentityNumber) && !enc.IsEncrypted(customer.IdentityNumber))
            customer.IdentityNumber = enc.Encrypt(customer.IdentityNumber);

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
