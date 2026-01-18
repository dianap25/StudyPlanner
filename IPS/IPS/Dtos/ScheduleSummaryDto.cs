namespace IPS.Dtos;

public class ScheduleSummaryDto
{
    public int ProgrammeClassId { get; set; }
    public string ProgrammeClassName { get; set; } = null!;
    public float RequiredEcts { get; set; }
    public float SumEcts { get; set; }
    public bool IsRequirementMet { get; set; }
}