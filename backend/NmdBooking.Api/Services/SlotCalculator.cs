using NmdBooking.Api.Models;

namespace NmdBooking.Api.Services;

/// <summary>
/// Calculează orele de început posibile într-o zi și dacă sunt libere.
/// Nu atinge baza de date: primește programul și rezervările existente.
/// </summary>
public static class SlotCalculator
{
    public static readonly int[] AllowedDurations = { 60, 90 };

    public static List<Slot> Calculate(
        DateOnly date,
        TimeSpan openTime,
        TimeSpan closeTime,
        int durationMinutes,
        IReadOnlyList<(DateTime StartUtc, DateTime EndUtc)> takenUtc,
        DateTime nowUtc)
    {
        var slots = new List<Slot>();
        var duration = TimeSpan.FromMinutes(durationMinutes);

        // Un slot nou la fiecare oră fixă, cât timp se termină până la închidere.
        for (var t = openTime; t + duration <= closeTime; t += TimeSpan.FromHours(1))
        {
            var startUtc = LocalTime.ToUtc(date, t);
            var endUtc = startUtc + duration;

            // Două intervale se suprapun dacă fiecare începe înainte să se termine celălalt.
            var overlaps = takenUtc.Any(b => startUtc < b.EndUtc && b.StartUtc < endUtc);
            var inPast = startUtc <= nowUtc;

            slots.Add(new Slot(
                Start: Format(t),
                End: Format(t + duration),
                StartUtc: startUtc,
                EndUtc: endUtc,
                Available: !overlaps && !inPast));
        }
        return slots;
    }

    public static string Format(TimeSpan t) => $"{(int)t.TotalHours:00}:{t.Minutes:00}";
}
