using IPS.Models;
using System.Security.Claims;
using IPS.Dtos;
using IPS.Data;
using Microsoft.AspNetCore.Mvc;
using IPS.Services;
using System.Collections.ObjectModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;


namespace IPS.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ProgClassesController : ControllerBase
{
    private readonly ScheduleService _scheduleService;
    private readonly ApplicationDbContext _db;

    public ProgClassesController(ScheduleService scheduleService, ApplicationDbContext db)
    {
        _scheduleService = scheduleService;
        _db = db;
        Console.WriteLine($"init {db}");
    }

    private async Task<int?> GetCurrentUserIdAsync()
    {
        var authId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authId == null)
            return null;

        return await _scheduleService.GetUserByAuthIdAsync(authId);
    }

    [HttpGet("{scheduleId}/classes")]
    public async Task<ActionResult> GetClassesForSchedule(int scheduleId)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null) return Unauthorized();
        Console.WriteLine($"assign class{currentUserId}");
        var schedule = await _scheduleService.GetScheduleWithRequirementsAsync(scheduleId, currentUserId.Value);
        if(schedule!=null){
        var requirements = schedule.Requirements; 
            if(requirements !=null){
                return Ok(requirements.Select(r => new
                {
                    id = r.ProgrammeClass.Id,
                    name = r.ProgrammeClass.Name
                }));
            }
        }
        return Ok();
    }

    [HttpPut("{scheduleCourseId}/assign-class")]
    public async Task<ActionResult> AssignClass(int scheduleCourseId, [FromBody] int programmeClassId)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null) return Unauthorized();
        Console.WriteLine($"assign class{currentUserId}");
        var sc = await _db.ScheduleCourses
            .Include(s => s.Schedule)
            .FirstOrDefaultAsync(s => s.Id == scheduleCourseId && s.Schedule.UserId == currentUserId.Value);

        if (sc == null) return NotFound();

        sc.CourseGroupId = programmeClassId;
        await _db.SaveChangesAsync();
        return Ok();
    }


}
