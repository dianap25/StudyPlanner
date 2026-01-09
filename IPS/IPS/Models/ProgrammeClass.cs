using System.Diagnostics.CodeAnalysis;

namespace IPS.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

public class ProgrammeClass
{
    public int Id { get; set; }

    [Required] [MaxLength(255)] public string Name { get; set; } = null!;

    public IdentityUser User { get; set; } = null!;

}
