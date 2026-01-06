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

    public CoursesController(IMapper mapper, CourseService courseService,ScheduleService scheduleService)
    {
        _mapper = mapper;
        _courseService = courseService;
        _scheduleService = scheduleService;
    }

    private async Task<int?> GetCurrentUserIdAsync()
    {
        var authId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authId == null)
            return null;

        return await _scheduleService.GetUserByAuthIdAsync(authId);
    }

    [HttpGet]
    [Authorize]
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
    [Authorize]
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

    
}

