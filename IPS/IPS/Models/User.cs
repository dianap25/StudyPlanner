using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace IPS.Models;

public class User
{
    public int Id { get; set; }
    [MaxLength(255)] public string Name { get; set; } = null!;
    public int? SemesterNumber { get; set; }
    public string? MajorId { get; set; } = null!;
    public Programme? Major { get; set; }
    [MaxLength(255)] public string? UserAuthId { get; set; } = null!;
    public IdentityUser? UserAuth { get; set; }
}
