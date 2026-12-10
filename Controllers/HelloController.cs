using Microsoft.AspNetCore.Mvc;

namespace HelloWorldCSharp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    // GET /api/hello
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            message = "Hello from Azure!",
            app = "HelloWorldCSharp",
            serverTimeUtc = DateTimeOffset.UtcNow
        });
    }
}
