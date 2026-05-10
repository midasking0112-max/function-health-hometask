using Microsoft.Extensions.Logging;
using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Exceptions;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(
        ITaskRepository taskRepository,
        ICategoryRepository categoryRepository,
        ILogger<TaskService> logger)
    {
        _taskRepository = taskRepository;
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    public async Task<PagedResult<TaskDto>> GetTasksAsync(TaskFilter filter, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _taskRepository.GetAllAsync(
            filter.Search,
            filter.Status,
            filter.Priority,
            filter.CategoryId,
            filter.OverdueOnly,
            filter.SortBy,
            filter.SortDir,
            filter.Page,
            filter.PageSize,
            cancellationToken);

        return new PagedResult<TaskDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<TaskDto> GetTaskByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Task", id);

        return MapToDto(task);
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _categoryRepository.ExistsAsync(dto.CategoryId.Value, cancellationToken);
            if (!categoryExists)
                throw new NotFoundException("Category", dto.CategoryId.Value);
        }

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            CategoryId = dto.CategoryId
        };

        var created = await _taskRepository.CreateAsync(task, cancellationToken);
        _logger.LogInformation("Task created: {TaskId} - {Title}", created.Id, created.Title);

        return MapToDto(created);
    }

    public async Task<TaskDto> UpdateTaskAsync(Guid id, UpdateTaskDto dto, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Task", id);

        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _categoryRepository.ExistsAsync(dto.CategoryId.Value, cancellationToken);
            if (!categoryExists)
                throw new NotFoundException("Category", dto.CategoryId.Value);
        }

        task.Title = dto.Title.Trim();
        task.Description = dto.Description?.Trim();
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate;
        task.CategoryId = dto.CategoryId;
        task.UpdatedAt = DateTime.UtcNow;

        var updated = await _taskRepository.UpdateAsync(task, cancellationToken);
        _logger.LogInformation("Task updated: {TaskId}", id);

        return MapToDto(updated);
    }

    public async Task UpdateTaskStatusAsync(Guid id, UpdateTaskStatusDto dto, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Task", id);

        task.Status = dto.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await _taskRepository.UpdateAsync(task, cancellationToken);
        _logger.LogInformation("Task {TaskId} status changed to {Status}", id, dto.Status);
    }

    public async Task DeleteTaskAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var exists = await _taskRepository.ExistsAsync(id, cancellationToken);
        if (!exists)
            throw new NotFoundException("Task", id);

        await _taskRepository.DeleteAsync(id, cancellationToken);
        _logger.LogInformation("Task soft-deleted: {TaskId}", id);
    }

    public async Task<Dictionary<string, int>> GetTaskSummaryAsync(CancellationToken cancellationToken = default)
    {
        var allFilter = new TaskFilter { Page = 1, PageSize = int.MaxValue };

        var (items, _) = await _taskRepository.GetAllAsync(
            null, null, null, null,
            overdueOnly: false,
            sortBy: TaskSortBy.CreatedAt,
            sortDir: SortDirection.Desc,
            page: 1, pageSize: int.MaxValue, cancellationToken);
        var taskList = items.ToList();

        return new Dictionary<string, int>
        {
            ["total"] = taskList.Count,
            ["todo"] = taskList.Count(t => t.Status == TaskItemStatus.Todo),
            ["inProgress"] = taskList.Count(t => t.Status == TaskItemStatus.InProgress),
            ["done"] = taskList.Count(t => t.Status == TaskItemStatus.Done),
            ["overdue"] = taskList.Count(t =>
                t.DueDate.HasValue &&
                t.DueDate.Value < DateTime.UtcNow &&
                t.Status != TaskItemStatus.Done)
        };
    }

    private static TaskDto MapToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Priority = task.Priority,
        DueDate = task.DueDate,
        CategoryId = task.CategoryId,
        CategoryName = task.Category?.Name,
        CategoryColor = task.Category?.Color,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt
    };
}
