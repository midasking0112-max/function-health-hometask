using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Common;

public class TaskFilter
{
    public string? Search { get; set; }
    public TaskItemStatus? Status { get; set; }
    public Priority? Priority { get; set; }
    public Guid? CategoryId { get; set; }
    public bool OverdueOnly { get; set; } = false;
    public TaskSortBy SortBy { get; set; } = TaskSortBy.CreatedAt;
    public SortDirection SortDir { get; set; } = SortDirection.Desc;

    private int _page = 1;
    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value is < 1 or > 100 ? 10 : value;
    }
}
