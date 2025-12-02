using IPS.Models;
using Microsoft.AspNetCore.Authorization;
using IPS.Dtos;
using IPS.Data;
using Microsoft.AspNetCore.Mvc;


namespace IPS.Controllers;


[Route("api/[controller]")]
[ApiController]
public class RequirementsController() : ControllerBase
{
    [HttpGet("{scheduleId}")]
    public IActionResult Get(int scheduleId)
    {
        var schedule = TestData.Schedules.FirstOrDefault(s => s.Id == scheduleId);
        if (schedule == null)
            return NotFound();

        return Ok(schedule.Requirements);
    }

    [HttpPut("{scheduleId}")]
    public IActionResult Update(int scheduleId, [FromBody] ScheduleRequirements newReq)
    {
        var schedule = TestData.Schedules.FirstOrDefault(s => s.Id == scheduleId);
        if (schedule == null)
            return NotFound();

        schedule.Requirements = newReq;

        return Ok(schedule.Requirements);
    }
}