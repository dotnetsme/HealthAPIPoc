using Microsoft.AspNetCore.Mvc;

namespace HealthPoc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SampleController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { Message = "This is a custom sample endpoint", Timestamp = DateTime.UtcNow });
    }

    [HttpGet("health")]
    public IActionResult GetHealth([FromQuery] bool fail = false)
    {
        if (fail)
        {
            throw new InvalidOperationException("Simulated failure for testing");
        }
        return Ok(new { Status = "Healthy", Details = "Sample endpoint is working" });
    }
}