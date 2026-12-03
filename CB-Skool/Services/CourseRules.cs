using System.Text.Json;
using CB_Skool.Data;

namespace CB_Skool.Services;

public static class CourseRules
{
    /// <summary>Staff open everything. A student needs a published course and the right access.</summary>
    public static bool HasAccess(Course c, bool isStaff, bool purchased) => isStaff || (c.IsPublished && c.Access switch
    {
        CourseAccess.Open => true,
        CourseAccess.BuyNow => purchased,
        CourseAccess.TimeUnlock => c.UnlockUtc is not null && c.UnlockUtc <= DateTime.UtcNow,
        _ => false
    });

    /// <summary>When a drip lesson opens for this student, or null when it is open from the start.</summary>
    public static DateTime? LessonOpensUtc(Lesson l, CourseModule? module, DateTime joinedUtc)
    {
        var days = l.DripDays ?? module?.DripDays;
        return days is null ? null : joinedUtc.AddDays(days.Value);
    }

    public static bool IsPublishedNow(WorkItem w) => w.IsPublished && (w.PublishUtc is null || w.PublishUtc <= DateTime.UtcNow);
}

public static class QuizRules
{
    public static List<string> Options(QuizQuestion q)
    {
        if (string.IsNullOrEmpty(q.OptionsJson)) return [];
        try { return JsonSerializer.Deserialize<List<string>>(q.OptionsJson) ?? []; }
        catch (JsonException) { return []; }
    }

    public static bool IsManual(QuestionType t) => t is QuestionType.ShortAnswer or QuestionType.LongAnswer;

    /// <summary>Points for a choice question, or null for a short or long answer (the Teacher marks those).</summary>
    public static decimal? AutoPoints(QuizQuestion q, string? answer)
    {
        if (IsManual(q.Type)) return null;
        var given = Normalize(answer);
        var right = Normalize(q.CorrectAnswer);
        return given.Length > 0 && given == right ? q.Points : 0;
    }

    // "2,0" and "0,2" are the same answer; "True" and "true" too.
    private static string Normalize(string? s) =>
        string.Join(",", (s ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => x.ToLowerInvariant()).Order());

    /// <summary>Last moment the student may submit this attempt.</summary>
    public static DateTime? Deadline(WorkItem quiz, QuizAttempt attempt)
    {
        DateTime? byTimer = quiz.TimeLimitMinutes is > 0 ? attempt.StartedUtc.AddMinutes(quiz.TimeLimitMinutes.Value) : null;
        if (byTimer is null) return quiz.ClosesUtc;
        return quiz.ClosesUtc is not null && quiz.ClosesUtc < byTimer ? quiz.ClosesUtc : byTimer;
    }
}
