namespace IPS.Controllers;

using AutoMapper;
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

    public CoursesController(IMapper mapper, CourseService courseService)
    {
        _mapper = mapper;
        _courseService = courseService;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDetails>>> GetCourses()
    {
        var courses = _courseService.GetAll();
        var response = _mapper.Map<List<CourseDetails>>(courses);
        return Ok(response);
    }
}

