using CB_Skool.Data;
using CB_Skool.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Components.Pages.GroupPages;

/// <summary>Start-up shared by the course screens (C1 to C7): group, viewer, course and whether the viewer may open it.</summary>
public abstract class CoursePageBase : GroupPageBase
{
    [Parameter] public int CourseId { get; set; }

    protected Course? Course { get; private set; }
    protected bool Purchased { get; private set; }
    protected bool HasAccess => Course is not null && CourseRules.HasAccess(Course, IsStaff, Purchased);
    protected string CourseUrl => $"/g/{Slug}/classroom/{CourseId}";

    /// <summary>Loads the course. Returns false when the page must stop (not found, no access, or a staff member on a student-only screen).</summary>
    protected async Task<bool> LoadCourseAsync(bool requireAccess = true, bool studentOnly = false, bool staffOnly = false)
    {
        if (!await LoadGroupAsync()) { if (Group is null) Nav.NavigateTo("/not-found"); return false; }

        Course = await Db.Courses.FirstOrDefaultAsync(c => c.Id == CourseId && c.GroupId == Group!.Id);
        if (Course is null || (!IsStaff && !Course.IsPublished)) { Nav.NavigateTo("/not-found"); return false; }

        Purchased = await Db.CoursePurchases.AnyAsync(p => p.CourseId == CourseId && p.StudentId == UserId);

        if (requireAccess && !HasAccess) { Nav.NavigateTo(CourseUrl); return false; }
        if (studentOnly && IsStaff) { Nav.NavigateTo(CourseUrl); return false; }
        if (staffOnly && !IsStaff) { Nav.NavigateTo(CourseUrl); return false; }
        return true;
    }

    protected static string Cut(string s, int max) => s.Length > max ? s[..max] : s;

    /// <summary>Links written one per line as "Title|https://..." (an address alone also works).</summary>
    protected static List<(string Title, string Url)> ParseLinks(string? text)
    {
        var list = new List<(string, string)>();
        foreach (var line in (text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var bar = line.LastIndexOf('|');
            var title = bar > 0 ? line[..bar].Trim() : line;
            var url = bar > 0 ? line[(bar + 1)..].Trim() : line;
            if (IsHttpUrl(url)) list.Add((title, url));
        }
        return list;
    }
}
