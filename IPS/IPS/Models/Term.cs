namespace IPS.Models;
using System.Text.Json.Serialization;

public class Term
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
}
