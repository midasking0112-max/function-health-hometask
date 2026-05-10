using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs;

public class UpdateTaskStatusDto
{
    public TaskItemStatus Status { get; set; }
}
