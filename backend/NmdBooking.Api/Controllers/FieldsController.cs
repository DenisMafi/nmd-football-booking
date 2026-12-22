using Microsoft.AspNetCore.Mvc;
using NmdBooking.Api.Data;
using NmdBooking.Api.Models;
using NmdBooking.Api.Services;

namespace NmdBooking.Api.Controllers;

[ApiController]
[Route("api/fields")]
public class FieldsController : ControllerBase
{
    private readonly BookingRepository _repo;

    public FieldsController(BookingRepository repo) => _repo = repo;

    /// <summary>Lista terenurilor, cu numărul de ore libere azi (SCRUM-192).</summary>
    [HttpGet]
    public async Task<ActionResult<List<FieldSummary>>> GetAll()
    {
        var today = LocalTime.Today();
        var dayStartUtc = LocalTime.ToUtc(today, TimeSpan.Zero);
        var dayEndUtc = LocalTime.ToUtc(today.AddDays(1), TimeSpan.Zero);
        var fields = await _repo.GetFieldsAsync(LocalTime.DayOfWeekMondayFirst(today));

        var result = new List<FieldSummary>();
        foreach (var (f, open, close) in fields)
        {
            var free = 0;
            if (open is not null && close is not null)
            {
                var taken = await _repo.GetTakenAsync(f.Id, dayStartUtc, dayEndUtc);
                free = SlotCalculator.Calculate(today, open.Value, close.Value, 60, taken, DateTime.UtcNow)
                    .Count(s => s.Available);
            }
            result.Add(new FieldSummary(f.Id, f.Name, f.VenueName, f.Area, f.Size, f.Surface,
                f.IsIndoor, f.PricePerHour, free));
        }
        return result;
    }

    /// <summary>Detaliile unui teren (SCRUM-194).</summary>
    [HttpGet("{id:long}")]
    public async Task<ActionResult<FieldDetails>> GetOne(long id)
    {
        var field = await _repo.GetFieldAsync(id);
        return field is null ? NotFound(new ErrorResponse("Terenul nu există.")) : field;
    }

    /// <summary>
    /// Orele dintr-o zi și dacă sunt libere (SCRUM-195).
    /// Exemplu: GET /api/fields/1/slots?date=2026-12-23&amp;duration=60
    /// </summary>
    [HttpGet("{id:long}/slots")]
    public async Task<ActionResult<List<Slot>>> GetSlots(long id, [FromQuery] string date, [FromQuery] int duration = 60)
    {
        if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out var day))
            return BadRequest(new ErrorResponse("Data trebuie să fie în formatul AAAA-LL-ZZ."));
        if (!SlotCalculator.AllowedDurations.Contains(duration))
            return BadRequest(new ErrorResponse("Durata poate fi doar 60 sau 90 de minute."));
        if (await _repo.GetFieldAsync(id) is null)
            return NotFound(new ErrorResponse("Terenul nu există."));

        var hours = await _repo.GetOpeningHoursAsync(id, LocalTime.DayOfWeekMondayFirst(day));
        if (hours is null) return new List<Slot>(); // închis în ziua asta

        var taken = await _repo.GetTakenAsync(id,
            LocalTime.ToUtc(day, TimeSpan.Zero),
            LocalTime.ToUtc(day.AddDays(1), TimeSpan.Zero));

        return SlotCalculator.Calculate(day, hours.Value.Open, hours.Value.Close, duration, taken, DateTime.UtcNow);
    }
}
