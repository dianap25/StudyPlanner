using AutoMapper;
using IPS.Dtos;
using IPS.Models;
using IPS.Services;
using Microsoft.AspNetCore.Mvc;

namespace IPS.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CoursesController: ControllerBase
{
    
    private readonly CourseService _courseService;
    private readonly IMapper _mapper;
    
    public CoursesController(IMapper mapper, CourseService courseService)
    {
        _mapper = mapper;
        _courseService = courseService;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses([FromQuery] CourseFilterDto filter)
    {
        var courses = await _courseService.GetCoursesAsync(filter);
        var result = _mapper.Map<List<Course>>(courses);
        return Ok(result);
    }

    
}
