namespace IPS.Dtos;

public class UpdateProfileDto
{
    public string Name { get; set; }
    public int SemesterNumber { get; set; }
    public string FacultyId { get; set; }
    public string ProgrammeId { get; set; } = null!;
}
