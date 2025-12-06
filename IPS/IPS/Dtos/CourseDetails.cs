namespace IPS.Dtos;
public class CourseDetails
{
    public string Id { get; set; }

    public string Name { get; set; }

    public float ECTS { get; set; }

    public string Faculty { get; set; }

    public List<string> Terms { get; set; }

}