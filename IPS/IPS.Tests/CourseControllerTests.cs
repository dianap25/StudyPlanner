using System.Security.Claims;
using AutoMapper;
using IPS.Controllers;
using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using IPS.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace IPS.Tests;

public class CoursesControllerTests
{
    private static ApplicationDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var ctx = new ApplicationDbContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    private static void SeedUser(ApplicationDbContext context, int userId, string authId)
    {
        context.UserProfiles.Add(new User
        {
            Id = userId,
            Name = $"User {userId}",
            UserAuthId = authId,
            SemesterNumber = 1
        });
    }

    private static CoursesController CreateController(
        ApplicationDbContext context,
        IMapper mapper,
        string authId)
    {
        var courseService = new CourseService(context);
        var scheduleService = new ScheduleService(context, courseService);

        var controller = new CoursesController(mapper, courseService, scheduleService);

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, authId) },
                "TestAuth"));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        return controller;
    }

    private class MapperCapture
    {
        public List<string> ScheduleCourseIds { get; set; } = new();
        public int SourceCount { get; set; }
    }

    private static Mock<IMapper> CreateMapperMock(MapperCapture capture)
    {
        var mapperMock = new Mock<IMapper>();
        
        mapperMock
            .Setup(m => m.Map<List<CourseView>>(
                It.IsAny<object>(),
                It.IsAny<Action<IMappingOperationOptions>>()))
            .Returns((object src, Action<IMappingOperationOptions> optsAction) =>
                MapCoursesWithCapture(capture, src, optsAction));
        
        mapperMock
            .Setup(m => m.Map<List<CourseView>>(
                It.IsAny<object>(),
                It.IsAny<Action<IMappingOperationOptions<object, List<CourseView>>>>()))
            .Returns((object src, Action<IMappingOperationOptions<object, List<CourseView>>> optsAction) =>
            {
                var items = new Dictionary<string, object>();

                var optionsMock = new Mock<IMappingOperationOptions<object, List<CourseView>>>();
                optionsMock.SetupGet(o => o.Items).Returns(items);

                optsAction(optionsMock.Object);

                ApplyCapturedItems(capture, src, items);

                return BuildCourseViews(capture.SourceCount);
            });
        
        mapperMock
            .Setup(m => m.Map<List<CourseView>>(It.IsAny<object>()))
            .Returns((object src) =>
            {
                capture.SourceCount = (src as IEnumerable<Course>)?.Count() ?? 0;
                capture.ScheduleCourseIds = new List<string>();
                return BuildCourseViews(capture.SourceCount);
            });

        return mapperMock;
    }

    private static List<CourseView> MapCoursesWithCapture(
        MapperCapture capture,
        object src,
        Action<IMappingOperationOptions> optsAction)
    {
        var items = new Dictionary<string, object>();

        var optionsMock = new Mock<IMappingOperationOptions>();
        optionsMock.SetupGet(o => o.Items).Returns(items);

        optsAction(optionsMock.Object);

        ApplyCapturedItems(capture, src, items);

        return BuildCourseViews(capture.SourceCount);
    }

    private static void ApplyCapturedItems(MapperCapture capture, object src, Dictionary<string, object> items)
    {
        capture.SourceCount = (src as IEnumerable<Course>)?.Count() ?? 0;

        if (items.TryGetValue("ScheduleCourseIds", out var value) && value is IEnumerable<string> ids)
            capture.ScheduleCourseIds = ids.ToList();
        else
            capture.ScheduleCourseIds = new List<string>();
    }

    private static List<CourseView> BuildCourseViews(int count)
        => Enumerable.Range(0, count).Select(_ => new CourseView()).ToList();

    [Fact]
    public async Task GetCourses_NoScheduleId_PassesEmptyScheduleCourseIdsToMapper_AndReturnsOk()
    {
        const string authId = "auth-1";
        const int currentUserId = 1;

        using var context = CreateInMemoryContext(nameof(GetCourses_NoScheduleId_PassesEmptyScheduleCourseIdsToMapper_AndReturnsOk));

        SeedUser(context, currentUserId, authId);
        await context.SaveChangesAsync();

        var capture = new MapperCapture();
        var mapperMock = CreateMapperMock(capture);

        var controller = CreateController(context, mapperMock.Object, authId);

        var result = await controller.GetCourses(scheduleId: null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var value = Assert.IsAssignableFrom<IEnumerable<CourseView>>(ok.Value);
        
        Assert.Equal(2, capture.SourceCount);
        Assert.Equal(2, value.Count());
        Assert.Empty(capture.ScheduleCourseIds);
    }

    [Fact]
    public async Task GetCourses_WithScheduleId_PassesScheduleCourseIdsToMapper()
    {
        const string authId = "auth-1";
        const int currentUserId = 1;
        const int scheduleId = 10;

        using var context = CreateInMemoryContext(nameof(GetCourses_WithScheduleId_PassesScheduleCourseIdsToMapper));

        SeedUser(context, currentUserId, authId);

        context.Schedules.Add(new Schedule
        {
            Id = scheduleId,
            UserId = currentUserId,
            Name = "S1",
            SemesterNumber = 1
        });
        
        context.ScheduleCourses.AddRange(
            new ScheduleCourse { ScheduleId = scheduleId, CourseId = "CS101" },
            new ScheduleCourse { ScheduleId = scheduleId, CourseId = "CS102" }
        );

        await context.SaveChangesAsync();

        var capture = new MapperCapture();
        var mapperMock = CreateMapperMock(capture);

        var controller = CreateController(context, mapperMock.Object, authId);

        var result = await controller.GetCourses(scheduleId);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var value = Assert.IsAssignableFrom<IEnumerable<CourseView>>(ok.Value);
        
        Assert.Equal(2, capture.SourceCount);
        Assert.Equal(2, value.Count());

        Assert.Equal(2, capture.ScheduleCourseIds.Count);
        Assert.Contains("CS101", capture.ScheduleCourseIds);
        Assert.Contains("CS102", capture.ScheduleCourseIds);
    }

    [Fact]
    public async Task GetCoursesFiltered_WithScheduleId_PassesScheduleCourseIdsToMapper()
    {
        const string authId = "auth-1";
        const int currentUserId = 1;
        const int scheduleId = 20;

        using var context = CreateInMemoryContext(nameof(GetCoursesFiltered_WithScheduleId_PassesScheduleCourseIdsToMapper));

        SeedUser(context, currentUserId, authId);

        context.Schedules.Add(new Schedule
        {
            Id = scheduleId,
            UserId = currentUserId,
            Name = "S1",
            SemesterNumber = 1
        });
        
        context.ScheduleCourses.Add(
            new ScheduleCourse { ScheduleId = scheduleId, CourseId = "CS101" }
        );

        await context.SaveChangesAsync();

        var capture = new MapperCapture();
        var mapperMock = CreateMapperMock(capture);

        var controller = CreateController(context, mapperMock.Object, authId);

        var filter = new CourseFilterDto
        {
            ScheduleId = scheduleId,
            FacultyId = null,
            Term = null,
            Ects = null
        };

        var result = await controller.GetCoursesFiltered(filter);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var value = Assert.IsAssignableFrom<IEnumerable<CourseView>>(ok.Value);

        Assert.NotNull(value);

        Assert.Single(capture.ScheduleCourseIds);
        Assert.Contains("CS101", capture.ScheduleCourseIds);
    }

    [Fact]
    public async Task GetCoursesFiltered_NoScheduleId_PassesEmptyScheduleCourseIdsToMapper()
    {
        const string authId = "auth-1";
        const int currentUserId = 1;

        using var context = CreateInMemoryContext(nameof(GetCoursesFiltered_NoScheduleId_PassesEmptyScheduleCourseIdsToMapper));

        SeedUser(context, currentUserId, authId);
        await context.SaveChangesAsync();

        var capture = new MapperCapture();
        var mapperMock = CreateMapperMock(capture);

        var controller = CreateController(context, mapperMock.Object, authId);

        var filter = new CourseFilterDto
        {
            ScheduleId = null
        };

        var result = await controller.GetCoursesFiltered(filter);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var value = Assert.IsAssignableFrom<IEnumerable<CourseView>>(ok.Value);

        Assert.NotNull(value);
        Assert.Empty(capture.ScheduleCourseIds);
    }
}
