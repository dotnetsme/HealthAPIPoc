using HealthPoc.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace HealthPoc.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly IEmailService _emailService;

    public NotificationsController(IEmailService emailService) => _emailService = emailService;

    [HttpPost("email")]
    public async Task<IActionResult> SendEmail([FromBody] WebhookEmailPayload payload)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var htmlBody = $"<h2>{payload.Subject}</h2><p>{payload.Body}</p><hr><small>Sent from HealthChecks.UI at {DateTime.UtcNow:u}</small>";

        try
        {
            await _emailService.SendAsync(payload.Subject, htmlBody);
            return Ok("Email sent");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Failed to send email: {ex.Message}");
        }
    }
}

public class WebhookEmailPayload
{
    [Required]
    public string Subject { get; set; } = string.Empty;
    [Required]
    public string Body { get; set; } = string.Empty;
}
