using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace IPS.Models;

public class Faculty
{
    [JsonPropertyName("id")][MaxLength(255)] public string Id { get; set; } = null!;

    [JsonPropertyName("name")] public LocalizedName Name { get; set; } = null!;
    
    public int NameId { get; set; }

}
