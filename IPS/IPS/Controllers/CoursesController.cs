using System.Security.Claims;
using AutoMapper;
using IPS.Data;
using IPS.Dtos;
using IPS.Models;
using IPS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPS.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CoursesController : ControllerBase
{

    private readonly IMapper _mapper;
    private readonly CourseService _courseService;
    private readonly ScheduleService _scheduleService;
    private readonly ApplicationDbContext _context;

    public CoursesController(IMapper mapper, CourseService courseService,ScheduleService scheduleService, ApplicationDbContext context)
    {
        _mapper = mapper;
        _courseService = courseService;
        _scheduleService = scheduleService;
        _context = context;
    }

    private async Task<int?> GetCurrentUserIdAsync()
    {
        var authId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authId == null)
            return null;

        return await _scheduleService.GetUserByAuthIdAsync(authId);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseView>>> GetCourses(int? scheduleId)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        IEnumerable<string> scheduleCourseIds = Enumerable.Empty<string>();

        if (scheduleId.HasValue && currentUserId != null)
        {
            scheduleCourseIds = await _scheduleService
                .GetCourseIds(scheduleId.Value, currentUserId.Value);
        }

        var courses = await _courseService.GetAllAsync();
        var response = _mapper.Map<List<CourseView>>(courses, opts =>
        {
            opts.Items["ScheduleCourseIds"] = scheduleCourseIds;
        });

        return Ok(response);
    }

    [HttpGet("filtered")]
    public async Task<ActionResult<IEnumerable<CourseView>>> GetCoursesFiltered([FromQuery] CourseFilterDto filter)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        IEnumerable<string> scheduleCourseIds = Enumerable.Empty<string>();

        if (filter.scheduleId.HasValue && currentUserId != null)
        {
            scheduleCourseIds = await _scheduleService
                .GetCourseIds(filter.scheduleId.Value, currentUserId.Value);
        }
        
        var courses = await _courseService.GetCoursesFiltered(filter);
        var response = _mapper.Map<List<CourseView>>(courses, opts =>
        {
            opts.Items["ScheduleCourseIds"] = scheduleCourseIds;
        });
        return Ok(response);
    }

    [HttpPut("add-note")]
    public async Task<ActionResult> AddNoteToCourse(NoteDto noteDto)
    {
        var sc = await _context.ScheduleCourses
            .Include(x => x.Note)
            .FirstOrDefaultAsync(x => x.ScheduleId == noteDto.ScheduleId && x.CourseId == noteDto.CourseId);

        if (sc == null)
            return NotFound(new { error = "Course is not in this schedule." });
        
        if (sc.Note != null)
        {
            sc.Note.Type = noteDto.Type;
            sc.Note.Value = noteDto.Value.Trim();

            await _context.SaveChangesAsync();
            return Ok(new { noteId = sc.Note.Id });
        }
        
        var note = new Note
        {
            Type = noteDto.Type,
            Value = noteDto.Value.Trim()
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync(); 

        sc.NoteId = note.Id;
        await _context.SaveChangesAsync();

        return Ok(new { noteId = note.Id });
    }
    }
}

