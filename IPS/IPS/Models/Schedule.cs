using System.ComponentModel.DataAnnotations;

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

    public ICollection<ScheduleCourse> ScheduleCourses { get; set; }
        = new List<ScheduleCourse>();

    public ICollection<Requirement> Requirements { get; set; }
        = new List<Requirement>();
}
