namespace Domain.Filters;

public class BookFilter : PaginationParameters
{
    public string? Title { get; set; }
    public int? AuthorId { get; set; }
    public int? GenreId { get; set; }
    public bool? IsActive { get; set; }
}
