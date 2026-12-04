using System.Security.Claims;
using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

public static class AttachmentEndpoints
{
    public static void MapAttachments(this WebApplication app)
    {
        // Download. Only people who may see the post, lesson, assignment or hand-in can open the file.
        app.MapGet("/files/{id:int}", async (int id, HttpContext http, AppDbContext db, AttachmentService files) =>
        {
            var a = await db.Attachments.FirstOrDefaultAsync(x => x.Id == id);
            var me = http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (a is null || me is null || !await CanSeeAsync(db, a, me)) return Results.NotFound();
            var path = Path.Combine(files.Root, a.StoredName);
            if (!File.Exists(path)) return Results.NotFound();

            // Images show inline. Everything else downloads, so an uploaded page can never run inside the site.
            http.Response.Headers["X-Content-Type-Options"] = "nosniff";
            http.Response.Headers["Content-Security-Policy"] = "sandbox";
            return AttachmentService.IsImage(a.FileName)
                ? Results.File(path, a.ContentType)
                : Results.File(path, a.ContentType, a.FileName);
        }).RequireAuthorization();

        // Delete. The form posts here with its antiforgery token (a button with formaction).
        app.MapPost("/files/{id:int}/delete", async (int id, IFormCollection form, HttpContext http, AppDbContext db, AttachmentService files) =>
        {
            var a = await db.Attachments.FirstOrDefaultAsync(x => x.Id == id);
            var me = http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (a is null || me is null) return Results.NotFound();
            var role = await db.GroupMembers.Where(m => m.GroupId == a.GroupId && m.UserId == me && m.Status == GroupMemberStatus.Active)
                .Select(m => (GroupRole?)m.Role).FirstOrDefaultAsync();
            if (role is null || (a.UploaderId != me && !GroupService.IsStaff(role))) return Results.Forbid();
            await files.DeleteAsync(a);

            var back = http.Request.Headers.Referer.ToString();
            return Uri.TryCreate(back, UriKind.Absolute, out var u) && u.Host == http.Request.Host.Host
                ? Results.Redirect(u.PathAndQuery) : Results.Redirect("/groups");
        }).RequireAuthorization();
    }

    private static async Task<bool> CanSeeAsync(AppDbContext db, Attachment a, string me)
    {
        var role = await db.GroupMembers.Where(m => m.GroupId == a.GroupId && m.UserId == me && m.Status == GroupMemberStatus.Active)
            .Select(m => (GroupRole?)m.Role).FirstOrDefaultAsync();
        if (role is null) return false;
        var staff = GroupService.IsStaff(role);

        switch (a.OwnerType)
        {
            case "submission":
                return staff || await db.WorkSubmissions.AnyAsync(s => s.Id == a.OwnerId && s.StudentId == me);
            case "lesson":
            case "work":
                var courseId = a.OwnerType == "lesson"
                    ? await db.Lessons.Where(l => l.Id == a.OwnerId).Select(l => (int?)l.CourseId).FirstOrDefaultAsync()
                    : await db.WorkItems.Where(w => w.Id == a.OwnerId).Select(w => (int?)w.CourseId).FirstOrDefaultAsync();
                var course = courseId is null ? null : await db.Courses.FirstOrDefaultAsync(c => c.Id == courseId);
                if (course is null) return false;
                var bought = await db.CoursePurchases.AnyAsync(p => p.CourseId == course.Id && p.StudentId == me);
                return CourseRules.HasAccess(course, staff, bought);
            default:
                return true;
        }
    }
}
