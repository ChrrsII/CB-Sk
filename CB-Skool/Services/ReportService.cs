using System.Globalization;
using System.Text;
using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>Builds and sends the weekly report of each student in a course (T8).</summary>
public class ReportService(AppDbContext db, RosterService roster, WorkService work, NotificationService notifications)
{
    /// <summary>The 7 days ending on the most recent day (today included) that falls on the chosen weekday. Returns the first day.</summary>
    public static DateTime WeekFor(DateTime localToday, int dayOfWeek)
    {
        var end = localToday.Date;
        while ((int)end.DayOfWeek != dayOfWeek) end = end.AddDays(-1);
        return end.AddDays(-6);
    }

    public static TimeZoneInfo ZoneOf(string? id)
    {
        try { return string.IsNullOrEmpty(id) ? TimeZoneInfo.Utc : TimeZoneInfo.FindSystemTimeZoneById(id); }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException) { return TimeZoneInfo.Utc; }
    }

    /// <summary>Creates a draft for every student who does not have one for this week yet. Returns how many were created.</summary>
    public async Task<int> GenerateDraftsAsync(Course course, Group group, DateTime weekStart, string timeZoneId, string lang)
    {
        var zone = ZoneOf(timeZoneId);
        var fromUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(weekStart.Date, DateTimeKind.Unspecified), zone);
        var toUtc = fromUtc.AddDays(7);

        var students = await roster.StudentsAsync(group.Id, course);
        var existing = (await db.WeeklyReports.Where(r => r.CourseId == course.Id && r.WeekStart == weekStart.Date)
            .Select(r => r.StudentId).ToListAsync()).ToHashSet();

        var totalLessons = await db.Lessons.CountAsync(l => l.CourseId == course.Id && l.IsPublished);
        var events = await db.CalendarEvents.Where(e => e.GroupId == group.Id && (e.CourseId == null || e.CourseId == course.Id)).ToListAsync();
        var occurrences = events.SelectMany(e => EventOccurrences.Between(e, fromUtc, toUtc).Select(o => (e.Id, o))).ToList();
        var eventIds = events.Select(e => e.Id).ToList();
        var attendance = occurrences.Count == 0 ? new List<EventAttendance>() : await db.EventAttendances
            .Where(a => a.OccurrenceUtc >= fromUtc && a.OccurrenceUtc < toUtc && eventIds.Contains(a.EventId)).ToListAsync();

        var created = 0;
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = new CultureInfo(lang == "en" ? "en" : "ar");
        try
        {
            var L = new Loc();
            foreach (var s in students.Where(s => !existing.Contains(s.UserId)))
            {
                var sb = new StringBuilder();
                var done = await db.LessonCompletions.CountAsync(c => c.UserId == s.UserId && c.Lesson!.CourseId == course.Id
                    && c.Lesson.IsPublished && c.CompletedUtc >= fromUtc && c.CompletedUtc < toUtc);
                sb.AppendLine(L.Format("rpt.lessons", done, totalLessons));

                var rows = (await work.GetRowsAsync(course.Id, s.UserId))
                    .Where(r => (r.Item.Type == WorkType.Quiz ? r.Item.ClosesUtc : r.Item.DueUtc) is { } d && d >= fromUtc && d < toUtc).ToList();
                if (rows.Count == 0) sb.AppendLine(L["rpt.nowork"]);
                foreach (var r in rows)
                    sb.AppendLine($"- {r.Item.Title}: {L["work.status." + r.Status]}" + (r.Score is null ? "" : $" ({r.Score:0.##} / {r.Max:0.##})"));

                var mine = attendance.Where(a => a.UserId == s.UserId).ToList();
                if (mine.Count > 0) sb.AppendLine(L.Format("rpt.attendance", mine.Count(a => a.Present), mine.Count));

                db.WeeklyReports.Add(new WeeklyReport
                {
                    CourseId = course.Id, StudentId = s.UserId, WeekStart = weekStart.Date, Summary = sb.ToString().TrimEnd(), Status = ReportStatus.Draft
                });
                created++;
            }
        }
        finally { CultureInfo.CurrentUICulture = previous; }

        await db.SaveChangesAsync();
        return created;
    }

    /// <summary>Marks the report as sent and tells the student and the linked parent on the website.</summary>
    public async Task SendAsync(WeeklyReport report, string courseTitle)
    {
        if (report.Status == ReportStatus.Sent) return;
        report.Status = ReportStatus.Sent;
        report.SentUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        await notifications.AddAsync(report.StudentId, NotificationTypes.WeeklyReportReady, name: courseTitle,
            groupId: null, url: $"/groups");
        var parents = await db.StudentParentLinks.Where(l => l.StudentId == report.StudentId && l.RemovedUtc == null)
            .Select(l => l.ParentId).ToListAsync();
        foreach (var parentId in parents)
            await notifications.AddAsync(parentId, NotificationTypes.WeeklyReportReady, name: courseTitle, studentId: report.StudentId, url: "/");
    }
}
