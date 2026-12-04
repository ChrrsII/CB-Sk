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

    /// <summary>Tells every linked parent about something that happened to their child. The text carries the child's name.</summary>
    public async Task AddForParentsAsync(string studentId, string type, string title, string? urlTemplate = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        var childName = await db.Users.Where(u => u.Id == studentId).Select(u => u.DisplayName).FirstOrDefaultAsync();
        if (childName is null) return;
        var parents = await db.StudentParentLinks.Where(l => l.StudentId == studentId && l.RemovedUtc == null).Select(l => l.ParentId).ToListAsync();
        foreach (var parentId in parents)
            await AddAsync(parentId, type, name: $"{childName} - {title}", studentId: studentId,
                url: urlTemplate is null ? $"/parent/child/{studentId}" : urlTemplate);
    }
}
