namespace IPS.Controllers;

using System.Security.Claims;
using AutoMapper;
using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
internal class SchedulesController : ControllerBase
{
    private readonly ApplicationDbContext context;
    private readonly IMapper mapper;

    public SchedulesController(ApplicationDbContext context, IMapper mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScheduleDetails>>> GetSchedules()
    {
        var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        List<Schedule> schedules = await this.context.Schedules
                    .Where(s => s.UserId == currentUserId)
                    .ToListAsync().ConfigureAwait(false);

        var response = this.mapper.Map<List<ScheduleDetails>>(schedules);
        return this.Ok(response);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<ScheduleDetails>> GetScheduleById(int id)
    {
        var schedule = await this.context.Schedules.FindAsync(id).ConfigureAwait(false);
        if (schedule == null)
        {
            return this.NotFound();
        }

        var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (schedule.UserId != currentUserId)
        {
            return this.Unauthorized();
        }

        var response = this.mapper.Map<ScheduleDetails>(schedule);
        return this.Ok(response);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ScheduleDetails>> CreateSchedule(ScheduleInput schedule)
    {
        var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

        var newSchedule = this.mapper.Map<Schedule>(schedule);
        newSchedule.UserId = currentUserId;
        newSchedule.DateCreated = DateTime.Now;

        this.context.Schedules.Add(newSchedule);
        await this.context.SaveChangesAsync().ConfigureAwait(false);

        var response = this.mapper.Map<ScheduleDetails>(newSchedule);
        return this.CreatedAtAction(nameof(this.GetScheduleById), new { id = newSchedule.Id }, response);
    }

    [Authorize]
    [HttpPost("{id}/copy")]
    public async Task<ActionResult<ScheduleDetails>> CopySchedule(int id)
    {
        var original = await this.context.Schedules.FindAsync(id).ConfigureAwait(false);
        if (original == null)
        {
            return this.NotFound();
        }

        var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (original.UserId != currentUserId)
        {
            return this.Unauthorized();
        }

        var copy = new Schedule
        {
            Name = original.Name + " (Copy)",
            SemesterNumber = original.SemesterNumber,
            DateCreated = DateTime.Now,
            UserId = currentUserId,
        };

        this.context.Schedules.Add(copy);
        await this.context.SaveChangesAsync().ConfigureAwait(false);

        var response = this.mapper.Map<ScheduleDetails>(copy);
        return this.CreatedAtAction(nameof(this.GetScheduleById), new { id = copy.Id }, response);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSchedule(int id)
    {
        var schedule = this.context.Schedules.Find(id);
        if (schedule == null)
        {
            return this.NotFound();
        }

        var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (schedule.UserId != currentUserId)
        {
            return this.Unauthorized();
        }

        this.context.Schedules.Remove(schedule);
        await this.context.SaveChangesAsync().ConfigureAwait(false);

        return this.NoContent();
    }
}
