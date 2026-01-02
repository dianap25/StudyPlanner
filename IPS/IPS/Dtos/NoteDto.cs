namespace IPS.Dtos;

public class NoteDto
{
    public int ScheduleId { get; set; }
    public string CourseId { get; set; }
    public string Type { get; set; } = "Normal";
    public string Value { get; set; } = default!;
}
