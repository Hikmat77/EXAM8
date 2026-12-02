namespace Domain.Filters;

public class VenueFilter : PaginationFilter
{
    public string? Name { get; set; }
    public string? City { get; set; }
}
