using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IPS.Data;
using IPS.Models.Auth;
using IPS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace IPS.Controllers;

[ApiController]
[Route("api/auth")]

public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;
    private readonly UsosService _usosService;


    public AuthController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IConfiguration configuration, ApplicationDbContext context, UsosService usosService)
    {
        this._userManager = userManager;
        this._signInManager = signInManager;
        this._configuration = configuration;
        this._context = context;
        this._usosService = usosService;
        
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

        var token = await GenerateJwtToken(user).ConfigureAwait(false);;
        Console.WriteLine(token);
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

        var token = await GenerateJwtToken(user).ConfigureAwait(false);
        return this.Ok(new { token });
    }

    private async Task<string> GenerateJwtToken(IdentityUser user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var keyValue = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT key not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyValue));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var roles = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
        
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(ClaimTypes.NameIdentifier, user.Id), 
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
        };
        
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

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
    
    [HttpDelete("delete")]
    [Authorize]
    public async Task<IActionResult> DeleteMe()
    {
        var userAuthId =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userAuthId))
        {
            return Unauthorized();
        }

        var identityUser = await _userManager.FindByIdAsync(userAuthId).ConfigureAwait(false);
        if (identityUser is null)
        {
            return NotFound();
        }

        await using var tx = await _context.Database.BeginTransactionAsync().ConfigureAwait(false);
        
        var profile = await _context.UserProfiles
            .SingleOrDefaultAsync(u => u.UserAuthId == userAuthId)
            .ConfigureAwait(false);

        if (profile is not null)
        {
            _context.UserProfiles.Remove(profile);
            await _context.SaveChangesAsync().ConfigureAwait(false);
        }
        
        var deleteResult = await _userManager.DeleteAsync(identityUser).ConfigureAwait(false);
        if (!deleteResult.Succeeded)
        {
            await tx.RollbackAsync().ConfigureAwait(false);
            return BadRequest(deleteResult.Errors);
        }

        await tx.CommitAsync().ConfigureAwait(false);
        return NoContent();
    }

    [HttpGet("usos/login")]
    public async Task<IActionResult> LoginUsos()
    {
        var token = await _usosService.GetRequestTokenAsync();

        HttpContext.Session.SetString("usos_secret", token.Secret);

        return Redirect(
            $"{_configuration["Usos:BaseUrl"]}/services/oauth/authorize?oauth_token={token.Token}"
        );
        }

    [HttpGet("usos/callback")]
    public async Task<IActionResult> UsosCallback(
            [FromQuery(Name = "oauth_token")] string oauthToken,
            [FromQuery(Name = "oauth_verifier")] string oauthVerifier)
    {


        var secret = HttpContext.Session.GetString("usos_secret")!;
        
        var access  =  await _usosService.GetAccessTokenAsync(
            oauthToken,
            oauthVerifier,
            secret
        );
        

        if (access != null)
        {

            var usosUser = await _usosService.GetUserAsync(access);

            var identityUser = await _userManager.FindByNameAsync($"usos{usosUser.Id}");

            if (identityUser == null)
            {
                identityUser = new IdentityUser
                {
                    UserName = $"usos{usosUser.Id}",
                    Email = usosUser.Email
                };

                var createResult = await _userManager.CreateAsync(identityUser);
                if (!createResult.Succeeded)
                {
                    return BadRequest(createResult.Errors);
                }

                var roleResult = await _userManager.AddToRoleAsync(identityUser, "UsosUser");
                if (!roleResult.Succeeded)
                {
                    return BadRequest(roleResult.Errors);
                }
            }

            var user = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.UserAuthId == identityUser.Id);

            if (user == null)
            {
                user = new Models.User
                {
                    UserAuthId = identityUser.Id,
                    Name = usosUser.FirstName + " " + usosUser.LastName
                };

                _context.UserProfiles.Add(user);
                await _context.SaveChangesAsync();
            }

            var token = await GenerateJwtToken(identityUser);
            
            var feBase = _configuration["Frontend:BaseUrl"];
            return Redirect($"{feBase}/usos-login-success?token={token}");
        }
        return Unauthorized();
    }
    
}
