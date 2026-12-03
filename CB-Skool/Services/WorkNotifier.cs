using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>Tells students about a new assignment, quiz or form once, when it becomes visible.</summary>
public class WorkNotifier(AppDbContext db, RosterService roster, NotificationService notifications)
{
    public async Task NotifyIfDueAsync(WorkItem item)
    {
        if (item.NotifiedUtc is not null || !CourseRules.IsPublishedNow(item)) return;

        var course = await db.Courses.Include(c => c.Group).FirstAsync(c => c.Id == item.CourseId);
        if (!course.IsPublished) return;

        // Mark first, so a second save or the background job can never send it twice.
        item.NotifiedUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        foreach (var s in await roster.StudentsAsync(course.GroupId, course))
            await notifications.AddAsync(s.UserId, NotificationTypes.WorkPosted, name: item.Title, groupId: course.GroupId,
                url: $"/g/{course.Group!.Slug}/classroom/{course.Id}/work");
    }
}
