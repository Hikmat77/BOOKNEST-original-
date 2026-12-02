namespace Domain.Filters;

public class AuthorFilter : PaginationParameters
{
    public string? Fullname { get; set; }
    public string? Country { get; set; }
    public bool? IsActive { get; set; }
}
