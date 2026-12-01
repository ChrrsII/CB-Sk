using CB_Skool.Data;
using Microsoft.AspNetCore.Identity;

namespace CB_Skool.Services;

/// <summary>
/// Development stand-in: writes the email to the log instead of sending it.
/// Replace with a real sender (SMTP or an email API) before launch. The only email ClassBridge sends is password reset.
/// </summary>
public class DevEmailSender(ILogger<DevEmailSender> logger) : IEmailSender<AppUser>
{
    public Task SendConfirmationLinkAsync(AppUser user, string email, string confirmationLink)
    {
        logger.LogWarning("EMAIL to {Email}: confirm your email: {Link}", email, confirmationLink);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetLinkAsync(AppUser user, string email, string resetLink)
    {
        logger.LogWarning("EMAIL to {Email}: reset your password: {Link}", email, resetLink);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetCodeAsync(AppUser user, string email, string resetCode)
    {
        logger.LogWarning("EMAIL to {Email}: reset code: {Code}", email, resetCode);
        return Task.CompletedTask;
    }
}
