using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using IPS.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class CourseServiceTests
{
    private ApplicationDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var ctx = new ApplicationDbContext(options);

        // Clean (generic set works even if DbSet<T> property doesn't exist)
        ctx.Set<Course>().RemoveRange(ctx.Set<Course>());
        ctx.Set<Term>().RemoveRange(ctx.Set<Term>());
        ctx.Set<Faculty>().RemoveRange(ctx.Set<Faculty>());
        ctx.Set<LocalizedName>().RemoveRange(ctx.Set<LocalizedName>());
        ctx.SaveChanges();

        SeedData(ctx);
        return ctx;
    }

    private static LocalizedName Ln(string pl, string en)
        => new LocalizedName { Pl = pl, En = en };

    private void SeedData(ApplicationDbContext ctx)
    {
        // Terms in DB: 2025Z (winter), 2025L (summer)
        var t2025Z = new Term { Name = "2025Z" };
        var t2025L = new Term { Name = "2025L" };
        ctx.AddRange(t2025Z, t2025L);

        // Faculties (Faculty.Name is LocalizedName, En required)
        var f1 = new Faculty { Id = "1", Name = Ln("Informatyka", "Computer Science") };
        var f2 = new Faculty { Id = "2", Name = Ln("Matematyka", "Mathematics") };
        var f3 = new Faculty { Id = "3", Name = Ln("Elektronika", "Electronics") };
        ctx.AddRange(f1, f2, f3);

        // Course names (Course.Name is LocalizedName, plus NameId FK)
        var nCs101 = Ln("Programowanie 1", "Programming 1");
        var nCs102 = Ln("Algorytmy", "Algorithms");
        var nMath201 = Ln("Analiza", "Calculus");
        var nEe301 = Ln("Elektronika 1", "Electronics 1");
        ctx.AddRange(nCs101, nCs102, nMath201, nEe301);

        // Save once so LocalizedName gets generated Ids (NameId)
        ctx.SaveChanges();

        var cs101 = new Course
        {
            Id = "CS101",
            Name = nCs101,
            NameId = nCs101.Id,
            FacultyId = "1",
            ECTS = 6,
            Active = true,
            Terms = new List<Term> { t2025Z }
        };

        var cs102 = new Course
        {
            Id = "CS102",
            Name = nCs102,
            NameId = nCs102.Id,
            FacultyId = "1",
            ECTS = 5,
            Active = true,
            Terms = new List<Term> { t2025L }
        };

        var math201 = new Course
        {
            Id = "MATH201",
            Name = nMath201,
            NameId = nMath201.Id,
            FacultyId = "2",
            ECTS = 4,
            Active = true,
            Terms = new List<Term> { t2025Z, t2025L } // All Year
        };

        var ee301 = new Course
        {
            Id = "EE301",
            Name = nEe301,
            NameId = nEe301.Id,
            FacultyId = "3",
            ECTS = 5,
            Active = true,
            Terms = new List<Term> { t2025Z }
        };

        ctx.AddRange(cs101, cs102, math201, ee301);
        ctx.SaveChanges();
    }

    [Fact]
    public async Task GetCoursesFiltered_NoFilter_ReturnsAll()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_NoFilter_ReturnsAll));
        var service = new CourseService(ctx);

        var result = await service.GetCoursesFiltered(new CourseFilterDto());

        Assert.Equal(4, result.Count);
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByFacultyName_Contains_ReturnsMatching()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByFacultyName_Contains_ReturnsMatching));
        var service = new CourseService(ctx);

        // NOTE: your backend uses FacultyId field as "faculty name query"
        var result = await service.GetCoursesFiltered(new CourseFilterDto { FacultyId = "Informat" });

        Assert.Equal(2, result.Count);
        Assert.All(result, c => Assert.Equal("1", c.FacultyId));
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByTerm_Winter_ReturnsCoursesWithZ()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByTerm_Winter_ReturnsCoursesWithZ));
        var service = new CourseService(ctx);

        var result = await service.GetCoursesFiltered(new CourseFilterDto { Term = "Winter" });

        Assert.Equal(3, result.Count); // CS101, MATH201, EE301
        Assert.All(result, c => Assert.Contains(c.Terms, t => t.Name.EndsWith("Z")));
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByTerm_Summer_ReturnsCoursesWithL()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByTerm_Summer_ReturnsCoursesWithL));
        var service = new CourseService(ctx);

        var result = await service.GetCoursesFiltered(new CourseFilterDto { Term = "Summer" });

        Assert.Equal(2, result.Count); // CS102, MATH201
        Assert.All(result, c => Assert.Contains(c.Terms, t => t.Name.EndsWith("L")));
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByTerm_AllYear_ReturnsCoursesWithBothZandL()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByTerm_AllYear_ReturnsCoursesWithBothZandL));
        var service = new CourseService(ctx);

        var result = await service.GetCoursesFiltered(new CourseFilterDto { Term = "All Year" });

        Assert.Single(result);
        Assert.Equal("MATH201", result[0].Id);
        Assert.Contains(result[0].Terms, t => t.Name.EndsWith("Z"));
        Assert.Contains(result[0].Terms, t => t.Name.EndsWith("L"));
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByEcts_Equals_Works()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByEcts_Equals_Works));
        var service = new CourseService(ctx);

        var result = await service.GetCoursesFiltered(new CourseFilterDto { Ects = 4 });

        Assert.Single(result);
        Assert.Equal("MATH201", result[0].Id);
        Assert.Equal(4, result[0].ECTS);
    }

    [Fact]
    public async Task GetCoursesFiltered_CombinedFilters_ReturnsIntersection()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_CombinedFilters_ReturnsIntersection));
        var service = new CourseService(ctx);

        var filter = new CourseFilterDto
        {
            FacultyId = "Matem", // contains "Matematyka"
            Term = "Summer",
            Ects = 4
        };

        var result = await service.GetCoursesFiltered(filter);

        Assert.Single(result);
        Assert.Equal("MATH201", result[0].Id);
    }
}
