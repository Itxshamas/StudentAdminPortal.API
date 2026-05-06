using StudentAdminPortal.API.Model;

public class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Contact { get; set; } = string.Empty;

    public string ProfileImage { get; set; } = string.Empty;

    public int GenderId { get; set; }

    public Gender? Gender { get; set; }

    public Address? Address { get; set; }
}