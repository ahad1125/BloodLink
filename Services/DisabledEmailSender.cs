using Microsoft.AspNetCore.Identity.UI.Services;

namespace Web_Project.Services;

public sealed class DisabledEmailSender(ILogger<DisabledEmailSender> logger) : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        logger.LogWarning(
            "Email delivery is not configured. A message for {Email} with subject {Subject} was not delivered.",
            email,
            subject);
        return Task.CompletedTask;
    }
}
