namespace IPS.Models;

public class Programme
{
    public string Id { get; set; }

    public LocalizedName Name { get; set; }
    public int NameId { get; set; }

    public string FacultyId { get; set; }

    public Faculty Faculty { get; set; }

}
