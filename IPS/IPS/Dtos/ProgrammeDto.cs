using System.ComponentModel.DataAnnotations;
using IPS.Models;
using System.Text.Json.Serialization;

namespace IPS.Dtos;

public class ProgrammeDto
{
    [MaxLength(255)] public string Id { get; set; } = null!;

    [MaxLength(255)]
    public LocalizedName Name { get; set; } = null!;

    [JsonPropertyName("all_faculties")]
    public ICollection<Faculty> Faculties { get; init; } = new List<Faculty>();

}
