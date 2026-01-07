namespace IPS.Dtos;

public class CourseDetails
{
    public string Id { get; set; } = String.Empty;

    public string Name { get; set; } = String.Empty;

    public float Ects { get; set; } 

    public string Faculty { get; set; } = String.Empty;

    public List<string> Terms { get; set; } = new List<string>();

}
