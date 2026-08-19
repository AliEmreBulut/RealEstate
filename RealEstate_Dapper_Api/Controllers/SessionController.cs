using System.Security.Claims;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Models.DapperContext;

namespace RealEstate_Dapper_Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class SessionController : ControllerBase
{
    private readonly Context _context;

    public SessionController(Context context)
    {
        _context = context;
    }

    [HttpGet("validate")]
    public IActionResult ValidateSession() => NoContent();

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(userIdStr, out var userId))
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(
                "UPDATE AppUser SET AuthVersion = AuthVersion + 1 WHERE UserId = @userId",
                new { userId });
        }

        return NoContent();
    }
}
