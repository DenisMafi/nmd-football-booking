namespace NmdBooking.Api.Services;

/// <summary>
/// Baza de date ține orele în UTC; utilizatorii gândesc în ora României.
/// Clasa asta face conversiile într-un singur loc.
/// </summary>
public static class LocalTime
{
    public static readonly TimeZoneInfo Zone = FindRomaniaZone();

    private static TimeZoneInfo FindRomaniaZone()
    {
        // Pe Linux/macOS și pe Windows cu .NET 6+ merge numele IANA;
        // varianta Windows e păstrată ca rezervă.
        foreach (var id in new[] { "Europe/Bucharest", "GTB Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
        }
        return TimeZoneInfo.Utc;
    }

    public static DateTime ToUtc(DateOnly date, TimeSpan time)
    {
        var local = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.FromTimeSpan(time)), DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(local, Zone);
    }

    public static DateTime ToLocal(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);

    public static DateOnly Today() => DateOnly.FromDateTime(ToLocal(DateTime.UtcNow));

    /// <summary>0 = luni ... 6 = duminică, ca în tabelul opening_hours.</summary>
    public static short DayOfWeekMondayFirst(DateOnly date) => (short)(((int)date.DayOfWeek + 6) % 7);
}
