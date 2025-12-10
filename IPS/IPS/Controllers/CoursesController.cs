namespace IPS.Controllers;

using System.Security.Claims;
using AutoMapper;
using IPS.Dtos;
using IPS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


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

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseView>>> GetCourses(int? scheduleId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        IEnumerable<string> scheduleCourseIds = Enumerable.Empty<string>();

        if (scheduleId.HasValue && currentUserId != null)
        {
            scheduleCourseIds = await _scheduleService
                .GetCourseIds(scheduleId.Value, currentUserId);
        }

        var courses = _courseService.GetAll();
        var response = _mapper.Map<List<CourseView>>(courses, opts =>
        {
            opts.Items["ScheduleCourseIds"] = scheduleCourseIds;
        });

        return Ok(response);
    }
}

