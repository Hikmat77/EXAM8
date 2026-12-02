using System.ComponentModel.DataAnnotations;

namespace Domain.Filters;

public class PaginationFilter
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public int Skip => (int)Math.Min((long)(Page - 1) * PageSize, int.MaxValue);
}
