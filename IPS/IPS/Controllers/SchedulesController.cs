using System.Security.Claims;
using AutoMapper;
using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using IPS.Services;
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
    private readonly ScheduleService _scheduleService;

    public SchedulesController(ApplicationDbContext context, IMapper mapper, ScheduleService scheduleService)
    {
        _context = context;
        _mapper = mapper;
        _scheduleService = scheduleService;
    }

    private async Task<int?> GetCurrentUserIdAsync()
    {
        var authId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authId == null)
            return null;

        return await _scheduleService.GetUserByAuthIdAsync(authId);
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScheduleDto>>> GetSchedules()
    {
        var currentUserId = await GetCurrentUserIdAsync();

        if (currentUserId == null)
        {
            return Unauthorized();
        }

        List<Schedule> schedules = await _context.Schedules
                    .Where(s => s.UserId == currentUserId.Value)
                    .ToListAsync().ConfigureAwait(false);

        var response = _mapper.Map<List<ScheduleDto>>(schedules);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<ScheduleDetails>> GetScheduleById(int id)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }

        var schedule = await this._scheduleService.GetScheduleById(id, currentUserId.Value).ConfigureAwait(false);

        if (schedule == null)
        {
            return NotFound();
        }

        if (schedule.UserId != currentUserId)
        {
            return Unauthorized();
        }

        var response = this._mapper.Map<ScheduleDetails>(schedule);
        return Ok(response);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ScheduleDto>> CreateSchedule(ScheduleInput schedule)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }

        var newSchedule = this._mapper.Map<Schedule>(schedule);
        newSchedule.UserId = currentUserId.Value;
        newSchedule.DateCreated = DateTime.Now;

        this._context.Schedules.Add(newSchedule);
        await _context.SaveChangesAsync();

        var response = _mapper.Map<ScheduleDto>(newSchedule);
        return CreatedAtAction(nameof(GetScheduleById), new { id = newSchedule.Id }, response);
    }

    [Authorize]
    [HttpPost("{id}/copy")]
    public async Task<ActionResult<ScheduleDetails>> CopySchedule(int id)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }

        var original = await this._scheduleService.GetScheduleById(id, currentUserId.Value).ConfigureAwait(false);
        if (original == null)
        {
            return NotFound();
        }

        if (original.UserId != currentUserId)
        {
            return Unauthorized();
        }

        var copy = new Schedule
        {
            Name = original.Name + " (Copy)",
            SemesterNumber = original.SemesterNumber,
            DateCreated = DateTime.Now,
            UserId = currentUserId.Value,
        };

        _context.Schedules.Add(copy);
        await _context.SaveChangesAsync();

        await this._scheduleService.CopySchedule(id, copy.Id, currentUserId.Value).ConfigureAwait(false);

        var response = _mapper.Map<ScheduleDto>(copy);
        return CreatedAtAction(nameof(GetScheduleById), new { id = copy.Id }, response);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSchedule(int id)
    {
        var schedule = await _context.Schedules.FindAsync(id);
        if (schedule == null)
        {
            return NotFound();
        }

        var currentUserId = await GetCurrentUserIdAsync();
        if (schedule.UserId != currentUserId)
        {
            return Unauthorized();
        }

        await this._scheduleService.DeleteSchedule(id, currentUserId.Value).ConfigureAwait(false);

        _context.Schedules.Remove(schedule);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize]
    [HttpPost("{id}/courses/{courseId}")]
    public async Task<IActionResult> AddCourseToSchedule(int id, string courseId)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }

        var schedule = await _scheduleService.GetScheduleById(id, currentUserId.Value);
        if (schedule == null)
        {
            return NotFound();
        }

        if (schedule.UserId != currentUserId)
        {
            return Unauthorized();
        }

        var result = await _scheduleService.AddCourseToSchedule(id, courseId, currentUserId.Value);
        if (!result)
        {
            return BadRequest();
        }

        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}/courses/{courseId}")]
    public async Task<IActionResult> RemoveCourseFromSchedule(int id, string courseId)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }

        var schedule = await _scheduleService.GetScheduleById(id, currentUserId.Value);
        if (schedule is null)
        {
            return NotFound();
        }

        if (schedule.UserId != currentUserId)
        {
            return Unauthorized();
        }

        var result = await _scheduleService.RemoveCourseFromSchedule(id, courseId, currentUserId.Value);
        if (!result)
        {
            return BadRequest();
        }

        return NoContent();
    }

    [HttpPut("{id:int}/courses/{courseId}/add-note")]
    public async Task<IActionResult> UpsertCourseNote(
        int id,
        string courseId,
        [FromBody] NoteDto? req)
    {
        if (req is null)
            return BadRequest(new { error = "Request body is required." });

        if (string.IsNullOrWhiteSpace(req.Value))
            return BadRequest(new { error = "Note value is required." });

        var type = (req.Type).Trim();
        if (type != "Normal" && type != "Warning")
            return BadRequest(new { error = "Invalid note type." });

        var sc = await _context.ScheduleCourses
            .Include(x => x.Note)
            .FirstOrDefaultAsync(x => x.ScheduleId == id && x.CourseId == courseId);

        if (sc == null)
            return NotFound(new { error = "Course is not in this schedule." });

        if (sc.Note != null)
        {
            sc.Note.Type = type;
            sc.Note.Value = req.Value.Trim();
            await _context.SaveChangesAsync();
            return Ok(new { noteId = sc.Note.Id });
        }

        var note = new Note { Type = type, Value = req.Value.Trim() };
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        sc.NoteId = note.Id;
        await _context.SaveChangesAsync();

        return Ok(new { noteId = note.Id });
    }

    [HttpGet("{id:int}/courses/{courseId}/note")]
    public async Task<ActionResult<NoteDto>> GetOrCreateNote(int id, string courseId)
    {

        var sc = await _context.ScheduleCourses
            .Include(x => x.Note)
            .FirstOrDefaultAsync(x => x.ScheduleId == id && x.CourseId == courseId);

        if (sc == null)
            return NotFound(new { error = "Course is not in this schedule." });

        if (sc.Note != null)
        {
            return Ok(new NoteDto
            {
                Id = sc.Note.Id,
                Type = sc.Note.Type,
                Value = sc.Note.Value
            });
        }
        return Ok(new Note());
    }

    [Authorize]
    [HttpDelete("{id:int}/courses/{courseId}/note")]
    public async Task<IActionResult> DeleteCourseNote(int id, string courseId)
    {
        var sc = await _context.ScheduleCourses
            .Include(x => x.Note)
            .FirstOrDefaultAsync(x => x.ScheduleId == id && x.CourseId == courseId);

        if (sc == null)
            return NotFound(new { error = "Course is not in this schedule." });

        if (sc.Note == null && sc.NoteId == null)
            return NoContent();

        var note = sc.Note;
        sc.NoteId = null;
        sc.Note = null;

        await _context.SaveChangesAsync();

        if (note != null)
        {
            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
        }
        else if (sc.NoteId != null)
        {
            var existing = await _context.Notes.FindAsync(sc.NoteId.Value);
            if (existing != null)
            {
                _context.Notes.Remove(existing);
                await _context.SaveChangesAsync();
            }
        }

        return NoContent();
    }

    [HttpGet("{id}/summary-courses")]
    public async Task<ActionResult<CourseProgClassDto>> GetCoursesWithProgClasses(int id)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }

        var courses = await _scheduleService
            .GetCoursesWithProgClasses(id, currentUserId.Value);

        var response = this._mapper.Map<List<CourseProgClassDto>>(courses);
        return Ok(response);
    }

    [HttpGet("{id}/summary-check")]
    public async Task<ActionResult<ScheduleSummaryDto>> GetScheduleSummary(int id)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }

        var result = await _scheduleService
            .GetScheduleClassSummary(id, currentUserId.Value);

        return Ok(result);
    }

}
