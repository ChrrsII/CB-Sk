namespace CB_Skool.Data;

/// <summary>A feed category (up to 10 per group). Staff-only categories can be posted to by Teacher and Assistant only.</summary>
public class PostCategory
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public Group? Group { get; set; }
    public string Name { get; set; } = "";
    public bool StaffOnly { get; set; }
    public int SortOrder { get; set; }
}

public class Post
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public Group? Group { get; set; }
    public string AuthorId { get; set; } = "";
    public AppUser? Author { get; set; }
    public int? CategoryId { get; set; }
    public PostCategory? Category { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";

    /// <summary>One optional link. Images and files come when file storage is added.</summary>
    public string? LinkUrl { get; set; }
    public bool IsPinned { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EditedUtc { get; set; }

    public List<PostLike> Likes { get; set; } = [];
    public List<PostComment> Comments { get; set; } = [];
}

public class PostLike
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public Post? Post { get; set; }
    public string UserId { get; set; } = "";
}

/// <summary>One level only: a reply points to a top-level comment, never to another reply.</summary>
public class PostComment
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public Post? Post { get; set; }
    public string AuthorId { get; set; } = "";
    public AppUser? Author { get; set; }
    public int? ParentId { get; set; }
    public PostComment? Parent { get; set; }
    public string Body { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public class PostReport
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public Post? Post { get; set; }
    public int? CommentId { get; set; }
    public string ReporterId { get; set; } = "";
    public string Reason { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public enum CourseAccess
{
    Open = 1,
    BuyNow = 2,
    TimeUnlock = 3,
    Private = 4
}

/// <summary>Lessons, work and grades are added with the course screens (C1 onward).</summary>
public class Course
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public Group? Group { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? CoverUrl { get; set; }
    public CourseAccess Access { get; set; } = CourseAccess.Open;
    public long PriceMinor { get; set; }
    public DateTime? UnlockUtc { get; set; }
    public int SortOrder { get; set; }

    /// <summary>Students see only published courses.</summary>
    public bool IsPublished { get; set; } = true;
}

public enum EventRecurrence
{
    None = 0,
    Weekly = 1,
    Monthly = 2
}

public class CalendarEvent
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public Group? Group { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime StartUtc { get; set; }
    public int DurationMinutes { get; set; } = 60;

    /// <summary>Google Meet, Teams or Zoom link. Opens 15 minutes before the start.</summary>
    public string? MeetingUrl { get; set; }
    public EventRecurrence Recurrence { get; set; }
    public string CreatedById { get; set; } = "";

    /// <summary>Empty = everyone in the group. Otherwise only students who can open this course.</summary>
    public int? CourseId { get; set; }

    /// <summary>Minutes before the start to send a reminder. 0 = none.</summary>
    public int ReminderMinutes { get; set; } = 30;

    /// <summary>Start of the occurrence that was already reminded.</summary>
    public DateTime? LastReminderFor { get; set; }
}

public class EventRsvp
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public CalendarEvent? Event { get; set; }
    public string UserId { get; set; } = "";
    public bool Attended { get; set; }
}
