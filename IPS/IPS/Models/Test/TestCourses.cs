namespace IPS.Models.Test;

public static class TestCourses
{
    public static readonly List<Course> Courses = new()
    {
        new Course
        {
            Id = "CS101",
            Name = new LocalizedName { En = "Computer Architecture", Pl = "Architektura komputerów" },
            ECTS = 6,
            FacultyId = "WEiTI",
            Faculty = TestFaculties.Faculties.Find(f => f.Id == "WEiTI"),
            Terms = new List<Term> { new Term { Name = "2025Z" } },
            Active = true,
        },
        new Course
        {
            Id = "CS102",
            Name = new LocalizedName { En = "Calculus", Pl = "Analiza matematyczna" },
            ECTS = 5,
            FacultyId = "WEiTI",
            Faculty = TestFaculties.Faculties.Find(f => f.Id == "WEiTI"),
            Terms = new List<Term> { new Term { Name = "2025Z" }, new Term { Name = "2025L" } },
            Active = true,
        },
    };
}
