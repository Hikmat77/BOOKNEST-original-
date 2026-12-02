namespace Domain.Filters;

public class GenreFilter : PaginationParameters
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}
