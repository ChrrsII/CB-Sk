using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>Runs once a minute: event reminders and the weekly report schedule. Works on a single server.</summary>
public class BackgroundJobs(IServiceScopeFactory scopes, ILogger<BackgroundJobs> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await RemindersAsync(scope.ServiceProvider);
                await WeeklyReportsAsync(scope.ServiceProvider);
                await ScheduledWorkAsync(scope.ServiceProvider);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogError(ex, "Background job failed");
            }
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private static async Task RemindersAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var roster = sp.GetRequiredService<RosterService>();
        var notifications = sp.GetRequiredService<NotificationService>();
        var now = DateTime.UtcNow;

        var events = await db.CalendarEvents
            .Where(e => e.ReminderMinutes > 0 && (e.Recurrence != EventRecurrence.None || e.StartUtc > now))
            .Include(e => e.Group).ToListAsync();

        foreach (var e in events)
        {
            var next = EventOccurrences.Next(e, now);
            if (next <= now || next - now > TimeSpan.FromMinutes(e.ReminderMinutes) || e.LastReminderFor == next) continue;

            var course = e.CourseId is null ? null : await db.Courses.FirstOrDefaultAsync(c => c.Id == e.CourseId);
            foreach (var s in await roster.StudentsAsync(e.GroupId, course))
                await notifications.AddAsync(s.UserId, NotificationTypes.EventReminder, name: e.Title, groupId: e.GroupId, url: $"/g/{e.Group!.Slug}/calendar/{e.Id}");
            e.LastReminderFor = next;
            await db.SaveChangesAsync();
        }
    }

    /// <summary>Work with a publish time in the future is announced when that time comes.</summary>
    private static async Task ScheduledWorkAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var notifier = sp.GetRequiredService<WorkNotifier>();
        var now = DateTime.UtcNow;
        var waiting = await db.WorkItems.Where(w => w.IsPublished && w.NotifiedUtc == null && w.PublishUtc != null && w.PublishUtc <= now).ToListAsync();
        foreach (var w in waiting) await notifier.NotifyIfDueAsync(w);
    }

    private static async Task WeeklyReportsAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var reports = sp.GetRequiredService<ReportService>();
        var settings = await db.CourseReportSettings.Include(s => s.Course).ToListAsync();

        foreach (var s in settings)
        {
            var course = s.Course!;
            var group = await db.Groups.Include(g => g.Owner).FirstAsync(g => g.Id == course.GroupId);
            var tz = group.Owner?.TimeZone ?? "Africa/Cairo";
            var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ReportService.ZoneOf(tz));

            if ((int)local.DayOfWeek != s.DayOfWeek || local.TimeOfDay.TotalMinutes < s.MinutesAfterMidnight) continue;
            var week = ReportService.WeekFor(local, s.DayOfWeek);
            if (s.LastPreparedWeek == week) continue;

            await reports.GenerateDraftsAsync(course, group, week, tz, group.Owner?.Language ?? "ar");
            if (s.AutoSend)
            {
                var drafts = await db.WeeklyReports.Where(r => r.CourseId == course.Id && r.WeekStart == week && r.Status == ReportStatus.Draft).ToListAsync();
                foreach (var d in drafts) await reports.SendAsync(d, course.Title);
            }
            s.LastPreparedWeek = week;
            await db.SaveChangesAsync();
        }
    }
}
