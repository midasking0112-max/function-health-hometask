namespace TaskManagement.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#6366f1";
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
