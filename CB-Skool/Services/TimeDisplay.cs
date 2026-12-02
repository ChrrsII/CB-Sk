namespace CB_Skool.Services;

public static class TimeDisplay
{
    /// <summary>Converts a stored UTC time to the user's time zone (from the "time_zone" claim, set in A3).</summary>
    public static DateTime ToUserTime(DateTime utc, string? timeZoneId)
    {
        utc = DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        if (string.IsNullOrEmpty(timeZoneId)) return utc.ToLocalTime();
        try
        {
            return TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.FindSystemTimeZoneById(timeZoneId));
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            return utc.ToLocalTime();
        }
    }
}
