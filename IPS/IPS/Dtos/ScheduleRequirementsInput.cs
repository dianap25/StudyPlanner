namespace IPS.Dtos;

public class ScheduleRequirementsInput
{
    public IReadOnlyList<RequirementInput> Requirements { get; init; }
        = Array.Empty<RequirementInput>();
}
