using Microsoft.AspNetCore.Mvc;
using Npgsql;
using NmdBooking.Api.Data;
using NmdBooking.Api.Models;
using NmdBooking.Api.Services;

namespace NmdBooking.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly BookingRepository _repo;
    private readonly long _demoUserId;

    public BookingsController(BookingRepository repo, IConfiguration config)
    {
        _repo = repo;
        // Login-ul nu e în demo: toate rezervările se fac pe utilizatorul de test din appsettings.json.
        _demoUserId = config.GetValue<long>("Demo:UserId", 1);
    }

    /// <summary>Face o rezervare (SCRUM-196).</summary>
    [HttpPost]
    public async Task<ActionResult<BookingInfo>> Create(CreateBookingRequest req)
    {
        if (!SlotCalculator.AllowedDurations.Contains(req.DurationMinutes))
            return BadRequest(new ErrorResponse("Durata poate fi doar 60 sau 90 de minute."));
        if (!DateOnly.TryParseExact(req.Date, "yyyy-MM-dd", out var day) ||
            !TimeSpan.TryParseExact(req.StartTime, @"hh\:mm", null, out var start))
            return BadRequest(new ErrorResponse("Data sau ora nu sunt valide."));

        var field = await _repo.GetFieldAsync(req.FieldId);
        if (field is null) return NotFound(new ErrorResponse("Terenul nu există."));

        var duration = TimeSpan.FromMinutes(req.DurationMinutes);
        var hours = await _repo.GetOpeningHoursAsync(req.FieldId, LocalTime.DayOfWeekMondayFirst(day));
        if (hours is null || start < hours.Value.Open || start + duration > hours.Value.Close)
            return BadRequest(new ErrorResponse("Terenul nu e deschis la ora aleasă."));

        var startUtc = LocalTime.ToUtc(day, start);
        var endUtc = startUtc + duration;
        if (startUtc <= DateTime.UtcNow)
            return BadRequest(new ErrorResponse("Nu poți rezerva o oră care a trecut."));

        var price = field.PricePerHour * req.DurationMinutes / 60m;

        long id;
        try
        {
            id = await _repo.CreateBookingAsync(req.FieldId, _demoUserId, startUtc, endUtc, price);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            // Regula no_double_booking din baza de date (SCRUM-198).
            return Conflict(new ErrorResponse("Ora aceasta e deja rezervată. Alege altă oră."));
        }

        var created = (await _repo.GetBookingsForPlayerAsync(_demoUserId)).First(b => b.Id == id);
        return Created($"/api/bookings/{id}", created);
    }

    /// <summary>Rezervările utilizatorului de test (SCRUM-197).</summary>
    [HttpGet("my")]
    public async Task<ActionResult<List<BookingInfo>>> GetMine() =>
        await _repo.GetBookingsForPlayerAsync(_demoUserId);

    /// <summary>Anulează o rezervare viitoare (SCRUM-197).</summary>
    [HttpPost("{id:long}/cancel")]
    public async Task<IActionResult> Cancel(long id)
    {
        var ok = await _repo.CancelBookingAsync(id, _demoUserId);
        return ok ? NoContent() : BadRequest(new ErrorResponse("Rezervarea nu poate fi anulată."));
    }
}
