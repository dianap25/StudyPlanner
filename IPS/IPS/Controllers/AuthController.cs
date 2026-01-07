using System.Diagnostics.CodeAnalysis;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IPS.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace IPS.Controllers;

[ApiController]
[Route("api/auth")]
[SuppressMessage(
    "Design",
    "CA1515:Consider making public types internal",
    Justification = "ASP.NET Core public API controller"
)]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IConfiguration configuration)
    {
        this._userManager = userManager;
        this._signInManager = signInManager;
        this._configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest? model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }
        
        if (model is null)
        {
            return BadRequest();
        }

        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
        };

        var result = await this._userManager.CreateAsync(user, model.Password).ConfigureAwait(false);

        if (!result.Succeeded)
        {
            return this.BadRequest(result.Errors);
        }

        await this._userManager.AddToRoleAsync(user, "User").ConfigureAwait(false);

        var token = this.GenerateJwtToken(user);
        return this.Ok(new { token });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest? model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }
        
        if (model is null)
        {
            return BadRequest();
        }

        var user = await this._userManager.FindByEmailAsync(model.Email).ConfigureAwait(false);
        if (user == null)
        {
            return this.Unauthorized("Invalid credentials");
        }

        var result = await this._signInManager.CheckPasswordSignInAsync(user, model.Password, false).ConfigureAwait(false);

        if (!result.Succeeded)
        {
            return this.Unauthorized("Invalid credentials");
        }

        var token = this.GenerateJwtToken(user);
        return this.Ok(new { token });
    }

    private string GenerateJwtToken(IdentityUser user)
    {
        var jwtSettings = this._configuration.GetSection("Jwt");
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
