using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Repositories;
using FluentAssertions;
using Xunit;

namespace TaskManagement.Tests.Repositories;

public class TaskRepositoryTests : IDisposable
{
    private readonly AppDbContext    _context;
    private readonly TaskRepository  _sut;

    public TaskRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TaskRepo_{Guid.NewGuid()}")
            .Options;

        _context = new AppDbContext(options);
        _sut     = new TaskRepository(_context);
    }

    [Fact]
    public async Task CreateAsync_PersistsTaskToDatabase()
    {
        var task = new TaskItem
        {
            Title    = "Persisted Task",
            Status   = TaskItemStatus.Todo,
            Priority = Priority.Medium
        };

        var result = await _sut.CreateAsync(task);

        result.Id.Should().NotBeEmpty();
        _context.Tasks.Should().ContainSingle(t => t.Title == "Persisted Task");
    }

    [Fact]
    public async Task GetAllAsync_WithStatusFilter_ReturnsOnlyMatchingTasks()
    {
        await SeedTasksAsync();

        var (items, total) = await _sut.GetAllAsync(null, TaskItemStatus.Done, null, null, false, TaskSortBy.CreatedAt, SortDirection.Desc, 1, 10);

        total.Should().Be(1);
        items.All(t => t.Status == TaskItemStatus.Done).Should().BeTrue();
    }

    [Fact]
    public async Task GetAllAsync_WithSearchFilter_ReturnsMatchingByTitle()
    {
        await SeedTasksAsync();

        var (items, total) = await _sut.GetAllAsync("unique", null, null, null, false, TaskSortBy.CreatedAt, SortDirection.Desc, 1, 10);

        total.Should().Be(1);
        items.First().Title.Should().Contain("Unique");
    }

    [Fact]
    public async Task DeleteAsync_SoftDeletesTask_NotReturnedInSubsequentQueries()
    {
        var task = await _sut.CreateAsync(new TaskItem
        {
            Title    = "To Delete",
            Status   = TaskItemStatus.Todo,
            Priority = Priority.Low
        });

        await _sut.DeleteAsync(task.Id);

        var found = await _sut.GetByIdAsync(task.Id);
        found.Should().BeNull();

        // But exists in raw DB with IsDeleted=true
        var raw = await _context.Tasks.IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == task.Id);
        raw!.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsAsync_DeletedTask_ReturnsFalse()
    {
        var task = await _sut.CreateAsync(new TaskItem
        {
            Title    = "Deleted Task",
            Status   = TaskItemStatus.Todo,
            Priority = Priority.Low
        });
        await _sut.DeleteAsync(task.Id);

        var exists = await _sut.ExistsAsync(task.Id);

        exists.Should().BeFalse();
    }

    [Fact]
    public async Task GetAllAsync_PaginationWorks()
    {
        for (var i = 0; i < 15; i++)
        {
            await _sut.CreateAsync(new TaskItem
            {
                Title    = $"Task {i:D2}",
                Status   = TaskItemStatus.Todo,
                Priority = Priority.Low
            });
        }

        var (page1, total) = await _sut.GetAllAsync(null, null, null, null, false, TaskSortBy.CreatedAt, SortDirection.Desc, 1, 10);
        var (page2, _)     = await _sut.GetAllAsync(null, null, null, null, false, TaskSortBy.CreatedAt, SortDirection.Desc, 2, 10);

        total.Should().Be(15);
        page1.Count().Should().Be(10);
        page2.Count().Should().Be(5);
    }

    public void Dispose() => _context.Dispose();

    private async Task SeedTasksAsync()
    {
        await _sut.CreateAsync(new TaskItem { Title = "Unique Alpha Task", Status = TaskItemStatus.Todo,       Priority = Priority.Low });
        await _sut.CreateAsync(new TaskItem { Title = "Beta Task",         Status = TaskItemStatus.InProgress, Priority = Priority.Medium });
        await _sut.CreateAsync(new TaskItem { Title = "Gamma Task",        Status = TaskItemStatus.Done,       Priority = Priority.High });
    }
}
