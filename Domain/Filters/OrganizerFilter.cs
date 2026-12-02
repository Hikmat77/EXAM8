namespace Domain.Filters;

public class OrganizerFilter : PaginationFilter
{
    public string? CompanyName { get; set; }
    public string? ContactEmail { get; set; }
}
