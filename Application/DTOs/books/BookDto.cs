namespace Application.DTOs;

public class BookDto
{
    public int Id {get; set;}
    public string Title {get; set;}=null!;
    public int PublishedYear {get; set;}
    public int TotalCopies {get; set;}
    public int AuthorId {get; set;}
    public bool IsActive { get; set; }
    public List<GenreDto> Genres { get; set; } = [];
}
