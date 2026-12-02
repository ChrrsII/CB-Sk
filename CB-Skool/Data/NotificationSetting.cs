namespace CB_Skool.Data;

/// <summary>
/// Only changes from the default are stored: every type is on until a row says IsEnabled = false.
/// StudentId is null for a user's own settings and set for a parent's per-child switches (parent screens come later).
/// </summary>
public class NotificationSetting
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Type { get; set; } = "";
    public string? StudentId { get; set; }
    public bool IsEnabled { get; set; } = true;
}
