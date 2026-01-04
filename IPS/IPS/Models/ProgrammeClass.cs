namespace IPS.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

public class ProgrammeClass
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; }

    public IdentityUser User { get; set; }

}