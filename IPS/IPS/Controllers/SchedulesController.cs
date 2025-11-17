using System.Security.Claims;
using AutoMapper;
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
    private readonly IMapper _mapper;

    public SchedulesController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScheduleDetails>>> GetSchedules()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        List<Schedule> schedules = await _context.Schedules
                    .Where(s => s.UserId == currentUserId)
                    .ToListAsync();

        var response = _mapper.Map<List<ScheduleDetails>>(schedules);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<ScheduleDetails>> getScheduleById(int id)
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

        var response = _mapper.Map<ScheduleDetails>(schedule);
        return Ok(response);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ScheduleDetails>> CreateSchedule(ScheduleInput schedule)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var newSchedule = _mapper.Map<Schedule>(schedule);
        newSchedule.UserId = currentUserId;
        newSchedule.DateCreated = DateTime.Now;

        _context.Schedules.Add(newSchedule);
        await _context.SaveChangesAsync();

        var response = _mapper.Map<ScheduleDetails>(newSchedule);
        return CreatedAtAction(nameof(getScheduleById), new { id = newSchedule.Id }, response);
    }

    [Authorize]
    [HttpPost("{id}/copy")]
    public async Task<ActionResult<ScheduleDetails>> CopySchedule(int id)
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

        var response = _mapper.Map<ScheduleDetails>(copy);
        return CreatedAtAction(nameof(getScheduleById), new { id = copy.Id }, response);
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

