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
        
        ctx.Courses.RemoveRange(ctx.Courses);
        ctx.Terms.RemoveRange(ctx.Terms);
        ctx.SaveChanges();

        SeedData(ctx); 
        return ctx;
    }

    private void SeedData(ApplicationDbContext ctx)
    {
        var winter = new Term { Name = "Winter" };
        var summer = new Term { Name = "Summer" };

        ctx.Terms.AddRange(winter, summer);

        var cs101 = new Course
        {
            Id = "CS101",
            FacultyId = "1",
            ECTS = 6,
            Active = true,
            Terms = new List<Term> { winter }
        };

        var cs102 = new Course
        {
            Id = "CS102",
            FacultyId = "1",
            ECTS = 5,
            Active = true,
            Terms = new List<Term> { summer }
        };

        var math201 = new Course
        {
            Id = "MATH201",
            FacultyId = "2",
            ECTS = 4,
            Active = true,
            Terms = new List<Term> { winter, summer }
        };

        var ee301 = new Course
        {
            Id = "EE301",
            FacultyId = "3",
            ECTS = 5,
            Active = true,
            Terms = new List<Term> { winter }
        };

        ctx.Courses.AddRange(cs101, cs102, math201, ee301);
        ctx.SaveChanges();
    }


    [Fact]
    public async Task GetCoursesFiltered_NoFilter_ReturnsAll()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_NoFilter_ReturnsAll));
        var service = new CourseService(ctx);
        var filter = new CourseFilterDto();

        var result = await service.GetCoursesFiltered(filter);

        Assert.Equal(4, result.Count);
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByFaculty_ReturnsOnlyThatFaculty()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByFaculty_ReturnsOnlyThatFaculty));
        var service = new CourseService(ctx);
        var filter = new CourseFilterDto
        {
            FacultyId = "1"
        };

        var result = await service.GetCoursesFiltered(filter);

        Assert.All(result, c => Assert.Equal("1", c.FacultyId));
        Assert.Equal(2, result.Count); 
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByTerm_Winter_ReturnsCoursesWithWinter()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByTerm_Winter_ReturnsCoursesWithWinter));
        var service = new CourseService(ctx);
        var filter = new CourseFilterDto
        {
            Term = "Winter"
        };
        
        var result = await service.GetCoursesFiltered(filter);

        Assert.All(result, c => Assert.Contains(c.Terms, t => t.Name == "Winter"));
        Assert.Equal(3, result.Count); 
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByTerm_Summer_ReturnsCoursesWithSummer()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByTerm_Summer_ReturnsCoursesWithSummer));
        var service = new CourseService(ctx);
        var filter = new CourseFilterDto
        {
            Term = "Summer"
        };

        var result = await service.GetCoursesFiltered(filter);

        Assert.All(result, c => Assert.Contains(c.Terms, t => t.Name == "Summer"));
        Assert.Equal(2, result.Count); 
    }

    [Fact]
    public async Task GetCoursesFiltered_FilterByEctsRange_Works()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_FilterByEctsRange_Works));
        var service = new CourseService(ctx);
        var filter = new CourseFilterDto
        {
            MinEcts = 4,
            MaxEcts = 5
        };

        var result = await service.GetCoursesFiltered(filter);

        Assert.All(result, c => Assert.InRange(c.ECTS ?? 0, 4, 5));
    }

    [Fact]
    public async Task GetCoursesFiltered_CombinedFilters_ReturnsIntersection()
    {
        using var ctx = CreateContext(nameof(GetCoursesFiltered_CombinedFilters_ReturnsIntersection));
        var service = new CourseService(ctx);
        var filter = new CourseFilterDto
        {
            FacultyId = "2",
            Term = "Summer",
            MinEcts = 4
        };

        var result = await service.GetCoursesFiltered(filter);

        Assert.Single(result);
        Assert.Equal("MATH201", result[0].Id);
    }
}
