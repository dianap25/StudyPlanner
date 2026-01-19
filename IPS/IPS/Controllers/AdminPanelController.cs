namespace IPS.Controllers;

using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using IPS.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/sync")]
public class AdminPanelController : ControllerBase
{
    private static CancellationTokenSource? _cts;
    static volatile bool _isRunning;

    private readonly SyncService _syncService;

    public AdminPanelController(SyncService syncService)
    {
        _syncService = syncService;
    }

    private async Task<int?> GetCurrentUserIdAsync()
    {
        var authId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authId == null)
            return null;

        return await _syncService.GetUserByAuthIdAsync(authId);
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartSync()
    {
        var currentUserId = await GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }
        if (_isRunning)
            return BadRequest("Synchronization in progress");

        _cts = new CancellationTokenSource();
        _isRunning = true;

        try
        {
            using var scope = HttpContext.RequestServices.CreateScope();
            var syncService = scope.ServiceProvider.GetRequiredService<SyncService>();
            await syncService.RunAsync(CancellationToken.None);
        }
        finally
        {
            _isRunning = false;
        }

        return Ok();
    }

    [HttpPost("cancel")]
    public IActionResult CancelSync()
    {
        var currentUserId = GetCurrentUserIdAsync();
        if (currentUserId == null)
        {
            return Unauthorized();
        }
        _cts?.Cancel();
        return Ok();
    }

    [HttpGet("running")] 
    public bool IsRunning() => _isRunning;


    private static async Task SynchronizeAsync(CancellationToken token)
    {
        for (int i = 0; i < 10; i++)
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(1000, token);
        }
    }

}
