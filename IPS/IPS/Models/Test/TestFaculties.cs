namespace IPS.Models.Test;

public static class TestFaculties
{
    public static readonly List<Faculty> Faculties = new()
    {
        new Faculty
        {
            Id = "WEiTI",
            Name = new LocalizedName { En = "-", Pl = "Wydział Elektroniki i Technik Informacyjnych" },
        },
    };
}