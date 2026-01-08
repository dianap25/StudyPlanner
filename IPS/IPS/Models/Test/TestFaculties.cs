namespace IPS.Models.Test;

public static class TestFaculties
{
    public static IReadOnlyList<Faculty> Faculties { get; } =
    [
        new Faculty
        {
            Id = "WEiTI",
            Name = new LocalizedName
            {
                En = "-",
                Pl = "Wydział Elektroniki i Technik Informacyjnych"
            }
        }
    ];
}
