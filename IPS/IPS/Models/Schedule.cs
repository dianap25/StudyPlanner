namespace IPS.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

public class Schedule
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public int SemesterNumber { get; set; }

    [Required]
    public DateTime DateCreated { get; set; } = DateTime.Now;

    [Required]
    public int UserId { get; set; }

    public User User { get; set; }

    public List<ScheduleCourse> ScheduleCourses { get; set; } = new();

    public List<Requirement> Requirements { get; set; }


}
