namespace CB_Skool.Data;

/// <summary>One row feeds the bell for every role. StudentId is set when the notice is about a child.</summary>
public class Notification
{
    public int Id { get; set; }
    public string RecipientId { get; set; } = "";
    public string Type { get; set; } = "";
    public string? StudentId { get; set; }
    public string? DataJson { get; set; }
    public string? Url { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReadUtc { get; set; }
}

public static class NotificationTypes
{
    public const string ChildLinked = "ChildLinked";
}
