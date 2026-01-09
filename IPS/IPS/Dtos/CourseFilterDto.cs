namespace IPS.Dtos;

public class CourseFilterDto
{
    public int? ScheduleId { get; set; }
    public string? FacultyId { get; set; }
    public string? Term { get; set; }  
    public float? Ects { get; set; }
}
