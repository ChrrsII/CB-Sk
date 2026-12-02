using System.Net;
using System.Net.Mail;
using CB_Skool.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CB_Skool.Services;

public class EmailOptions
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public string From { get; set; } = "";
    public string FromName { get; set; } = "ClassBridge";
    public bool EnableSsl { get; set; } = true;
}

/// <summary>
/// Sends the password-reset email over SMTP. Settings come from the "Email" configuration section
/// (keep the password in User Secrets, never in appsettings.json). Used only when Email:Host is set;
/// otherwise Program.cs falls back to DevEmailSender, which just logs the link.
/// </summary>
public class SmtpEmailSender(IOptions<EmailOptions> options) : IEmailSender<AppUser>
{
    private readonly EmailOptions o = options.Value;

    public Task SendConfirmationLinkAsync(AppUser user, string email, string confirmationLink) =>
        SendAsync(email, "Confirm your email | تأكيد البريد الإلكتروني", confirmationLink, user.Language, confirm: true);

    public Task SendPasswordResetLinkAsync(AppUser user, string email, string resetLink) =>
        SendAsync(email, "Reset your password | استعادة كلمة المرور", resetLink, user.Language, confirm: false);

    public Task SendPasswordResetCodeAsync(AppUser user, string email, string resetCode) =>
        SendAsync(email, "Password reset code | رمز استعادة كلمة المرور", resetCode, user.Language, confirm: false);

    private async Task SendAsync(string to, string subject, string linkOrCode, string language, bool confirm)
    {
        var ar = language != "en";
        var link = WebUtility.HtmlEncode(linkOrCode);
        var intro = ar
            ? (confirm ? "اضغط على الرابط لتأكيد بريدك الإلكتروني:" : "اضغط على الرابط لاختيار كلمة مرور جديدة. ينتهي الرابط بعد ساعة:")
            : (confirm ? "Click the link to confirm your email:" : "Click the link to choose a new password. The link expires in 1 hour:");
        var ignore = ar ? "إذا لم تطلب ذلك فتجاهل هذه الرسالة." : "If you did not ask for this, ignore this email.";

        var body = $"""
            <div dir="{(ar ? "rtl" : "ltr")}" style="font-family:Arial,sans-serif">
              <p>{intro}</p>
              <p><a href="{link}">{link}</a></p>
              <p style="color:#666">{ignore}</p>
            </div>
            """;

        using var message = new MailMessage
        {
            From = new MailAddress(string.IsNullOrWhiteSpace(o.From) ? o.UserName : o.From, o.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        message.To.Add(to);

        using var client = new SmtpClient(o.Host, o.Port)
        {
            EnableSsl = o.EnableSsl,
            Credentials = new NetworkCredential(o.UserName, o.Password)
        };
        await client.SendMailAsync(message);
    }
}
