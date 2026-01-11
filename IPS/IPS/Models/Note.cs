namespace IPS.Models;

public class Note
{
    public int Id { get; set; }
    
    public string Type { get; set; } = "Normal";
    
    public string Value { get; set; } = default!;
    
    public ICollection<ScheduleCourse> ScheduleCourses { get; } = new List<ScheduleCourse>();

}
