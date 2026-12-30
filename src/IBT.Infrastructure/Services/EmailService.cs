using IBT.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace IBT.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendMagicLinkAsync(string email, string magicLink, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "╔══════════════════════════════════════════╗\n" +
            "║          MAGIC LINK FOR {Email}          ║\n" +
            "╠══════════════════════════════════════════╣\n" +
            "║ {MagicLink}                              ║\n" +
            "╚══════════════════════════════════════════╝",
            email, magicLink);

        return Task.CompletedTask;
    }

    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Email to {To}: {Subject}", to, subject);
        return Task.CompletedTask;
    }

    public async Task SendEmailAsync(IEnumerable<string> recipients, string subject, string body, CancellationToken cancellationToken = default)
    {
        foreach (var to in recipients)
            await SendEmailAsync(to, subject, body, cancellationToken);
    }
}
