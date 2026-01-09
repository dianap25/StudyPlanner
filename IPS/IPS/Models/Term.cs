namespace IPS.Models;
using System.Text.Json.Serialization;

public class Term
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    
    public ICollection<Course> Courses { get; init; } = new List<Course>();
}
