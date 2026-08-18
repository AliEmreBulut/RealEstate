using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RealEstate_Dapper_Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class SessionController : ControllerBase
{
    [HttpGet("validate")]
    public IActionResult ValidateSession() => NoContent();
}
