using IPS.Controllers;
using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace IPS.Tests;

public class UserControllerTests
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

    private static UserController CreateController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        string authId)
    {
        var controller = new UserController(userManager, context);

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, authId) }, "TestAuth"));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        return controller;
    }

    private static Mock<UserManager<IdentityUser>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<IdentityUser>>();

        return new Mock<UserManager<IdentityUser>>(
            store.Object,
            /* IOptions<IdentityOptions> */ null!,
            /* IPasswordHasher */ null!,
            /* IUserValidator */ null!,
            /* IPasswordValidator */ null!,
            /* ILookupNormalizer */ null!,
            /* IdentityErrorDescriber */ null!,
            /* IServiceProvider */ null!,
            /* ILogger */ null!);
    }

    private static void SeedProgramme(ApplicationDbContext context, string programmeId, string facultyId, int programmeNameId, string programmeNamePl)
    {
        context.LocalizedName.Add(new LocalizedName { Id = programmeNameId, Pl = programmeNamePl, En = programmeNamePl });
        context.Programmes.Add(new Programme { Id = programmeId, FacultyId = facultyId, NameId = programmeNameId });
    }

    [Fact]
    public async Task GetSettings_ReturnsUnauthorized_WhenAuthUserIsNull()
    {
        using var context = CreateInMemoryContext(nameof(GetSettings_ReturnsUnauthorized_WhenAuthUserIsNull));

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync((IdentityUser?)null);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var result = await controller.GetSettings();

        Assert.IsType<UnauthorizedResult>(result.Result);
    }

    [Fact]
    public async Task GetSettings_ReturnsNotFound_WhenUserProfileDoesNotExist()
    {
        using var context = CreateInMemoryContext(nameof(GetSettings_ReturnsNotFound_WhenUserProfileDoesNotExist));

        var authUser = new IdentityUser { Id = "auth-1" };

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(authUser);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var result = await controller.GetSettings();

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetSettings_ReturnsOk_WithProgrammeAndFacultyNames_WhenProgrammeExists()
    {
        using var context = CreateInMemoryContext(nameof(GetSettings_ReturnsOk_WithProgrammeAndFacultyNames_WhenProgrammeExists));
        
        var authUser = new IdentityUser { Id = "auth-1" };
        context.UserProfiles.Add(new User
        {
            Id = 1,
            UserAuthId = "auth-1",
            Name = "Jan",
            SemesterNumber = 3,
            MajorId = "P1"
        });
        
        SeedProgramme(context, programmeId: "P1", facultyId: "1", programmeNameId: 100, programmeNamePl: "Informatyka");
        await context.SaveChangesAsync();

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(authUser);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");
        var result = await controller.GetSettings();
        
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<UpdateProfileDto>(ok.Value);

        Assert.Equal("Jan", dto.Name);
        Assert.Equal(3, dto.SemesterNumber);
        Assert.Equal("Informatyka", dto.ProgrammeId); 
        Assert.Equal("EITI", dto.FacultyId);        
    }

    [Fact]
    public async Task ChangePassword_ReturnsUnauthorized_WhenAuthUserIsNull()
    {
        using var context = CreateInMemoryContext(nameof(ChangePassword_ReturnsUnauthorized_WhenAuthUserIsNull));

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync((IdentityUser?)null);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var result = await controller.ChangePassword(new UserProfileUpdates { Name = "X" });

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task ChangePassword_ReturnsBadRequest_WhenChangePasswordFails()
    {
        using var context = CreateInMemoryContext(nameof(ChangePassword_ReturnsBadRequest_WhenChangePasswordFails));

        var authUser = new IdentityUser { Id = "auth-1" };

        context.UserProfiles.Add(new User
        {
            Id = 1,
            UserAuthId = "auth-1",
            Name = "Jan",
            SemesterNumber = 1
        });
        await context.SaveChangesAsync();

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(authUser);

        userManagerMock
            .Setup(um => um.ChangePasswordAsync(authUser, "old", "new"))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = "Bad", Description = "fail" }));

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var result = await controller.ChangePassword(new UserProfileUpdates
        {
            OldPassword = "old",
            NewPassword = "new"
        });

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(bad.Value);
    }

    [Fact]
    public async Task ChangePassword_UpdatesProfileAndReturnsNoContent_WhenValid()
    {
        using var context = CreateInMemoryContext(nameof(ChangePassword_UpdatesProfileAndReturnsNoContent_WhenValid));

        var authUser = new IdentityUser { Id = "auth-1" };

        context.UserProfiles.Add(new User
        {
            Id = 1,
            UserAuthId = "auth-1",
            Name = "Jan",
            SemesterNumber = 1,
            MajorId = "P1"
        });
        await context.SaveChangesAsync();

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(authUser);

        userManagerMock
            .Setup(um => um.ChangePasswordAsync(authUser, "old", "new"))
            .ReturnsAsync(IdentityResult.Success);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var result = await controller.ChangePassword(new UserProfileUpdates
        {
            Name = "Nowe Imie",
            SemesterNumber = 2,
            ProgrammeId = "P2",
            OldPassword = "old",
            NewPassword = "new"
        });

        Assert.IsType<NoContentResult>(result);

        var updated = await context.UserProfiles.FirstAsync(u => u.UserAuthId == "auth-1");
        Assert.Equal("Nowe Imie", updated.Name);
        Assert.Equal(2, updated.SemesterNumber);
        Assert.Equal("P2", updated.MajorId);
    }

    [Fact]
    public async Task GetFaculties_ReturnsOk_WithItems()
    {
        using var context = CreateInMemoryContext(nameof(GetFaculties_ReturnsOk_WithItems));

        var userManagerMock = CreateUserManagerMock();
        var controller = CreateController(context, userManagerMock.Object, authId: "auth-x");

        var result = await controller.GetFaculties();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetProgrammes_ReturnsOk_AllProgrammes_WhenNoFacultyFilter()
    {
        using var context = CreateInMemoryContext(nameof(GetProgrammes_ReturnsOk_AllProgrammes_WhenNoFacultyFilter));
        
        SeedProgramme(context, programmeId: "P1", facultyId: "1", programmeNameId: 101, programmeNamePl: "Elektronika");
        await context.SaveChangesAsync();

        var userManagerMock = CreateUserManagerMock();
        var controller = CreateController(context, userManagerMock.Object, authId: "auth-x");

        var result = await controller.GetProgrammes(facultyId: null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetProgrammes_ReturnsOk_FilteredByFaculty()
    {
        using var context = CreateInMemoryContext(nameof(GetProgrammes_ReturnsOk_FilteredByFaculty));

        SeedProgramme(context, programmeId: "P1", facultyId: "1", programmeNameId: 102, programmeNamePl: "Informatyka");
        SeedProgramme(context, programmeId: "P2", facultyId: "2", programmeNameId: 103, programmeNamePl: "Chemia");
        await context.SaveChangesAsync();

        var userManagerMock = CreateUserManagerMock();
        var controller = CreateController(context, userManagerMock.Object, authId: "auth-x");

        var result = await controller.GetProgrammes(facultyId: 1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);

        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task UpdateProfile_ReturnsUnauthorized_WhenAuthUserIsNull()
    {
        using var context = CreateInMemoryContext(nameof(UpdateProfile_ReturnsUnauthorized_WhenAuthUserIsNull));

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync((IdentityUser?)null);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var dto = new UpdateProfileDto
        {
            Name = "Jan",
            SemesterNumber = 1,
            FacultyId = "1",
            ProgrammeId = "P1"
        };

        var result = await controller.UpdateProfile(dto);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task UpdateProfile_ReturnsBadRequest_WhenProgrammeFacultyCombinationInvalid()
    {
        using var context = CreateInMemoryContext(nameof(UpdateProfile_ReturnsBadRequest_WhenProgrammeFacultyCombinationInvalid));

        var authUser = new IdentityUser { Id = "auth-1" };

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(authUser);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var dto = new UpdateProfileDto
        {
            Name = "Jan",
            SemesterNumber = 1,
            FacultyId = "1",
            ProgrammeId = "NON_EXISTING"
        };

        var result = await controller.UpdateProfile(dto);

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid programme / faculty combination", bad.Value);
    }

    [Fact]
    public async Task UpdateProfile_CreatesUser_WhenUserProfileDoesNotExist()
    {
        using var context = CreateInMemoryContext(nameof(UpdateProfile_CreatesUser_WhenUserProfileDoesNotExist));
        
        SeedProgramme(context, programmeId: "P1", facultyId: "1", programmeNameId: 110, programmeNamePl: "Informatyka");
        await context.SaveChangesAsync();

        var authUser = new IdentityUser { Id = "auth-1" };

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(authUser);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var dto = new UpdateProfileDto
        {
            Name = "Jan",
            SemesterNumber = 2,
            FacultyId = "1",
            ProgrammeId = "P1"
        };

        var result = await controller.UpdateProfile(dto);

        Assert.IsType<NoContentResult>(result);

        var created = await context.UserProfiles.FirstOrDefaultAsync(u => u.UserAuthId == "auth-1");
        Assert.NotNull(created);
        Assert.Equal("Jan", created!.Name);
        Assert.Equal(2, created.SemesterNumber);
        Assert.Equal("P1", created.MajorId);
    }

    [Fact]
    public async Task UpdateProfile_UpdatesUser_WhenUserProfileExists()
    {
        using var context = CreateInMemoryContext(nameof(UpdateProfile_UpdatesUser_WhenUserProfileExists));

        SeedProgramme(context, programmeId: "P1", facultyId: "1", programmeNameId: 120, programmeNamePl: "Informatyka");

        context.UserProfiles.Add(new User
        {
            Id = 1,
            UserAuthId = "auth-1",
            Name = "Old",
            SemesterNumber = 1,
            MajorId = "P1"
        });

        await context.SaveChangesAsync();

        var authUser = new IdentityUser { Id = "auth-1" };

        var userManagerMock = CreateUserManagerMock();
        userManagerMock
            .Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(authUser);

        var controller = CreateController(context, userManagerMock.Object, authId: "auth-1");

        var dto = new UpdateProfileDto
        {
            Name = "New",
            SemesterNumber = 3,
            FacultyId = "1",
            ProgrammeId = "P1"
        };

        var result = await controller.UpdateProfile(dto);

        Assert.IsType<NoContentResult>(result);

        var updated = await context.UserProfiles.FirstAsync(u => u.UserAuthId == "auth-1");
        Assert.Equal("New", updated.Name);
        Assert.Equal(3, updated.SemesterNumber);
        Assert.Equal("P1", updated.MajorId);
    }
}

