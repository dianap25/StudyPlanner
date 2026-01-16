using System.ComponentModel.DataAnnotations;
namespace IPS.Models;
public class Requirement
{
    public int Id { get; set; }

    [Required] public ProgrammeClass ProgrammeClass { get; set; } = null!;

    [Required]
    public int? Ects { get; set; }

    public int ScheduleId { get; set; }

}
