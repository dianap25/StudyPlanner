using System.Security.Claims;
using IPS.Controllers;
using IPS.Data;
using IPS.Services;
using IPS.Models.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace IPS.Tests;

public class AuthControllerTests
{
    private static IConfiguration CreateTestConfiguration()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "THIS_IS_A_TEST_KEY_CHANGE_ME_32_CHARS_MIN",
            ["Jwt:Issuer"] = "test-issuer",
            ["Jwt:Audience"] = "test-audience",
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }

    private static Mock<UserManager<IdentityUser>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<IdentityUser>>();

        return new Mock<UserManager<IdentityUser>>(
            store.Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<SignInManager<IdentityUser>> CreateSignInManagerMock(UserManager<IdentityUser> userManager)
    {
        var contextAccessor = new Mock<IHttpContextAccessor>();
        contextAccessor.SetupGet(a => a.HttpContext).Returns(new DefaultHttpContext());

        var userClaimsFactory = new Mock<IUserClaimsPrincipalFactory<IdentityUser>>();

        return new Mock<SignInManager<IdentityUser>>(
            userManager,
            contextAccessor.Object,
            userClaimsFactory.Object,
            null!, null!, null!, null!);
    }

    private static ApplicationDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: $"ips-tests-{Guid.NewGuid()}")
            .Options;

        return new ApplicationDbContext(options);
    }

    private static AuthController CreateController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IConfiguration configuration,
        ApplicationDbContext context,
        UsosService usosService,
        ClaimsPrincipal? principal = null)
    {
        var controller = new AuthController(userManager, signInManager, configuration, context, usosService);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = principal ?? new ClaimsPrincipal(new ClaimsIdentity())
            }
        };

        return controller;
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenModelStateInvalid()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);
        controller.ModelState.AddModelError("Email", "Required");

        var result = await controller.Register(new RegisterRequest { Email = "", Password = "x" });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenModelIsNull()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);

        var result = await controller.Register(null);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenCreateAsyncFails()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        um.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = "Bad", Description = "fail" }));

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);

        var result = await controller.Register(new RegisterRequest { Email = "a@a.com", Password = "Pass123!" });

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(bad.Value);
    }

    [Fact]
    public async Task Register_ReturnsOk_WithToken_WhenSuccess()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        um.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        um.Setup(x => x.AddToRoleAsync(It.IsAny<IdentityUser>(), "User"))
            .ReturnsAsync(IdentityResult.Success);

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);

        var result = await controller.Register(new RegisterRequest { Email = "a@a.com", Password = "Pass123!" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);

        var tokenProp = ok.Value!.GetType().GetProperty("token");
        Assert.NotNull(tokenProp);

        var token = tokenProp!.GetValue(ok.Value) as string;
        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.Contains(".", token);

        um.Verify(x => x.AddToRoleAsync(It.IsAny<IdentityUser>(), "User"), Times.Once);
    }

    [Fact]
    public async Task Login_ReturnsBadRequest_WhenModelStateInvalid()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);
        controller.ModelState.AddModelError("Email", "Required");

        var result = await controller.Login(new LoginRequest { Email = "", Password = "x" });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Login_ReturnsBadRequest_WhenModelIsNull()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);

        var result = await controller.Login(null);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenUserNotFound()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        um.Setup(x => x.FindByEmailAsync("a@a.com"))
            .ReturnsAsync((IdentityUser?)null);

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);

        var result = await controller.Login(new LoginRequest { Email = "a@a.com", Password = "Pass123!" });

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal("Invalid credentials", unauthorized.Value);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenPasswordInvalid()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        var user = new IdentityUser { Id = "u1", Email = "a@a.com", UserName = "a@a.com" };

        um.Setup(x => x.FindByEmailAsync("a@a.com"))
            .ReturnsAsync(user);

        sm.Setup(x => x.CheckPasswordSignInAsync(user, "bad", false))
            .ReturnsAsync(SignInResult.Failed);

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);

        var result = await controller.Login(new LoginRequest { Email = "a@a.com", Password = "bad" });

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal("Invalid credentials", unauthorized.Value);
    }

    [Fact]
    public async Task Login_ReturnsOk_WithToken_WhenSuccess()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        await using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        var user = new IdentityUser { Id = "u1", Email = "a@a.com", UserName = "a@a.com" };

        um.Setup(x => x.FindByEmailAsync("a@a.com"))
            .ReturnsAsync(user);

        sm.Setup(x => x.CheckPasswordSignInAsync(user, "Pass123!", false))
            .ReturnsAsync(SignInResult.Success);

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object);

        var result = await controller.Login(new LoginRequest { Email = "a@a.com", Password = "Pass123!" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);

        var tokenProp = ok.Value!.GetType().GetProperty("token");
        Assert.NotNull(tokenProp);

        var token = tokenProp!.GetValue(ok.Value) as string;
        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.Contains(".", token);
    }

    [Fact]
    public void Logout_ReturnsNoContent()
    {
        var cfg = CreateTestConfiguration();
        var um = CreateUserManagerMock();
        var sm = CreateSignInManagerMock(um.Object);
        using var db = CreateInMemoryDb();
        var usos = new Mock<UsosService>();

        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, "u1") },
            authenticationType: "TestAuth"));

        var controller = CreateController(um.Object, sm.Object, cfg, db, usos.Object, principal);

        var result = controller.Logout();

        Assert.IsType<NoContentResult>(result);
    }
}
