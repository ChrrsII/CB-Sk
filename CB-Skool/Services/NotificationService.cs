using System.Text.Json;
using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>Creates notifications for any screen. Respects the user's switches from A4 and pushes a live badge update.</summary>
public class NotificationService(IDbContextFactory<AppDbContext> factory, LiveEvents live)
{
    public async Task AddAsync(string recipientId, string type, string? name = null,
        string? studentId = null, int? groupId = null, string? url = null)
    {
        await using var db = await factory.CreateDbContextAsync();

        var switchedOff = await db.NotificationSettings.AnyAsync(s =>
            s.UserId == recipientId && s.Type == type && s.StudentId == studentId && !s.IsEnabled);
        if (switchedOff) return;

        db.Notifications.Add(new Notification
        {
            RecipientId = recipientId,
            Type = type,
            StudentId = studentId,
            GroupId = groupId,
            DataJson = name is null ? null : JsonSerializer.Serialize(new { name }),
            Url = url
        });
        await db.SaveChangesAsync();
        live.Notify(recipientId);
    }
}
