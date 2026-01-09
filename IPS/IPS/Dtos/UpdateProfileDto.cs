namespace IPS.Dtos;

public class UpdateProfileDto
{
    public string Name { get; set; } = null!;
    public int SemesterNumber { get; set; }
    public string FacultyId { get; set; } = String.Empty;
    public string ProgrammeId { get; set; } = null!;
}
