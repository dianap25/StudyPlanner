using IPS.Data;
using IPS.Models;
using Microsoft.EntityFrameworkCore;

namespace IPS.Controllers;

using IPS.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/")]
public class UserController : ControllerBase
{

    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public UserController(UserManager<IdentityUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [HttpPost("settings/change-password")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePassword dto)
    {
        var user = await this._userManager.GetUserAsync(this.User).ConfigureAwait(false);
        if (user == null)
        {
            return this.Unauthorized();
        }

        var result = await this._userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword).ConfigureAwait(false);

        if (!result.Succeeded)
        {
            return this.BadRequest(result.Errors);
        }

        return this.NoContent();
    }

    [HttpGet("faculties")]
    public async Task<ActionResult<IEnumerable<object>>> GetFaculties()
    {
        var faculties = await _context.Faculties
            .Select(f => new
            {
                f.Id,
                Name = f.Name.Pl
            }).ToListAsync();

        return Ok(faculties);
    }

    [HttpGet("programmes")]
    public async Task<ActionResult<IEnumerable<object>>> GetProgrammes([FromQuery] int? facultyId)
    {
        var query = _context.Programmes.AsQueryable();

        if (facultyId.HasValue)
        {
            query = query.Where(p => p.FacultyId == facultyId.ToString());
        }

        var programmes = await query
            .Select(p => new
            {
                p.Id,
                Name = p.Name.Pl,
                p.FacultyId
            })
            .ToListAsync();

        return Ok(programmes);
    }


    [HttpPost("select-faculty-programme")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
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


        var user = new User ();
        user.Name = dto.Name;
        user.SemesterNumber = dto.SemesterNumber;
        user.UserAuthId = authUser.Id;
        user.MajorId = dto.ProgrammeId;
        _context.Users.Add(user);
        await _context.SaveChangesAsync().ConfigureAwait(false);

        return NoContent();
    }

}
