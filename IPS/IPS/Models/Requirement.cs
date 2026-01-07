namespace IPS.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

public class Requirement
{
    public int Id { get; set; }
    
    [Required]
    public ProgrammeClass Class  { get; set; }

    [Required]
    public int? Ects { get; set; }

    public int ScheduleId { get; set; }

}
