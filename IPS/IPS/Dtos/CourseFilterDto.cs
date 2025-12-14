namespace IPS.Dtos;

public class CourseFilterDto
{
    public string? FacultyId { get; set; }
    public string? Term { get; set; }  
    public float? MinEcts { get; set; }
    public float? MaxEcts { get; set; }
}
