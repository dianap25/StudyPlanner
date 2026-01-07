using System.Text.Json.Serialization;
namespace IPS.Models;

public class Faculty
{
    [JsonPropertyName("id")] public string Id { get; set; } = null!;

    [JsonPropertyName("name")]
    public LocalizedName Name { get; set; }
    
    public int NameId { get; set; }

}
