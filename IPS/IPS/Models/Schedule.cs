using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace IPS.Models;

public class Schedule
{
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [Required]
    public int SemesterNumber { get; set; }

    [Required]
    public DateTime DateCreated { get; set; } = DateTime.Now;

    [Required]
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    [SuppressMessage(
        "Usage",
        "CA2227:Collection properties should be read only",
        Justification = "EF Core requires a setter for relationship materialization.")]
    public ICollection<ScheduleCourse> ScheduleCourses { get; set; }
        = new List<ScheduleCourse>();

    [SuppressMessage(
        "Usage",
        "CA2227:Collection properties should be read only",
        Justification = "EF Core requires a setter for relationship materialization.")]
    public ICollection<Requirement> Requirements { get; set; }
        = new List<Requirement>();
}
