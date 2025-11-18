namespace IPS.Models;

public class Course
{
    public string Id { get; set; }
    
    public LocalizedName Name { get; set; }

    public int? ECTS { get; set; }

    public string FacultyId { get; set; }

    public List<string> Terms { get; set; } = new();

}