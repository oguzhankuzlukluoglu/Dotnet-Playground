using Microsoft.AspNetCore.Mvc;

namespace HelloDotNet.Controllers;

[ApiController]
[Route("api/ping")]
public class PingController : ControllerBase
{
    [HttpGet]
    public IActionResult Ping()
    {
        return Ok(new { message = "pong" });
    }
}
