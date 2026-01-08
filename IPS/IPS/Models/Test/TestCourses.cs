namespace IPS.Models.Test;

public static class TestCourses
{
    private static readonly Faculty WeitiFaculty =
        TestFaculties.Faculties.First(f => f.Id == "WEiTI");

    public static IReadOnlyList<Course> Courses { get; } =
    [
        new Course
        {
            Id = "CS101",
            Name = new LocalizedName
            {
                En = "Computer Architecture",
                Pl = "Architektura komputerów"
            },
            Ects = 6,
            FacultyId = "WEiTI",
            Faculty = WeitiFaculty,
            Terms = [ new Term { Name = "2025Z" } ],
            Active = true
        },
        new Course
        {
            Id = "CS102",
            Name = new LocalizedName
            {
                En = "Calculus",
                Pl = "Analiza matematyczna"
            },
            Ects = 5,
            FacultyId = "WEiTI",
            Faculty = WeitiFaculty,
            Terms =
            [
                new Term { Name = "2025Z" },
                new Term { Name = "2025L" }
            ],
            Active = true
        }
    ];
}
