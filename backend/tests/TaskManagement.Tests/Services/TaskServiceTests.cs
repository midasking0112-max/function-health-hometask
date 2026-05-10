using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;
using FluentAssertions;

namespace TaskManagement.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository>     _taskRepo     = new();
    private readonly Mock<ICategoryRepository> _categoryRepo = new();
    private readonly TaskService               _sut;

    public TaskServiceTests()
    {
        _sut = new TaskService(
            _taskRepo.Object,
            _categoryRepo.Object,
            NullLogger<TaskService>.Instance);
    }

    // ── GetTaskByIdAsync ────────────────────────────────────────────────────

    [Fact]
    public async Task GetTaskByIdAsync_ExistingId_ReturnsDto()
    {
        var taskId = Guid.NewGuid();
        var task   = BuildTask(taskId, "Test Task");
        _taskRepo.Setup(r => r.GetByIdAsync(taskId, default)).ReturnsAsync(task);

        var result = await _sut.GetTaskByIdAsync(taskId);

        result.Id.Should().Be(taskId);
        result.Title.Should().Be("Test Task");
    }

    [Fact]
    public async Task GetTaskByIdAsync_MissingId_ThrowsNotFoundException()
    {
        var taskId = Guid.NewGuid();
        _taskRepo.Setup(r => r.GetByIdAsync(taskId, default)).ReturnsAsync((TaskItem?)null);

        var act = () => _sut.GetTaskByIdAsync(taskId);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"*{taskId}*");
    }

    // ── CreateTaskAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task CreateTaskAsync_ValidDto_ReturnsCreatedTask()
    {
        var dto = new CreateTaskDto
        {
            Title       = "  New Task  ",
            Priority    = Priority.High,
            Description = "Some description"
        };

        var created = BuildTask(Guid.NewGuid(), "New Task");
        created.Priority = Priority.High;

        _taskRepo.Setup(r => r.CreateAsync(It.IsAny<TaskItem>(), default))
                 .ReturnsAsync(created);

        var result = await _sut.CreateTaskAsync(dto);

        result.Title.Should().Be("New Task");
        result.Priority.Should().Be(Priority.High);
        // Verify title was trimmed before saving
        _taskRepo.Verify(r => r.CreateAsync(
            It.Is<TaskItem>(t => t.Title == "New Task"), default), Times.Once);
    }

    [Fact]
    public async Task CreateTaskAsync_WithNonExistentCategory_ThrowsNotFoundException()
    {
        var categoryId = Guid.NewGuid();
        var dto = new CreateTaskDto { Title = "Task", CategoryId = categoryId };

        _categoryRepo.Setup(r => r.ExistsAsync(categoryId, default)).ReturnsAsync(false);

        var act = () => _sut.CreateTaskAsync(dto);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*Category*");
    }

    // ── UpdateTaskAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateTaskAsync_ExistingTask_ReturnsUpdatedDto()
    {
        var taskId  = Guid.NewGuid();
        var existing = BuildTask(taskId, "Old Title");
        var dto = new UpdateTaskDto { Title = "New Title", Priority = Priority.Critical };

        _taskRepo.Setup(r => r.GetByIdAsync(taskId, default)).ReturnsAsync(existing);
        _taskRepo.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), default))
                 .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        var result = await _sut.UpdateTaskAsync(taskId, dto);

        result.Title.Should().Be("New Title");
        result.Priority.Should().Be(Priority.Critical);
    }

    [Fact]
    public async Task UpdateTaskAsync_MissingTask_ThrowsNotFoundException()
    {
        var taskId = Guid.NewGuid();
        _taskRepo.Setup(r => r.GetByIdAsync(taskId, default)).ReturnsAsync((TaskItem?)null);

        var act = () => _sut.UpdateTaskAsync(taskId, new UpdateTaskDto { Title = "x" });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ── UpdateTaskStatusAsync ───────────────────────────────────────────────

    [Fact]
    public async Task UpdateTaskStatusAsync_ValidTransition_CallsRepositoryUpdate()
    {
        var taskId = Guid.NewGuid();
        var task   = BuildTask(taskId, "Task", TaskItemStatus.Todo);

        _taskRepo.Setup(r => r.GetByIdAsync(taskId, default)).ReturnsAsync(task);
        _taskRepo.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), default))
                 .ReturnsAsync(task);

        await _sut.UpdateTaskStatusAsync(taskId, new UpdateTaskStatusDto { Status = TaskItemStatus.InProgress });

        _taskRepo.Verify(r => r.UpdateAsync(
            It.Is<TaskItem>(t => t.Status == TaskItemStatus.InProgress), default), Times.Once);
    }

    // ── DeleteTaskAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteTaskAsync_ExistingTask_CallsDeleteOnce()
    {
        var taskId = Guid.NewGuid();
        _taskRepo.Setup(r => r.ExistsAsync(taskId, default)).ReturnsAsync(true);
        _taskRepo.Setup(r => r.DeleteAsync(taskId, default)).Returns(Task.CompletedTask);

        await _sut.DeleteTaskAsync(taskId);

        _taskRepo.Verify(r => r.DeleteAsync(taskId, default), Times.Once);
    }

    [Fact]
    public async Task DeleteTaskAsync_NonExistentTask_ThrowsNotFoundException()
    {
        var taskId = Guid.NewGuid();
        _taskRepo.Setup(r => r.ExistsAsync(taskId, default)).ReturnsAsync(false);

        var act = () => _sut.DeleteTaskAsync(taskId);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ── GetTaskSummaryAsync ─────────────────────────────────────────────────

    [Fact]
    public async Task GetTaskSummaryAsync_ReturnsCounts()
    {
        var tasks = new List<TaskItem>
        {
            BuildTask(Guid.NewGuid(), "T1", TaskItemStatus.Todo),
            BuildTask(Guid.NewGuid(), "T2", TaskItemStatus.InProgress),
            BuildTask(Guid.NewGuid(), "T3", TaskItemStatus.Done),
            BuildTask(Guid.NewGuid(), "T4", TaskItemStatus.Todo, dueDate: DateTime.UtcNow.AddDays(-1))
        };

        _taskRepo.Setup(r => r.GetAllAsync(null, null, null, null, false, TaskSortBy.CreatedAt, SortDirection.Desc, 1, int.MaxValue, default))
                 .ReturnsAsync((tasks, tasks.Count));

        var summary = await _sut.GetTaskSummaryAsync();

        summary["total"].Should().Be(4);
        summary["todo"].Should().Be(2);
        summary["inProgress"].Should().Be(1);
        summary["done"].Should().Be(1);
        summary["overdue"].Should().Be(1);
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private static TaskItem BuildTask(
        Guid id,
        string title,
        TaskItemStatus status = TaskItemStatus.Todo,
        DateTime? dueDate     = null)
    {
        return new TaskItem
        {
            Id        = id,
            Title     = title,
            Status    = status,
            Priority  = Priority.Medium,
            DueDate   = dueDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
