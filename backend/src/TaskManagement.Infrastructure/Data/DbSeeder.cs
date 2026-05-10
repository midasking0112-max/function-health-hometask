using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Categories.Any()) return;

        var workCategory   = new Category { Name = "Work",     Color = "#6366f1" };
        var personalCategory = new Category { Name = "Personal", Color = "#22c55e" };
        var healthCategory = new Category { Name = "Health",   Color = "#ef4444" };
        var learningCategory = new Category { Name = "Learning", Color = "#f59e0b" };

        await context.Categories.AddRangeAsync(
            workCategory, personalCategory, healthCategory, learningCategory);
        await context.SaveChangesAsync();

        var now = DateTime.UtcNow;

        var tasks = new List<TaskItem>
        {
            new()
            {
                Title = "Set up project environment",
                Description = "Install all required dependencies and configure the development environment.",
                Status = TaskItemStatus.Done,
                Priority = Priority.High,
                CategoryId = workCategory.Id,
                CreatedAt = now.AddDays(-10),
                UpdatedAt = now.AddDays(-9)
            },
            new()
            {
                Title = "Design database schema",
                Description = "Create the ERD and finalize the data model.",
                Status = TaskItemStatus.Done,
                Priority = Priority.High,
                CategoryId = workCategory.Id,
                CreatedAt = now.AddDays(-9),
                UpdatedAt = now.AddDays(-8)
            },
            new()
            {
                Title = "Implement REST API endpoints",
                Description = "Build all CRUD endpoints for task management with clean architecture.",
                Status = TaskItemStatus.InProgress,
                Priority = Priority.High,
                CategoryId = workCategory.Id,
                DueDate = now.AddDays(3),
                CreatedAt = now.AddDays(-5)
            },
            new()
            {
                Title = "Build Vue 3 frontend",
                Description = "Create responsive UI components for task management using Pinia and Tailwind.",
                Status = TaskItemStatus.InProgress,
                Priority = Priority.High,
                CategoryId = workCategory.Id,
                DueDate = now.AddDays(5),
                CreatedAt = now.AddDays(-4)
            },
            new()
            {
                Title = "Write unit & integration tests",
                Description = "Achieve at least 80% code coverage for the service layer.",
                Status = TaskItemStatus.Todo,
                Priority = Priority.Medium,
                CategoryId = workCategory.Id,
                DueDate = now.AddDays(7),
                CreatedAt = now.AddDays(-3)
            },
            new()
            {
                Title = "Morning workout",
                Description = "30-minute cardio + strength training session.",
                Status = TaskItemStatus.Todo,
                Priority = Priority.Medium,
                CategoryId = healthCategory.Id,
                DueDate = now.AddDays(1)
            },
            new()
            {
                Title = "Read Clean Architecture book",
                Description = "Complete chapters 4-6 on use cases and interactors.",
                Status = TaskItemStatus.InProgress,
                Priority = Priority.Low,
                CategoryId = learningCategory.Id
            },
            new()
            {
                Title = "Weekly grocery shopping",
                Status = TaskItemStatus.Todo,
                Priority = Priority.Medium,
                CategoryId = personalCategory.Id,
                DueDate = now.AddDays(2)
            },
            new()
            {
                Title = "Annual health checkup",
                Description = "Schedule appointment with primary care physician.",
                Status = TaskItemStatus.Todo,
                Priority = Priority.Critical,
                CategoryId = healthCategory.Id,
                DueDate = now.AddDays(-1)    // Overdue – intentional for demo
            },
            new()
            {
                Title = "Learn Docker & Kubernetes basics",
                Description = "Complete Docker fundamentals course and deploy a sample app.",
                Status = TaskItemStatus.Todo,
                Priority = Priority.Low,
                CategoryId = learningCategory.Id,
                DueDate = now.AddDays(21)
            }
        };

        await context.Tasks.AddRangeAsync(tasks);
        await context.SaveChangesAsync();
    }
}
