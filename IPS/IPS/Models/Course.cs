using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace IPS.Models;

public class Course
{
    [JsonPropertyName("id")]
    [MaxLength(255)]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public LocalizedName Name { get; set; } = null!; // set by EF / deserializer

    public int NameId { get; set; }

    [JsonPropertyName("ects_credits_simplified")]
    public float? Ects { get; set; }

    [JsonPropertyName("fac_id")]
    [MaxLength(255)]
    public string FacultyId { get; set; } = string.Empty;

    public Faculty Faculty { get; set; } = null!; 

    [JsonPropertyName("terms")]
    public ICollection<Term> Terms { get; init; } = new List<Term>();

    [JsonPropertyName("is_currently_conducted")]
    public bool Active { get; set; }
    
    public ICollection<ScheduleCourse> ScheduleCourses { get; init; } = new List<ScheduleCourse>();
}
