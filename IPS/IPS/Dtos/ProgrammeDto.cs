using System.ComponentModel.DataAnnotations;
using IPS.Models;

namespace IPS.Dtos;

public class ProgrammeDto
{
    [MaxLength(255)] public string Id { get; set; } = null!;

    [MaxLength(255)]
    public LocalizedName Name { get; set; } = null!;

    public ICollection<Faculty> Faculties { get; init; } = new List<Faculty>();

}
