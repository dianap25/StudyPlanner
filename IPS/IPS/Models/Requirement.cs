using System.ComponentModel.DataAnnotations;
namespace IPS.Models;
public class Requirement
{
    public int Id { get; set; }

    [Required] public ProgrammeClass Class { get; set; } = null!;

    [Required]
    public int? Ects { get; set; }

    public int ScheduleId { get; set; }

}
