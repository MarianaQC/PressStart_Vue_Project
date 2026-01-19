using Backend.Application.Auth.Login;
using Backend.Application.Auth.Register;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest req,
        [FromServices] LoginHandler handler,
        CancellationToken ct)
    {
        var (ok, error, data) = await handler.Handle(req, ct);
        if (!ok) return Unauthorized(new { error });

        return Ok(data);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest req,
        [FromServices] RegisterHandler handler,
        CancellationToken ct)
    {
        var (ok, error, data) = await handler.Handle(req, ct);

        if (!ok)
        {
            if (error == "EMAIL_ALREADY_EXISTS") return Conflict(new { error });
            return BadRequest(new { error });
        }

        return StatusCode(201, data);
    }
}


