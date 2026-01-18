using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IPS.Models;

public class ScheduleCourse
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public Schedule Schedule { get; set; } = null!;

    [MaxLength(255)] public string CourseId { get; set; } = null!;

    public Course Course { get; set; } = null!;

    public int? CourseGroupId { get; set; }

    [ForeignKey("CourseGroupId")]
    public ProgrammeClass? ProgrammeClass { get; set; }

    public int? NoteId { get; set; }
    public Note? Note { get; set; }
}
