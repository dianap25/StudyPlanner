using System.Text.Json.Serialization;
namespace IPS.Models;

public class LocalizedName
{
    public int Id { get; set; }

    [JsonPropertyName("pl")]
    public string Pl { get; set; }

    [JsonPropertyName("en")]
    public string En { get; set; }

}
