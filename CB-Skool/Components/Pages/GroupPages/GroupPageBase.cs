using System.Security.Claims;
using CB_Skool.Data;
using CB_Skool.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Components.Pages.GroupPages;

/// <summary>
/// Shared start-up for the group screens (G1 to G8): finds the group, the signed-in person and their group role.
/// A person who is not an active member is sent to the public About page.
/// </summary>
public abstract class GroupPageBase : ComponentBase
{
    [Inject] protected AppDbContext Db { get; set; } = default!;
    [Inject] protected NavigationManager Nav { get; set; } = default!;
    [Inject] protected GroupService Groups { get; set; } = default!;
    [Inject] protected AttachmentService Attach { get; set; } = default!;

    [Parameter] public string Slug { get; set; } = "";
    [CascadingParameter] protected HttpContext Http { get; set; } = default!;

    protected Group? Group { get; private set; }
    protected GroupMember? Me { get; private set; }
    protected string UserId { get; private set; } = "";
    protected string? TimeZoneId { get; private set; }

    protected bool IsStaff => GroupService.IsStaff(Me?.Role);
    protected bool IsTeacher => Me?.Role == GroupRole.Teacher;

    /// <summary>Loads the group and the viewer. Returns false when the page should stop (not found, or redirected).</summary>
    protected async Task<bool> LoadGroupAsync(bool requireMember = true)
    {
        Group = await Db.Groups.FirstOrDefaultAsync(g => g.Slug == Slug);
        if (Group is null) return false;

        UserId = Http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        TimeZoneId = Http.User.FindFirst("time_zone")?.Value;
        if (UserId != "")
            Me = await Db.GroupMembers.FirstOrDefaultAsync(m => m.GroupId == Group.Id && m.UserId == UserId);

        if (requireMember && (Me?.Status != GroupMemberStatus.Active || Group.SuspendedUtc is not null))
        {
            Nav.NavigateTo($"/g/{Slug}/about");
            return false;
        }
        return true;
    }

    protected string? Posted(string key) =>
        Http.Request.HasFormContentType && Http.Request.Form.TryGetValue(key, out var v) ? v.ToString() : null;

    protected DateTime Local(DateTime utc) => TimeDisplay.ToUserTime(utc, TimeZoneId);

    /// <summary>Turns a time typed in the viewer's own time zone into UTC for storage.</summary>
    protected DateTime ToUtc(DateTime local, string? zoneId = null)
    {
        try
        {
            zoneId ??= TimeZoneId;
            var tz = string.IsNullOrEmpty(zoneId) ? TimeZoneInfo.Local : TimeZoneInfo.FindSystemTimeZoneById(zoneId);
            return TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), tz);
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException or ArgumentException)
        {
            return DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();
        }
    }

    protected void Reload() => Nav.NavigateTo(Nav.Uri, forceLoad: true);

    protected static bool IsHttpUrl(string? s) =>
        Uri.TryCreate(s, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
}
