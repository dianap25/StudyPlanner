namespace IPS.Dtos;

public class NoteDto
{
    public int Id { get; set; }
    public string Type { get; set; } = "Normal";
    public string Value { get; set; } = default!;
}
