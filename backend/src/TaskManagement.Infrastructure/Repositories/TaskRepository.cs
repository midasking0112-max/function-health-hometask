using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetAllAsync(
        string? search,
        TaskItemStatus? status,
        Priority? priority,
        Guid? categoryId,
        bool overdueOnly,
        TaskSortBy sortBy,
        SortDirection sortDir,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tasks
            .Include(t => t.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var lowerSearch = search.ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(lowerSearch) ||
                (t.Description != null && t.Description.ToLower().Contains(lowerSearch)));
        }

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId.Value);

        if (overdueOnly)
            query = query.Where(t =>
                t.DueDate.HasValue &&
                t.DueDate.Value < DateTime.UtcNow &&
                t.Status != TaskItemStatus.Done);

        // ── Sorting ───────────────────────────────────────────────────────────
        query = (sortBy, sortDir) switch
        {
            (TaskSortBy.DueDate,   SortDirection.Asc)  => query.OrderBy(t => t.DueDate).ThenByDescending(t => t.CreatedAt),
            (TaskSortBy.DueDate,   SortDirection.Desc) => query.OrderByDescending(t => t.DueDate).ThenByDescending(t => t.CreatedAt),
            (TaskSortBy.Priority,  SortDirection.Asc)  => query.OrderBy(t => t.Priority).ThenByDescending(t => t.CreatedAt),
            (TaskSortBy.Priority,  SortDirection.Desc) => query.OrderByDescending(t => t.Priority).ThenByDescending(t => t.CreatedAt),
            (TaskSortBy.Title,     SortDirection.Asc)  => query.OrderBy(t => t.Title),
            (TaskSortBy.Title,     SortDirection.Desc) => query.OrderByDescending(t => t.Title),
            (_,                    SortDirection.Asc)  => query.OrderBy(t => t.CreatedAt),
            _                                          => query.OrderByDescending(t => t.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<TaskItem> CreateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(task.Id, cancellationToken) ?? task;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(task.Id, cancellationToken) ?? task;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Use FindAsync to bypass global filter — we need to mark even tasks that
        // may have been double-deleted as a no-op (idempotent soft delete).
        var task = await _context.Tasks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (task is not null)
        {
            task.IsDeleted = true;
            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks.AnyAsync(t => t.Id == id, cancellationToken);
    }
}
