namespace IPS.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

internal class Schedule
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public required string Name { get; set; } = string.Empty;

    [Required]
    public int SemesterNumber { get; set; }

    [Required]
    public DateTime DateCreated { get; set; } = DateTime.Now;

    [Required]
    [MaxLength(450)]
    public required string UserId { get; set; } = string.Empty;

    public IdentityUser? User { get; set; }
}
