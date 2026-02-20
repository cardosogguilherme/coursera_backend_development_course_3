using Microsoft.AspNetCore.Mvc;
using Middleware.Models;

namespace Middleware.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IConfiguration configuration) : ControllerBase
{
    /// <summary>
    /// Exchanges valid credentials for an API token.
    /// </summary>
    [HttpPost("token")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetToken([FromBody] LoginRequest request)
    {
        var validUsername = configuration["Auth:Username"];
        var validPassword = configuration["Auth:Password"];
        var token         = configuration["Auth:ValidToken"];

        if (request.Username != validUsername || request.Password != validPassword)
            return Unauthorized(new { error = "Invalid username or password." });

        return Ok(new { token });
    }
}
