namespace Domain.Models;

public class Author
{
    public int Id { get; set; }
    public string Fullname { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int BirthYear { get; set; }

    public List<Book> Books { get; set; } = [];
    public bool IsActive { get; set; } = true;
}