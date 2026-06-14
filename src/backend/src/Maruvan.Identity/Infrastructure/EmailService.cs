namespace Maruvan.Identity.Infrastructure;

// No-op implementation — swap for SendGrid/SES in production
public sealed class EmailService(ILogger<EmailService> logger) : IEmailService
{
    public Task SendVerificationEmailAsync(string email, string username)
    {
        logger.LogInformation("[Email] Verification link would be sent to {Email} for @{Username}", email, username);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetEmailAsync(string email, string resetToken)
    {
        logger.LogInformation("[Email] Password reset link would be sent to {Email}", email);
        return Task.CompletedTask;
    }
}
