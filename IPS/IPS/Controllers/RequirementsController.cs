using IPS.Models;
using Microsoft.AspNetCore.Authorization;
using IPS.Dtos;
using IPS.Data;
using Microsoft.AspNetCore.Mvc;


namespace IPS.Controllers;


[Route("api/[controller]")]
[ApiController]
public class RequirementsController : ControllerBase
{
    [HttpGet("{scheduleId}")]
    public IActionResult Get(int scheduleId)
    {
        var schedule = TestData.Instance.Schedules.FirstOrDefault(s => s.Id == scheduleId);
        if (schedule == null)
            return NotFound();

        return Ok(new {
        id = schedule.Id,
        requirements = schedule.Requirements.Select(r => new {
            className = r.Class.Name,
            ects = r.ECTS
        }).ToList()
        });
    }

    [HttpPut("{scheduleId}")]
    public IActionResult Update(int scheduleId, [FromBody] ScheduleRequirementsInput newReq)
    {
        var schedule = TestData.Instance.Schedules.FirstOrDefault(s => s.Id == scheduleId);
        if (schedule == null)
        {
            TestData.Instance.Schedules.Add(        
                new Schedule
                {
                    Id = scheduleId,
                    Name = "Test2",
                    SemesterNumber = 2,
                    UserId = "bb",
                    Requirements = new List<Requirement>(),
                });
            schedule = TestData.Instance.Schedules.FirstOrDefault(s => s.Id == scheduleId);
            //return NotFound();
        }
        int nextId = TestData.Instance.Schedules.SelectMany(s => s.Requirements).Max(r => r.Id) + 1;

        schedule.Requirements = newReq.Requirements.Select(r => new Requirement
        {
            Id = nextId++,
            Class = new ProgrammeClass { Name = r.ClassName },
            ECTS = r.ECTS,
        }).ToList();


        return Ok();
    }
}