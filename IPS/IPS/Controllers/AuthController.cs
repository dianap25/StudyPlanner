using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IPS.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

[ApiController]
[Route("api/auth/")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> userManager;
    private readonly SignInManager<IdentityUser> signInManager;
    private readonly IConfiguration configuration;

    public AuthController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IConfiguration configuration)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
        };

        var result = await this.userManager.CreateAsync(user, model.Password).ConfigureAwait(false);

        if (!result.Succeeded)
        {
            return this.BadRequest(result.Errors);
        }

        await this.userManager.AddToRoleAsync(user, "User").ConfigureAwait(false);

        var token = this.GenerateJwtToken(user);
        return this.Ok(new { token });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var user = await this.userManager.FindByEmailAsync(model.Email).ConfigureAwait(false);
        if (user == null)
        {
            return this.Unauthorized("Invalid credentials");
        }

        var result = await this.signInManager.CheckPasswordSignInAsync(user, model.Password, false).ConfigureAwait(false);

        if (!result.Succeeded)
        {
            return this.Unauthorized("Invalid credentials");
        }

        var token = this.GenerateJwtToken(user);
        return this.Ok(new { token });
    }

    private string GenerateJwtToken(IdentityUser user)
    {
        var jwtSettings = this.configuration.GetSection("Jwt");
        var keyValue = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT key not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyValue));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        return NoContent();
    }
}
