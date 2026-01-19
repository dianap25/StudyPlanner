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
public class BrowseRequirementsController : ControllerBase
{
    private readonly ScheduleService _scheduleService;

    public BrowseRequirementsController(ScheduleService scheduleService)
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
            var schedules = await this._scheduleService.GetSimilarSchedules(scheduleId, currentUserId.Value).ConfigureAwait(false);
            return Ok(schedules);
        }
    }

}
