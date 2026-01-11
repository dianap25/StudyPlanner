using System.ComponentModel.DataAnnotations;

namespace IPS.Models;

public class Programme
{
    [MaxLength(255)] public string Id { get; set; } = null!;

    [MaxLength(255)]
    public LocalizedName Name { get; set; } = null!;
    public int NameId { get; set; }

    [MaxLength(255)] public string FacultyId { get; set; } = String.Empty;

    public Faculty Faculty { get; set; } = null!;

}
