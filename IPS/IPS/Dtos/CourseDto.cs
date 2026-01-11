namespace IPS.Dtos;
using System.Text.Json.Serialization;
using IPS.Models;

public class TermDto
{
    [JsonPropertyName("id")]
    public string Name { get; set; } = null!;
}

public class CourseDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    [JsonPropertyName("name")]
    public LocalizedName Name { get; set; } = null!;

    [JsonPropertyName("ects_credits_simplified")]
    public float? Ects { get; set; }

    [JsonPropertyName("fac_id")]
    public string FacultyId { get; set; } = null!;

    [JsonPropertyName("terms")]
    public ICollection<TermDto> Terms { get; private set; } = new List<TermDto>();

    [JsonPropertyName("is_currently_conducted")]
    public bool Active { get; set; }
}
