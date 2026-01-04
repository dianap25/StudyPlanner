namespace IPS.Models;

public class ScheduleCourse
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public Schedule Schedule { get; set; }

    public string CourseId { get; set; }

    public Course Course { get; set; }

    public int? CourseGroupId { get; set; }

    public int? NoteId { get; set; }
    public Note? Note { get; set; } 
}
