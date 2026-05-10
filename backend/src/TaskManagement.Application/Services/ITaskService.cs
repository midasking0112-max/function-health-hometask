using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Services;

public interface ITaskService
{
    Task<PagedResult<TaskDto>> GetTasksAsync(TaskFilter filter, CancellationToken cancellationToken = default);
    Task<TaskDto> GetTaskByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, CancellationToken cancellationToken = default);
    Task<TaskDto> UpdateTaskAsync(Guid id, UpdateTaskDto dto, CancellationToken cancellationToken = default);
    Task UpdateTaskStatusAsync(Guid id, UpdateTaskStatusDto dto, CancellationToken cancellationToken = default);
    Task DeleteTaskAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Dictionary<string, int>> GetTaskSummaryAsync(CancellationToken cancellationToken = default);
}
