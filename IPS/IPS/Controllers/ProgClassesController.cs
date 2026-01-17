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
    }

    private async Task<int?> GetCurrentUserIdAsync()
    {
        var authId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authId == null)
            return null;

        return await _scheduleService.GetUserByAuthIdAsync(authId);
    }

    [HttpGet("{scheduleId}/courses")]
    public async Task<ActionResult> GetCoursesForSchedule(int scheduleId)
    {
        var userId = await GetCurrentUserIdAsync();
        if (userId == null) return Unauthorized();

        var schedule = await _db.Schedules
            .Include(s => s.ScheduleCourses)
                .ThenInclude(sc => sc.Course)
                    .ThenInclude(c => c.Name)
            .Include(s => s.ScheduleCourses)
                .ThenInclude(sc => sc.Course)
                    .ThenInclude(c => c.Faculty)
            .FirstOrDefaultAsync(s => s.Id == scheduleId && s.UserId == userId);

        if (schedule == null) return NotFound();

        var result = schedule.ScheduleCourses.Select(sc => new
        {
            id = sc.Course.Id,
            name = sc.Course.Name.Pl,
            ects = sc.Course.Ects,
            progClassId = sc.CourseGroupId
        });

        return Ok(result);
    }


    [HttpGet("{scheduleId}/classes")]
    public async Task<ActionResult> GetClassesForSchedule(int scheduleId)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null) return Unauthorized();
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

    [HttpPut("{scheduleId}/assign-class")]
    public async Task<ActionResult> AssignClass(int scheduleId, ICollection<AssignClassDto> payload)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null) return Unauthorized();
        if(payload == null)
            return Ok();
        foreach(var p in payload) 
        {
            var sc = await _db.ScheduleCourses
                .Include(s => s.Schedule)
                .FirstOrDefaultAsync(s => s.CourseId == p.CourseId && s.Schedule.Id == scheduleId && s.Schedule.UserId == currentUserId.Value);

            if (sc != null) 
                sc.CourseGroupId = (p.ProgClassId == 0) ? null : p.ProgClassId;
        }
        await _db.SaveChangesAsync();
        return Ok();
    }


}
