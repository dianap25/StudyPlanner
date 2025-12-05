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

public class SchedulesControllerTests
{
    private static ApplicationDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new ApplicationDbContext(options);
    }

    private static Mock<IMapper> CreateMapperMock()
    {
        var mapperMock = new Mock<IMapper>();

        mapperMock
            .Setup(m => m.Map<List<ScheduleDetails>>(It.IsAny<List<Schedule>>() ))
            .Returns((List<Schedule> src) =>
                src.Select(_ => new ScheduleDetails()).ToList());

        mapperMock
            .Setup(m => m.Map<ScheduleDetails>(It.IsAny<Schedule>()))
            .Returns(new ScheduleDetails());

        mapperMock
            .Setup(m => m.Map<List<ScheduleDto>>(It.IsAny<List<Schedule>>() ))
            .Returns((List<Schedule> src) =>
                src.Select(_ => new ScheduleDto()).ToList());

        mapperMock
            .Setup(m => m.Map<ScheduleDto>(It.IsAny<Schedule>()))
            .Returns(new ScheduleDto());

        mapperMock
            .Setup(m => m.Map<Schedule>(It.IsAny<ScheduleInput>()))
            .Returns(new Schedule
            {
                Name = "Test schedule",
                SemesterNumber = 1
            });

        return mapperMock;
    }

    private static SchedulesController CreateController(
        ApplicationDbContext context,
        IMapper mapper,
        string userId)
    {
        var scheduleService = new ScheduleService(context, new CourseService());

        var controller = new SchedulesController(context, mapper, scheduleService);

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                },
                "TestAuth"));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        return controller;
    }

    [Fact]
    public async Task GetSchedules_ReturnsOnlyCurrentUserSchedules()
    {
        const string currentUserId = "user-1";
        const string otherUserId = "user-2";

        using var context = CreateInMemoryContext(nameof(GetSchedules_ReturnsOnlyCurrentUserSchedules));

        context.Schedules.AddRange(
            new Schedule { Id = 1, UserId = currentUserId, Name = "S1", SemesterNumber = 1 },
            new Schedule { Id = 2, UserId = otherUserId, Name = "S2", SemesterNumber = 2 }
        );
        await context.SaveChangesAsync();

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, currentUserId);

        var result = await controller.GetSchedules();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var value = Assert.IsAssignableFrom<IEnumerable<ScheduleDto>>(okResult.Value);

        Assert.Single(value);
    }

    [Fact]
    public async Task GetScheduleById_ReturnsNotFound_WhenScheduleDoesNotExist()
    {
        using var context = CreateInMemoryContext(nameof(GetScheduleById_ReturnsNotFound_WhenScheduleDoesNotExist));
        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, "user-1");

        var result = await controller.getScheduleById(123);
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetScheduleById_ReturnsUnauthorized_WhenScheduleBelongsToAnotherUser()
    {
        const string currentUserId = "user-1";
        const string otherUserId = "user-2";

        using var context = CreateInMemoryContext(nameof(GetScheduleById_ReturnsUnauthorized_WhenScheduleBelongsToAnotherUser));

        context.Schedules.Add(new Schedule
        {
            Id = 10,
            UserId = otherUserId,
            Name = "Foreign schedule",
            SemesterNumber = 1
        });
        await context.SaveChangesAsync();

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, currentUserId);

        var result = await controller.getScheduleById(10);
        Assert.IsType<UnauthorizedResult>(result.Result);
    }

    [Fact]
    public async Task CopySchedule_CreatesCopyForCurrentUser()
    {
        const string currentUserId = "user-1";

        using var context = CreateInMemoryContext(nameof(CopySchedule_CreatesCopyForCurrentUser));

        var original = new Schedule
        {
            Id = 5,
            UserId = currentUserId,
            Name = "Original",
            SemesterNumber = 2,
            DateCreated = DateTime.UtcNow.AddDays(-1)
        };

        context.Schedules.Add(original);
        await context.SaveChangesAsync();

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, currentUserId);

        var result = await controller.CopySchedule(5);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(SchedulesController.getScheduleById), created.ActionName);

        var all = await context.Schedules.OrderBy(s => s.Id).ToListAsync();
        Assert.Equal(2, all.Count);

        var copy = all.Single(s => s.Id != original.Id);
        Assert.Equal("Original (Copy)", copy.Name);
        Assert.Equal(original.SemesterNumber, copy.SemesterNumber);
        Assert.Equal(currentUserId, copy.UserId);
    }

    [Fact]
    public async Task DeleteSchedule_RemovesSchedule_WhenOwnerMatches()
    {
        const string currentUserId = "user-1";

        using var context = CreateInMemoryContext(nameof(DeleteSchedule_RemovesSchedule_WhenOwnerMatches));

        context.Schedules.Add(new Schedule
        {
            Id = 20,
            UserId = currentUserId,
            Name = "To delete",
            SemesterNumber = 1
        });
        await context.SaveChangesAsync();

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, currentUserId);

        var result = await controller.DeleteSchedule(20);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(context.Schedules);
    }

    [Fact]
    public async Task DeleteSchedule_ReturnsUnauthorized_WhenOwnerDoesNotMatch()
    {
        using var context = CreateInMemoryContext(nameof(DeleteSchedule_ReturnsUnauthorized_WhenOwnerDoesNotMatch));

        context.Schedules.Add(new Schedule
        {
            Id = 30,
            UserId = "other-user",
            Name = "Not mine",
            SemesterNumber = 1
        });
        await context.SaveChangesAsync();

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, "current-user");

        var result = await controller.DeleteSchedule(30);
        Assert.IsType<UnauthorizedResult>(result);
    }
}
