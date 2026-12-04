using System.Security.Claims;
using System.Text;
using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>CSV downloads for the Teacher and the Assistant (T5 and T7).</summary>
public static class StaffExports
{
    public static void MapStaffExports(this WebApplication app)
    {
        app.MapGet("/g/{slug}/classroom/{courseId:int}/work/{itemId:int}/submissions.csv",
            async (string slug, int courseId, int itemId, HttpContext http, AppDbContext db, RosterService roster, WorkService work) =>
        {
            var course = await StaffCourseAsync(db, http, slug, courseId);
            if (course is null) return Results.NotFound();
            var item = await db.WorkItems.FirstOrDefaultAsync(w => w.Id == itemId && w.CourseId == courseId);
            if (item is null) return Results.NotFound();

            var students = await roster.StudentsAsync(course.GroupId, course);
            var rows = new List<string[]> { new[] { "Student", "Status", "Submitted (UTC)", "Score", "Maximum" } };
            foreach (var s in students)
            {
                var r = (await work.GetRowsAsync(courseId, s.UserId)).FirstOrDefault(x => x.Item.Id == itemId);
                string submitted = "";
                if (item.Type == WorkType.Quiz)
                    submitted = (await db.QuizAttempts.Where(a => a.WorkItemId == itemId && a.StudentId == s.UserId && a.SubmittedUtc != null)
                        .OrderByDescending(a => a.SubmittedUtc).Select(a => a.SubmittedUtc).FirstOrDefaultAsync())?.ToString("yyyy-MM-dd HH:mm") ?? "";
                else
                    submitted = (await db.WorkSubmissions.Where(x => x.WorkItemId == itemId && x.StudentId == s.UserId)
                        .Select(x => (DateTime?)x.SubmittedUtc).FirstOrDefaultAsync())?.ToString("yyyy-MM-dd HH:mm") ?? "";
                rows.Add([s.Name, r?.Status.ToString() ?? "", submitted, r?.Score?.ToString("0.##") ?? "", r?.Max.ToString("0.##") ?? ""]);
            }
            return Csv(rows, $"submissions-{itemId}.csv");
        }).RequireAuthorization();

        app.MapGet("/g/{slug}/classroom/{courseId:int}/gradebook.csv",
            async (string slug, int courseId, HttpContext http, AppDbContext db, RosterService roster, WorkService work) =>
        {
            var course = await StaffCourseAsync(db, http, slug, courseId);
            if (course is null) return Results.NotFound();

            var students = await roster.StudentsAsync(course.GroupId, course);
            var items = (await db.WorkItems.Where(w => w.CourseId == courseId && w.IsPublished).OrderBy(w => w.Id).ToListAsync())
                .Where(CourseRules.IsPublishedNow).ToList();
            var header = new List<string> { "Student" };
            header.AddRange(items.Select(i => i.Title));
            header.AddRange(["Total earned", "Total possible"]);
            var rows = new List<string[]> { header.ToArray() };

            foreach (var s in students)
            {
                var mine = await work.GetRowsAsync(courseId, s.UserId);
                var line = new List<string> { s.Name };
                foreach (var i in items) line.Add(mine.FirstOrDefault(r => r.Item.Id == i.Id)?.Score?.ToString("0.##") ?? "");
                var graded = mine.Where(r => r.Score is not null).ToList();
                line.Add(graded.Sum(r => r.Score!.Value).ToString("0.##"));
                line.Add(graded.Sum(r => r.Max).ToString("0.##"));
                rows.Add(line.ToArray());
            }
            return Csv(rows, $"gradebook-{courseId}.csv");
        }).RequireAuthorization();
    }

    private static async Task<Course?> StaffCourseAsync(AppDbContext db, HttpContext http, string slug, int courseId)
    {
        var me = http.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (me is null) return null;
        var group = await db.Groups.FirstOrDefaultAsync(g => g.Slug == slug);
        if (group is null) return null;
        var role = await db.GroupMembers.Where(m => m.GroupId == group.Id && m.UserId == me && m.Status == GroupMemberStatus.Active)
            .Select(m => (GroupRole?)m.Role).FirstOrDefaultAsync();
        if (!GroupService.IsStaff(role)) return null;
        return await db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.GroupId == group.Id);
    }

    internal static IResult Csv(List<string[]> rows, string fileName)
    {
        var sb = new StringBuilder();
        foreach (var r in rows) sb.AppendLine(string.Join(",", r.Select(Cell)));
        // The byte order mark lets Excel read Arabic names correctly.
        var bytes = new UTF8Encoding(true).GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return Results.File(bytes, "text/csv; charset=utf-8", fileName);
    }

    /// <summary>Quotes a value, and stops a leading = + - @ from being read as a formula by Excel.</summary>
    private static string Cell(string v)
    {
        if (v.Length > 0 && "=+-@".Contains(v[0]) && !double.TryParse(v, out _)) v = "'" + v;
        return "\"" + v.Replace("\"", "\"\"") + "\"";
    }
}
