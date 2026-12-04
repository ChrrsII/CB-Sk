using System.Security.Claims;
using CB_Skool.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Components.Pages.Parent;

public sealed record ChildInfo(string StudentId, string Name, ParentRole Role, string? RoleText);

/// <summary>
/// Start-up shared by the parent screens (R1 to R7). Each page checks that the child in the route is linked to this parent
/// (the "ParentOfStudent" rule), and that the parent has an email; without one only the Account screen opens.
/// </summary>
public abstract class ParentPageBase : ComponentBase
{
    [Inject] protected AppDbContext Db { get; set; } = default!;
    [Inject] protected NavigationManager Nav { get; set; } = default!;
    [CascadingParameter] protected HttpContext Http { get; set; } = default!;

    protected string ParentId { get; private set; } = "";
    protected string? TimeZoneId { get; private set; }
    protected List<ChildInfo> Children { get; private set; } = [];

    protected DateTime Local(DateTime utc) => CB_Skool.Services.TimeDisplay.ToUserTime(utc, TimeZoneId);

    /// <summary>Loads the parent and children. Returns false when the page must stop.</summary>
    protected async Task<bool> LoadParentAsync(bool allowWithoutEmail = false)
    {
        ParentId = Http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        TimeZoneId = Http.User.FindFirst("time_zone")?.Value;
        if (ParentId == "") return false;

        if (!allowWithoutEmail)
        {
            var email = await Db.Users.Where(u => u.Id == ParentId).Select(u => u.Email).FirstOrDefaultAsync();
            if (string.IsNullOrWhiteSpace(email)) { Nav.NavigateTo("/parent/account"); return false; }
        }

        Children = await Db.StudentParentLinks
            .Where(l => l.ParentId == ParentId && l.RemovedUtc == null)
            .OrderBy(l => l.Student!.DisplayName)
            .Select(l => new ChildInfo(l.StudentId, l.Student!.DisplayName, l.ParentRole, l.ParentRoleText))
            .ToListAsync();
        return true;
    }

    /// <summary>Loads the parent, then checks the child in the route belongs to them. Anything else goes back to the dashboard.</summary>
    protected async Task<ChildInfo?> LoadChildAsync(string studentId)
    {
        if (!await LoadParentAsync()) return null;
        var child = Children.FirstOrDefault(c => c.StudentId == studentId);
        if (child is null) Nav.NavigateTo("/parent");
        return child;
    }

    protected string Posted(string key) =>
        Http.Request.HasFormContentType && Http.Request.Form.TryGetValue(key, out var v) ? v.ToString() : "";

    protected void Reload() => Nav.NavigateTo(Nav.Uri, forceLoad: true);
}
