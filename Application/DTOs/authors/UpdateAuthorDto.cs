namespace Application.DTOs;

public class UpdateAuthorDto
{
    public string Fullname {get; set;}=null!;
    public string Country {get; set;}=null!;
    public int BirthYear {get; set;}
    public bool IsActive { get; set; } = true;
}
