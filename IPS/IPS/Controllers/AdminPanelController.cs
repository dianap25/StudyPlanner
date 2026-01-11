namespace IPS.Controllers;

using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;


[ApiController]
[Route("api/sync")]
public class AdminPanelController : ControllerBase
{
    private static CancellationTokenSource? _cts;
    private static bool _isRunning;

    [HttpPost("start")]
    public async Task<IActionResult> StartSync()
    {
        if (_isRunning)
            return BadRequest("Synchronization in progress");

        _cts = new CancellationTokenSource();
        _isRunning = true;

        _ = Task.Run(async () =>
        {
            try
            {
                await SynchronizeAsync(_cts.Token);
            }
            finally
            {
                _isRunning = false;
            }
        });

        return Ok();
    }

    [HttpPost("cancel")]
    public IActionResult CancelSync()
    {
        _cts?.Cancel();
        return Ok();
    }

    private async Task SynchronizeAsync(CancellationToken token)
    {
        for (int i = 0; i < 10; i++)
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(1000, token);
        }
    }
}
