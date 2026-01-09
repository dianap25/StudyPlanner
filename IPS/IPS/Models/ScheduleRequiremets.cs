namespace IPS.Models;

public class ScheduleRequirements
{
    public int Id { get; set; }
    
    public ICollection<Requirement> Requirements { get; init; } = new List<Requirement>();

    
    public Schedule Schedule { get; set; } = null!;
}
