namespace IPS.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

public class ScheduleRequirements
{
    public int Id { get; set; }
    
    public List<Requirement> Requirements { get; set; }

    public Schedule Schedule  { get; set; }

}