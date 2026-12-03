using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

public record RosterStudent(string UserId, string Name, DateTime JoinedUtc);

/// <summary>Which students a course or an event reaches: active student members who can open the course.</summary>
public class RosterService(AppDbContext db)
{
    public async Task<List<RosterStudent>> StudentsAsync(int groupId, Course? course)
    {
        var members = await db.GroupMembers
            .Where(m => m.GroupId == groupId && m.Role == GroupRole.Student && m.Status == GroupMemberStatus.Active)
            .OrderBy(m => m.User!.DisplayName)
            .Select(m => new RosterStudent(m.UserId, m.User!.DisplayName, m.JoinedUtc)).ToListAsync();
        if (course is null) return members;

        if (course.Access == CourseAccess.Private) return [];
        if (course.Access == CourseAccess.TimeUnlock && (course.UnlockUtc is null || course.UnlockUtc > DateTime.UtcNow)) return [];
        if (course.Access == CourseAccess.BuyNow)
        {
            var bought = (await db.CoursePurchases.Where(p => p.CourseId == course.Id).Select(p => p.StudentId).ToListAsync()).ToHashSet();
            return members.Where(m => bought.Contains(m.UserId)).ToList();
        }
        return members;
    }
}
