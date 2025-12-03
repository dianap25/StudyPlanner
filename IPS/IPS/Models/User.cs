namespace IPS.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int? SemesterNumber { get; set; }
    public string MajorId { get; set; } = null!;

    public string UserAuthId { get; set; } = null!;
}
