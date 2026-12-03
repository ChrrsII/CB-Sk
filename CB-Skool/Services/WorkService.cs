using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

public enum WorkStatus
{
    NotStarted,
    Submitted,
    Late,
    Missing,
    Graded,
    Returned
}

public record WorkRow(WorkItem Item, WorkStatus Status, decimal? Score, decimal Max);

/// <summary>Works out what a student sees for each assignment, quiz and external form of a course.</summary>
public class WorkService(AppDbContext db)
{
    public async Task<List<WorkRow>> GetRowsAsync(int courseId, string studentId)
    {
        var now = DateTime.UtcNow;
        var items = (await db.WorkItems.Where(w => w.CourseId == courseId && w.IsPublished).ToListAsync())
            .Where(CourseRules.IsPublishedNow)
            .OrderBy(w => w.DueUtc ?? w.ClosesUtc ?? DateTime.MaxValue).ThenBy(w => w.Id).ToList();
        var ids = items.Select(i => i.Id).ToList();

        var subs = await db.WorkSubmissions.Where(s => s.StudentId == studentId && ids.Contains(s.WorkItemId)).ToListAsync();
        var attempts = await db.QuizAttempts
            .Where(a => a.StudentId == studentId && ids.Contains(a.WorkItemId) && a.SubmittedUtc != null).ToListAsync();
        var quizMax = await db.QuizQuestions.Where(q => ids.Contains(q.WorkItemId))
            .GroupBy(q => q.WorkItemId).Select(g => new { g.Key, Total = g.Sum(q => q.Points) }).ToDictionaryAsync(x => x.Key, x => x.Total);

        var rows = new List<WorkRow>();
        foreach (var w in items)
        {
            if (w.Type == WorkType.Quiz)
            {
                var mine = attempts.Where(a => a.WorkItemId == w.Id).ToList();
                var best = mine.Where(a => a.Score != null).OrderByDescending(a => a.Score).FirstOrDefault();
                var max = quizMax.GetValueOrDefault(w.Id);
                WorkStatus status;
                if (mine.Count == 0) status = w.ClosesUtc is not null && w.ClosesUtc < now ? WorkStatus.Missing : WorkStatus.NotStarted;
                else if (mine.Any(a => a.NeedsGrading) && best is null) status = WorkStatus.Submitted;
                else status = mine.All(a => a.NeedsGrading) ? WorkStatus.Submitted : WorkStatus.Graded;
                rows.Add(new WorkRow(w, status, best?.Score, max));
                continue;
            }

            var sub = subs.FirstOrDefault(s => s.WorkItemId == w.Id);
            WorkStatus st;
            if (sub is null) st = w.DueUtc is not null && w.DueUtc < now ? WorkStatus.Missing : WorkStatus.NotStarted;
            else if (sub.Status == SubmissionStatus.Returned) st = WorkStatus.Returned;
            else if (sub.Status == SubmissionStatus.Graded) st = WorkStatus.Graded;
            else st = sub.IsLate ? WorkStatus.Late : WorkStatus.Submitted;
            rows.Add(new WorkRow(w, st, sub?.Score, w.MaxScore));
        }
        return rows;
    }
}
