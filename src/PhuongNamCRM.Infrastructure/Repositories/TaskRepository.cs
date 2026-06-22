using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Infrastructure.Persistence;

namespace PhuongNamCRM.Infrastructure.Repositories;

public class TaskRepository(AppDbContext db) : ITaskRepository
{
    public async Task<(IEnumerable<AppTask> Items, int Total)> GetPagedAsync(TaskFilter filter, CancellationToken ct = default)
    {
        var query = db.AppTasks.Include(t => t.AssignedUser).Include(t => t.RelatedCustomer).AsQueryable();

        if (filter.AssignedUserId.HasValue)
            query = query.Where(t => t.AssignedUserId == filter.AssignedUserId);
        
        if (filter.IsCompleted.HasValue)
            query = query.Where(t => t.IsCompleted == filter.IsCompleted);

        if (!string.IsNullOrEmpty(filter.Search))
            query = query.Where(t => t.Title.Contains(filter.Search) || (t.Description != null && t.Description.Contains(filter.Search)));

        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(t => t.IsCompleted).ThenBy(t => t.DueDate)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<AppTask?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await db.AppTasks
            .Include(t => t.AssignedUser)
            .Include(t => t.RelatedCustomer)
            .FirstOrDefaultAsync(t => t.TaskId == id, ct);
    }

    public async Task<AppTask> CreateAsync(AppTask task, CancellationToken ct = default)
    {
        db.AppTasks.Add(task);
        await db.SaveChangesAsync(ct);
        return task;
    }

    public async Task UpdateAsync(AppTask task, CancellationToken ct = default)
    {
        task.UpdatedAt = DateTime.UtcNow;
        db.AppTasks.Update(task);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var task = await db.AppTasks.FindAsync([id], ct);
        if (task != null)
        {
            db.AppTasks.Remove(task);
            await db.SaveChangesAsync(ct);
        }
    }
}
