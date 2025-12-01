namespace IPS.Controllers;

using IPS.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/settings/")]
public class UserController : ControllerBase
{

    private readonly UserManager<IdentityUser> userManager;

    public UserController(UserManager<IdentityUser> userManager)
    {
        this.userManager = userManager;
    }

    [HttpPost("change-password")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePassword dto)
    {
        var user = await this.userManager.GetUserAsync(this.User).ConfigureAwait(false);
        if (user == null)
        {
            return this.Unauthorized();
        }

        var result = await this.userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword).ConfigureAwait(false);

        if (!result.Succeeded)
        {
            return this.BadRequest(result.Errors);
        }

        return this.NoContent();
    }
}
