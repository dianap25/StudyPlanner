using System.Security.Claims;
using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPS.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SchedulesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SchedulesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Schedule>>> GetSchedules()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        List<Schedule> schedules = await _context.Schedules
                    .Where(s => s.UserId == currentUserId)
                    .ToListAsync();
        return Ok(schedules);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<Schedule>> getScheduleById(int id)
    {
        var schedule = await _context.Schedules.FindAsync(id);
        if (schedule == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (schedule.UserId != currentUserId)
        {
            return Unauthorized();
        }

        return Ok(schedule);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Schedule>> CreateSchedule(ScheduleInput schedule)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var newSchedule = new Schedule
        {
            Name = schedule.Name,
            SemesterNumber = schedule.SemesterNumber,
            DateCreated = DateTime.Now,
            UserId = currentUserId
        };

        _context.Schedules.Add(newSchedule);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(getScheduleById), new {id = newSchedule.Id}, newSchedule);
    }

    [Authorize]
    [HttpPost("{id}/copy")]
    public async Task<ActionResult<Schedule>> CopySchedule(int id)
    {
        var original = await _context.Schedules.FindAsync(id);
        if (original == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (original.UserId != currentUserId)
        {
            return Unauthorized();
        }

        var copy = new Schedule
        {
            Name = original.Name + " (Copy)",
            SemesterNumber = original.SemesterNumber,
            DateCreated = DateTime.Now,
            UserId = currentUserId
        };

        _context.Schedules.Add(copy);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(getScheduleById), new {id = copy.Id}, copy);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSchedule(int id)
    {
        var schedule = _context.Schedules.Find(id);
        if (schedule == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (schedule.UserId != currentUserId)
        {
            return Unauthorized();
        }

        _context.Schedules.Remove(schedule);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}

