namespace IPS.Dtos;

public class UserProfileUpdates
{
    public string? Name { get; set; }
    public int? SemesterNumber { get; set; }
    public string? FacultyId { get; set; }
    public string? ProgrammeId { get; set; } = null!;
    public string? OldPassword { get; set; }
    public string? NewPassword { get; set; }
}
