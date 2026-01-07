namespace IPS.Models;
using System.Text.Json.Serialization;

public class Course
{
    [JsonPropertyName("id")] public string Id { get; set; } = null!;

    [JsonPropertyName("name")]
    public LocalizedName Name { get; set; }
    public int NameId { get; set; }

    [JsonPropertyName("ects_credits_simplified")]
    public float? Ects { get; set; }

    [JsonPropertyName("fac_id")]
    public string FacultyId { get; set; }

    public Faculty Faculty { get; set; }

    [JsonPropertyName("terms")]
    public List<Term> Terms { get; set; } = new();

    [JsonPropertyName("is_currently_conducted")]
    public bool Active { get; set; }

    public List<ScheduleCourse> ScheduleCourses { get; set; }

}
