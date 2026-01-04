using System.Text.Json.Serialization;
namespace IPS.Models;

public class Faculty
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public LocalizedName Name { get; set; }
    
    public int NameId { get; set; }

}
