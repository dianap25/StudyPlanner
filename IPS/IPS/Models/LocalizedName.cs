using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace IPS.Models;

public class LocalizedName
{
    public int Id { get; set; }

    [JsonPropertyName("pl")][MaxLength(255)] public string? Pl { get; set; }

    [JsonPropertyName("en")][MaxLength(255)] public string? En { get; set; }

}
