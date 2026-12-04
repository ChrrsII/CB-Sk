namespace CB_Skool.Data;

/// <summary>One row feeds the bell for every role. StudentId is set when the notice is about a child.</summary>
public class Notification
{
    public int Id { get; set; }
    public string RecipientId { get; set; } = "";
    public string Type { get; set; } = "";
    public string? StudentId { get; set; }
    public int? GroupId { get; set; }

    /// <summary>JSON such as {"name":"Homework 3"}; "name" is shown in the notification text.</summary>
    public string? DataJson { get; set; }
    public string? Url { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReadUtc { get; set; }
}

public static class NotificationTypes
{
    public const string ChildLinked = "ChildLinked";
    public const string WorkPosted = "WorkPosted";
    public const string WorkDueSoon = "WorkDueSoon";
    public const string WorkMissing = "WorkMissing";
    public const string WorkLate = "WorkLate";
    public const string WorkGraded = "WorkGraded";
    public const string WeeklyReportReady = "WeeklyReportReady";
    public const string EventReminder = "EventReminder";
    public const string PaymentDue = "PaymentDue";
    public const string PaymentReceived = "PaymentReceived";
    public const string PaymentFailed = "PaymentFailed";
    public const string JoinRequest = "JoinRequest";
    public const string WorkSubmitted = "WorkSubmitted";
    public const string NewMember = "NewMember";
    public const string NewComment = "NewComment";

    /// <summary>The switches a student sees in A4.</summary>
    public static readonly string[] ForStudent =
    [
        WorkPosted, WorkDueSoon, WorkMissing, WorkGraded, WeeklyReportReady, EventReminder,
        PaymentDue, PaymentReceived, PaymentFailed
    ];

    /// <summary>The switches a teacher sees in A4.</summary>
    /// <summary>The switches a parent sees in R6, one set per child.</summary>
    public static readonly string[] ForParent =
    [
        WorkGraded, WorkMissing, WorkLate, WeeklyReportReady, PaymentDue, PaymentReceived, PaymentFailed
    ];

    public static readonly string[] ForTeacher = [JoinRequest, NewMember, WorkSubmitted, PaymentReceived];
}
