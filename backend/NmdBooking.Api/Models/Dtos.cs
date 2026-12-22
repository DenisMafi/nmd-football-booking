namespace NmdBooking.Api.Models;

// Ce trimite API-ul către frontend (se transformă automat în JSON).

public record FieldSummary(
    long Id,
    string Name,
    string VenueName,
    string Area,
    string Size,          // "5v5", "6v6", "7v7", "11v11"
    string Surface,       // "synthetic", "indoor_parquet", ...
    bool IsIndoor,
    decimal PricePerHour,
    int FreeSlotsToday);

public record FieldDetails(
    long Id,
    string Name,
    string VenueName,
    string Area,
    string Address,
    string Size,
    string Surface,
    bool IsIndoor,
    decimal PricePerHour,
    string? Description,
    string? VenueDescription);

public record Slot(
    string Start,          // ora locală, ex. "19:00"
    string End,            // ora locală, ex. "20:00"
    DateTime StartUtc,
    DateTime EndUtc,
    bool Available);

public record BookingInfo(
    long Id,
    long FieldId,
    string FieldName,
    string VenueName,
    string Area,
    DateTime StartUtc,
    DateTime EndUtc,
    string Date,          // ziua locală, ex. "2026-12-23"
    string Start,         // ora locală de început
    string End,           // ora locală de sfârșit
    int DurationMinutes,
    decimal TotalPrice,
    string Status);       // "confirmed", "cancelled", "completed"

// Ce trimite frontend-ul când face o rezervare.
public record CreateBookingRequest(
    long FieldId,
    string Date,          // "2026-12-23"
    string StartTime,     // "19:00"
    int DurationMinutes); // 60 sau 90

public record ErrorResponse(string Message);
