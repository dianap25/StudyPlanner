using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using IPS.Data;
using IPS.Models;
using Microsoft.EntityFrameworkCore;
using IPS.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IPS.Controllers;

[ApiController]
[Route("api/")]
[SuppressMessage(
    "Design",
    "CA1515:Consider making public types internal",
    Justification = "ASP.NET Core public API controller"
)]
public class UserController : ControllerBase
{

    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public UserController(UserManager<IdentityUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [HttpGet("settings")]
    [Authorize]
    public async Task<ActionResult<UpdateProfileDto>> GetSettings()
    {
        var user = await _userManager.GetUserAsync(User).ConfigureAwait(false);
        if (user == null)
        {
            return Unauthorized();
        }

        var userProfile = await _context.Users
            .FirstOrDefaultAsync(u => u.UserAuthId == user.Id)
            .ConfigureAwait(false);

        if (userProfile == null)
        {
            return NotFound();
        }

        var programme = await _context.Programmes.FirstOrDefaultAsync(p => p.Id == userProfile.MajorId);
        var programmeName = String.Empty;
        var facultyName = String.Empty;
        if (programme != null)
        {
            var programmeLocalized = await _context.LocalizedName
                .FirstOrDefaultAsync(l => l.Id == programme.NameId)
                .ConfigureAwait(false);

            programmeName = programmeLocalized?.Pl ?? string.Empty;
            var faculty = await _context.Faculties
                .FirstOrDefaultAsync(f => f.Id == programme.FacultyId)
                .ConfigureAwait(false);

            if (faculty is not null)
            {
                var facultyLocalized = await _context.LocalizedName
                    .FirstOrDefaultAsync(l => l.Id == faculty.NameId)
                    .ConfigureAwait(false);

                facultyName = facultyLocalized?.Pl ?? string.Empty;
            }
        }

        var dto = new UpdateProfileDto
        {
            Name = userProfile.Name,
            SemesterNumber = userProfile.SemesterNumber ?? 1,
            ProgrammeId = programmeName,
            FacultyId = facultyName
        };
        return Ok(dto);
    }

    [HttpPost("settings")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] UserProfileUpdates? dto)
    {
        if (dto is null)
            return BadRequest(); 
        var user = await _userManager.GetUserAsync(User).ConfigureAwait(false);
        if (user == null)
            return Unauthorized();

        var isPasswordChangeRequested =
            !string.IsNullOrWhiteSpace(dto.OldPassword) ||
            !string.IsNullOrWhiteSpace(dto.NewPassword);

        if (isPasswordChangeRequested)
        {
            if (string.IsNullOrWhiteSpace(dto.OldPassword) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                ModelState.AddModelError("Password", "Both OldPassword and NewPassword are required to change password.");
                return ValidationProblem(ModelState);
            }

            var result = await _userManager
                .ChangePasswordAsync(user, dto.OldPassword!, dto.NewPassword!)
                .ConfigureAwait(false);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

        }

        var userProfile = await _context.Users
            .FirstOrDefaultAsync(u => u.UserAuthId == user.Id)
            .ConfigureAwait(false);

        if (userProfile == null)
            return NotFound("User profile not found.");

        if (!string.IsNullOrWhiteSpace(dto.Name))
            userProfile.Name = dto.Name;

        if (dto.SemesterNumber.HasValue)
        {
            if (dto.SemesterNumber <= 0)
            {
                ModelState.AddModelError("SemesterNumber", "SemesterNumber must be positive.");
                return ValidationProblem(ModelState);
            }
            userProfile.SemesterNumber = dto.SemesterNumber.Value;
        }
        if (!string.IsNullOrWhiteSpace(dto.ProgrammeId))
            userProfile.MajorId = dto.ProgrammeId;

        await _context.SaveChangesAsync().ConfigureAwait(false);
        return NoContent();
    }


    [HttpGet("faculties")]
    public async Task<ActionResult<IEnumerable<object>>> GetFaculties()
    {
        var faculties = await _context.Faculties
            .Select(f => new
            {
                f.Id,
                Name = _context.LocalizedName
                    .Where(l => l.Id == f.NameId)
                    .Select(l => l.Pl)
                    .FirstOrDefault() ?? string.Empty
            }).ToListAsync();

        return Ok(faculties);
    }

    [HttpGet("programmes")]
    public async Task<ActionResult<IEnumerable<object>>> GetProgrammes([FromQuery] int? facultyId)
    {
        var query = _context.Programmes.AsQueryable();

        if (facultyId.HasValue)
        {
            var facultyIdStr = facultyId.Value.ToString(CultureInfo.InvariantCulture);
            query = query.Where(p => p.FacultyId == facultyIdStr);
        }

        var programmes = await query
            .Select(p => new
            {
                p.Id,
                Name = _context.LocalizedName
                    .Where(l => l.Id == p.NameId)
                    .Select(l => l.Pl)
                    .FirstOrDefault() ?? string.Empty, 
                p.FacultyId
            })
            .ToListAsync();

        return Ok(programmes);
    }


    [HttpPost("select-faculty-programme")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto? dto)
    {
        if (dto is null)
            return BadRequest();
        
        var authUser = await _userManager.GetUserAsync(User).ConfigureAwait(false);
        if (authUser == null)
        {
            return Unauthorized();
        }

        var programme = await _context.Programmes
            .FirstOrDefaultAsync(p => p.Id == dto.ProgrammeId && p.FacultyId == dto.FacultyId)
            .ConfigureAwait(false);

        if (programme == null)
        {
            return BadRequest("Invalid programme / faculty combination");
        }


        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.UserAuthId == authUser.Id);

        if (user == null)
        {
            user = new User
            {
                UserAuthId = authUser.Id,
                Name = dto.Name,
                SemesterNumber = dto.SemesterNumber,
                MajorId = dto.ProgrammeId
            };
            _context.Users.Add(user);
        }
        else
        {
            user.Name = dto.Name;
            user.SemesterNumber = dto.SemesterNumber;
            user.MajorId = dto.ProgrammeId;
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

}

