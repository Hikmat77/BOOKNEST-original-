namespace Application.DTOs;

public class AuthorDto
{
    public int Id {get; set;}
    public string Fullname {get; set;}=null!;
    public string Country {get; set;}=null!;
    public int BirthYear {get; set;}
    public bool IsActive { get; set; }
}
