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

    private static void SeedUser(ApplicationDbContext context, int userId, string authId)
    {
        // Adjust entity/fields if your model differs
        context.Users.Add(new User
        {
            Id = userId,
            Name = $"User {userId}",
            UserAuthId = authId,
            SemesterNumber = 1 
        });
    }

    private static Mock<IMapper> CreateMapperMock()
    {
        var mapperMock = new Mock<IMapper>();

        mapperMock
            .Setup(m => m.Map<List<ScheduleDetails>>(It.IsAny<List<Schedule>>()))
            .Returns((List<Schedule> src) => src.Select(_ => new ScheduleDetails()).ToList());

        mapperMock
            .Setup(m => m.Map<ScheduleDetails>(It.IsAny<Schedule>()))
            .Returns(new ScheduleDetails());

        mapperMock
            .Setup(m => m.Map<List<ScheduleDto>>(It.IsAny<List<Schedule>>()))
            .Returns((List<Schedule> src) => src.Select(_ => new ScheduleDto()).ToList());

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
        string authId)
    {
        var scheduleService = new ScheduleService(context, new CourseService(context));
        var controller = new SchedulesController(context, mapper, scheduleService);

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, authId)
                },
                "TestAuth"));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        return controller;
    }

    [Fact]
    public async Task GetSchedules_ReturnsOnlyCurrentUserSchedules()
    {
        const string authId = "auth-1";     
        const int currentUserId = 1;
        const int otherUserId = 2;

        using var context = CreateInMemoryContext(nameof(GetSchedules_ReturnsOnlyCurrentUserSchedules));

        SeedUser(context, currentUserId, authId);
        SeedUser(context, otherUserId, "auth-2");

        context.Schedules.AddRange(
            new Schedule { Id = 1, UserId = currentUserId, Name = "S1", SemesterNumber = 1 },
            new Schedule { Id = 2, UserId = otherUserId, Name = "S2", SemesterNumber = 2 }
        );
        await context.SaveChangesAsync();

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, authId);

        var result = await controller.GetSchedules();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var value = Assert.IsAssignableFrom<IEnumerable<ScheduleDto>>(okResult.Value);

        Assert.Single(value);
    }

    [Fact]
    public async Task GetScheduleById_ReturnsNotFound_WhenScheduleDoesNotExist()
    {
        using var context = CreateInMemoryContext(nameof(GetScheduleById_ReturnsNotFound_WhenScheduleDoesNotExist));

        SeedUser(context, userId: 1, authId: "1");  
        await context.SaveChangesAsync();           

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, "1");

        var result = await controller.getScheduleById(123);
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task DeleteSchedule_RemovesSchedule_WhenOwnerMatches()
    {
        const string authId = "1";
        const int currentUserId = 1;

        using var context = CreateInMemoryContext(nameof(DeleteSchedule_RemovesSchedule_WhenOwnerMatches));

        SeedUser(context, userId: currentUserId, authId: authId);  

        context.Schedules.Add(new Schedule
        {
            Id = 20,
            UserId = currentUserId,
            Name = "To delete",
            SemesterNumber = 1
        });

        await context.SaveChangesAsync();

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, authId);

        var result = await controller.DeleteSchedule(20);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(context.Schedules);
    }

    [Fact]
    public async Task DeleteSchedule_ReturnsUnauthorized_WhenOwnerDoesNotMatch()
    {
        using var context = CreateInMemoryContext(nameof(DeleteSchedule_ReturnsUnauthorized_WhenOwnerDoesNotMatch));

        SeedUser(context, userId: 1, authId: "1"); 
        SeedUser(context, userId: 2, authId: "2"); 

        context.Schedules.Add(new Schedule
        {
            Id = 30,
            UserId = 2,
            Name = "Not mine",
            SemesterNumber = 1
        });

        await context.SaveChangesAsync();

        var mapperMock = CreateMapperMock();
        var controller = CreateController(context, mapperMock.Object, "1");

        var result = await controller.DeleteSchedule(30);
        Assert.IsType<UnauthorizedResult>(result);
    }


}
