using CB_Skool.Data;

namespace CB_Skool.Services;

/// <summary>Works out when a (possibly repeating) event happens. Repeating events have no end date for now.</summary>
public static class EventOccurrences
{
    public static IEnumerable<DateTime> Between(CalendarEvent e, DateTime fromUtc, DateTime toUtc)
    {
        if (e.Recurrence == EventRecurrence.None)
        {
            if (e.StartUtc >= fromUtc && e.StartUtc < toUtc) yield return e.StartUtc;
            yield break;
        }

        // Cap the loop so a far-away range can never run for long.
        for (var n = 0; n < 2000; n++)
        {
            var start = Nth(e, n);
            if (start >= toUtc) yield break;
            if (start >= fromUtc) yield return start;
        }
    }

    /// <summary>The occurrence that is running now or comes next.</summary>
    public static DateTime Next(CalendarEvent e, DateTime nowUtc)
    {
        if (e.Recurrence == EventRecurrence.None) return e.StartUtc;
        for (var n = 0; n < 5000; n++)
        {
            var start = Nth(e, n);
            if (start.AddMinutes(e.DurationMinutes) >= nowUtc) return start;
        }
        return e.StartUtc;
    }

    /// <summary>The latest occurrence that has already started (or the first one when none has). Attendance is taken for this one.</summary>
    public static DateTime Latest(CalendarEvent e, DateTime nowUtc)
    {
        if (e.Recurrence == EventRecurrence.None || e.StartUtc > nowUtc) return e.StartUtc;
        var last = e.StartUtc;
        for (var n = 1; n < 5000; n++)
        {
            var start = Nth(e, n);
            if (start > nowUtc) break;
            last = start;
        }
        return last;
    }

    private static DateTime Nth(CalendarEvent e, int n) => e.Recurrence switch
    {
        EventRecurrence.Weekly => e.StartUtc.AddDays(7 * n),
        EventRecurrence.Monthly => e.StartUtc.AddMonths(n),
        _ => e.StartUtc
    };
}
