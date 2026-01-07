using System.Diagnostics.CodeAnalysis;
using IPS.Models;
using System.Security.Claims;
using IPS.Dtos;
using Microsoft.AspNetCore.Mvc;
using IPS.Services;


namespace IPS.Controllers;


[Route("api/[controller]")]
[ApiController]
[SuppressMessage(
    "Design",
    "CA1515:Consider making public types internal",
    Justification = "ASP.NET Core public API controller"
)]
public class RequirementsController : ControllerBase
{
    private readonly ScheduleService _scheduleService;
    

    private async Task<int?> GetCurrentUserIdAsync()
    {
        var authId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authId == null)
            return null;

        return await _scheduleService.GetUserByAuthIdAsync(authId);
    }

    [HttpGet("{scheduleId}")]
    public async Task<ActionResult> Get(int scheduleId)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        
        var schedule = await this._scheduleService.GetScheduleById(scheduleId, currentUserId.Value).ConfigureAwait(false);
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
    public async Task<ActionResult> Update(int scheduleId, [FromBody] ScheduleRequirementsInput newReq)
    {
        var currentUserId = await GetCurrentUserIdAsync();
        var schedule = await this._scheduleService.GetScheduleById(scheduleId, currentUserId.Value).ConfigureAwait(false);
        if (schedule == null)
        {
            return NotFound();
        }
        int nextId = schedule.Requirements.Max(r => r.Id) + 1;

        schedule.Requirements = newReq.Requirements.Select(r => new Requirement
        {
            Id = nextId++,
            Class = new ProgrammeClass { Name = r.ClassName },
            ECTS = r.ECTS,
        }).ToList();


        return Ok();
    }
}
