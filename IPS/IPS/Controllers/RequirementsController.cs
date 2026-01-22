using IPS.Models;
using System.Security.Claims;
using IPS.Dtos;
using Microsoft.AspNetCore.Mvc;
using IPS.Services;
using System.Collections.ObjectModel;
using Microsoft.AspNetCore.Authorization;


namespace IPS.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class RequirementsController : ControllerBase
{
    private readonly ScheduleService _scheduleService;

    public RequirementsController(ScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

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
        if (currentUserId == null)
        {
            return Unauthorized();
        }
        else
        {
            var schedule = await this._scheduleService.GetScheduleWithRequirementsAsync(scheduleId, currentUserId.Value).ConfigureAwait(false);
            if (schedule == null)
                return NotFound();

            return Ok(new {
            id = schedule.Id,
            requirements = schedule.Requirements.Select(r => new {
                className = r.ProgrammeClass.Name,
                ects = r.Ects
            }).ToList()
            });
        }
    }

    [HttpPut("{scheduleId}")]
    public async Task<ActionResult> Update(int scheduleId, [FromBody] ScheduleRequirementsInput? newReq)
    {   
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }
        else
        {
            if (newReq!=null &&newReq.Requirements!=null)
            {
                var inputs = new Collection<RequirementInput>(newReq.Requirements.Select(r => new RequirementInput
                {
                    ClassName = r.ClassName,
                    Ects = r.Ects
                }).ToList());
                await _scheduleService.UpdateRequirementsAsync(scheduleId, currentUserId.Value, inputs);
            }
        }

        return Ok();
    }

    [HttpPut("copy/{scheduleId}")]
    public async Task<ActionResult> Copy(int scheduleId, [FromBody] ScheduleRequirementsInput? newReq)
    {   
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }
        else
        {
            if (newReq!=null &&newReq.Requirements!=null)
            {
                var inputs = new Collection<RequirementInput>(newReq.Requirements.Select(r => new RequirementInput
                {
                    ClassName = r.ClassName,
                    Ects = r.Ects
                }).ToList());
                await _scheduleService.CopyRequirementsAsync(scheduleId, currentUserId.Value, inputs);
            }
        }

        return Ok();
    }
}
