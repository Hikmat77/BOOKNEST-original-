namespace Application.DTOs;

public class UpdateBookDto
{
    public string Title {get; set;}=null!;
    public int PublishedYear {get; set;}
    public int TotalCopies {get; set;}
    public bool IsActive { get; set; } = true;
    public List<int> GenreIds { get; set; } = [];
}
