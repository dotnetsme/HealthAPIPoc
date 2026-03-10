using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Options;

namespace HealthPoc.Services;

public class EmailSettings
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public string FromEmail { get; set; } = string.Empty;
    public string ToEmail { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool EnableSsl { get; set; }
}

public interface IEmailService
{
    Task SendAsync(string subject, string bodyHtml);
}

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings) => _settings = settings.Value;

    public async Task SendAsync(string subject, string bodyHtml)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Health Checks Bot", _settings.FromEmail));
            message.To.Add(new MailboxAddress("", _settings.ToEmail));
            message.Subject = subject;

            message.Body = new TextPart("html") { Text = bodyHtml };

            using var client = new SmtpClient();
            await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, _settings.EnableSsl);
            await client.AuthenticateAsync(_settings.User, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            // Log the exception or rethrow
            throw new InvalidOperationException("Failed to send email", ex);
        }
    }
}
