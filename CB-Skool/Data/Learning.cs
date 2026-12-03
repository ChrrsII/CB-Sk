namespace CB_Skool.Data;

public class CourseModule
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public string Title { get; set; } = "";
    public int SortOrder { get; set; }

    /// <summary>Lessons in this module open this many days after the student joins. Empty = open at once.</summary>
    public int? DripDays { get; set; }
}

public class Lesson
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public int? ModuleId { get; set; }
    public CourseModule? Module { get; set; }
    public string Title { get; set; } = "";

    /// <summary>A video link (YouTube, Vimeo or a direct .mp4). Uploads come with file storage.</summary>
    public string? VideoUrl { get; set; }
    public string? Body { get; set; }

    /// <summary>One attached file link per line, written as "Title|https://...".</summary>
    public string? FilesText { get; set; }
    public int SortOrder { get; set; }
    public int? DripDays { get; set; }
    public bool IsPublished { get; set; } = true;
}

public class LessonCompletion
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }
    public string UserId { get; set; } = "";
    public DateTime CompletedUtc { get; set; } = DateTime.UtcNow;
}

public class LessonComment
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }
    public string AuthorId { get; set; } = "";
    public AppUser? Author { get; set; }
    public string Body { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public enum WorkType
{
    Assignment = 1,
    Quiz = 2,
    ExternalForm = 3
}

/// <summary>One row per assignment, quiz or external form of a course. Raw scores only; there are no weights.</summary>
public class WorkItem
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public WorkType Type { get; set; }
    public string Title { get; set; } = "";
    public string? Instructions { get; set; }

    /// <summary>One link per line, "Title|https://...".</summary>
    public string? FilesText { get; set; }
    public DateTime? DueUtc { get; set; }
    public decimal MaxScore { get; set; } = 10;
    public bool IsPublished { get; set; } = true;
    public DateTime? PublishUtc { get; set; }

    // Assignment rules
    public bool AllowLate { get; set; } = true;
    public bool AllowResubmit { get; set; } = true;

    // Quiz settings
    public int? TimeLimitMinutes { get; set; }
    public int MaxAttempts { get; set; } = 1;
    public decimal? PassMark { get; set; }
    public DateTime? OpensUtc { get; set; }
    public DateTime? ClosesUtc { get; set; }
    public bool ShowAnswers { get; set; }
    public bool OneQuestionAtATime { get; set; }

    /// <summary>External form item: the Google Forms or Microsoft Forms link.</summary>
    public string? ExternalUrl { get; set; }

    /// <summary>Set when students were told about this item, so saving again never notifies twice.</summary>
    public DateTime? NotifiedUtc { get; set; }
}

public enum SubmissionStatus
{
    Submitted = 1,
    Graded = 2,
    Returned = 3
}

/// <summary>A student's turn-in of an assignment, or the "I have done it" mark of an external form. One row per student and item.</summary>
public class WorkSubmission
{
    public int Id { get; set; }
    public int WorkItemId { get; set; }
    public WorkItem? WorkItem { get; set; }
    public string StudentId { get; set; } = "";
    public string? Text { get; set; }

    /// <summary>A link to a file or a photo of handwritten work (uploads come with file storage).</summary>
    public string? LinkUrl { get; set; }
    public DateTime SubmittedUtc { get; set; } = DateTime.UtcNow;
    public bool IsLate { get; set; }
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;
    public decimal? Score { get; set; }
    public string? Feedback { get; set; }
    public DateTime? GradedUtc { get; set; }
}

public enum QuestionType
{
    MultipleChoice = 1,
    MultiSelect = 2,
    TrueFalse = 3,
    ShortAnswer = 4,
    LongAnswer = 5
}

public class QuizQuestion
{
    public int Id { get; set; }
    public int WorkItemId { get; set; }
    public WorkItem? WorkItem { get; set; }
    public QuestionType Type { get; set; }
    public string Text { get; set; } = "";
    public decimal Points { get; set; } = 1;
    public int SortOrder { get; set; }

    /// <summary>JSON array of option texts (multiple choice and multi-select).</summary>
    public string? OptionsJson { get; set; }

    /// <summary>Right answer: option index ("1"), several indexes ("0,2") or "true" / "false". Empty for short and long answers.</summary>
    public string? CorrectAnswer { get; set; }
}

public class QuizAttempt
{
    public int Id { get; set; }
    public int WorkItemId { get; set; }
    public WorkItem? WorkItem { get; set; }
    public string StudentId { get; set; } = "";
    public DateTime StartedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedUtc { get; set; }

    /// <summary>Points from auto-graded questions plus any manual marks. Null while nothing is marked yet.</summary>
    public decimal? Score { get; set; }
    public bool NeedsGrading { get; set; }
}

public class AttemptAnswer
{
    public int Id { get; set; }
    public int AttemptId { get; set; }
    public QuizAttempt? Attempt { get; set; }
    public int QuestionId { get; set; }
    public string Answer { get; set; } = "";

    /// <summary>Null until marked (short and long answers wait for the Teacher).</summary>
    public decimal? Points { get; set; }
}

public enum ReportStatus
{
    Draft = 1,
    Sent = 2
}

/// <summary>Weekly report for one student in one course. Created and sent from the teaching tools (T8).</summary>
public class WeeklyReport
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public string StudentId { get; set; } = "";
    public DateTime WeekStart { get; set; }
    public string Summary { get; set; } = "";
    public string? TeacherNote { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Draft;
    public DateTime? SentUtc { get; set; }
}

/// <summary>A student bought a Buy now course.</summary>
public class CoursePurchase
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public string StudentId { get; set; } = "";
    public int? PaymentId { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Per course: when weekly reports go out and whether they wait for review (T8).</summary>
public class CourseReportSetting
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    /// <summary>0 = Sunday ... 6 = Saturday, in the Teacher's time zone.</summary>
    public int DayOfWeek { get; set; } = 5;
    public int MinutesAfterMidnight { get; set; } = 18 * 60;
    public bool AutoSend { get; set; }

    /// <summary>Start of the last week this schedule already prepared, so it runs once per week.</summary>
    public DateTime? LastPreparedWeek { get; set; }
}

/// <summary>Present or absent mark for one student at one occurrence of an event (T10). Feeds the weekly report.</summary>
public class EventAttendance
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public CalendarEvent? Event { get; set; }
    public string UserId { get; set; } = "";
    public DateTime OccurrenceUtc { get; set; }
    public bool Present { get; set; }
}
