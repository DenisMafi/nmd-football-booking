using Npgsql;
using NmdBooking.Api.Models;
using NmdBooking.Api.Services;

namespace NmdBooking.Api.Data;

/// <summary>
/// Toate interogările SQL ale aplicației, într-un singur loc.
/// Folosim Npgsql direct (SQL scris de mână), ca să se vadă exact ce se cere bazei de date.
/// </summary>
public class BookingRepository
{
    private readonly NpgsqlDataSource _db;

    public BookingRepository(NpgsqlDataSource db) => _db = db;

    // ---------- Terenuri ----------

    public async Task<List<(FieldDetails Field, TimeSpan? Open, TimeSpan? Close)>> GetFieldsAsync(short dayOfWeek)
    {
        const string sql = @"
            SELECT f.id, f.name, v.name, v.area, v.address, f.size::text, f.surface::text,
                   f.is_indoor, f.base_price_per_hour, f.description, v.description,
                   oh.open_time, oh.close_time
            FROM fields f
            JOIN venues v ON v.id = f.venue_id
            LEFT JOIN opening_hours oh ON oh.field_id = f.id AND oh.day_of_week = @dow
            WHERE f.is_active
            ORDER BY f.id";

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("dow", dayOfWeek);
        await using var r = await cmd.ExecuteReaderAsync();

        var list = new List<(FieldDetails, TimeSpan?, TimeSpan?)>();
        while (await r.ReadAsync())
        {
            list.Add((ReadField(r),
                r.IsDBNull(11) ? null : r.GetFieldValue<TimeSpan>(11),
                r.IsDBNull(12) ? null : r.GetFieldValue<TimeSpan>(12)));
        }
        return list;
    }

    public async Task<FieldDetails?> GetFieldAsync(long id)
    {
        const string sql = @"
            SELECT f.id, f.name, v.name, v.area, v.address, f.size::text, f.surface::text,
                   f.is_indoor, f.base_price_per_hour, f.description, v.description
            FROM fields f
            JOIN venues v ON v.id = f.venue_id
            WHERE f.id = @id AND f.is_active";

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? ReadField(r) : null;
    }

    private static FieldDetails ReadField(NpgsqlDataReader r) => new(
        Id: r.GetInt64(0),
        Name: r.GetString(1),
        VenueName: r.GetString(2),
        Area: r.GetString(3),
        Address: r.GetString(4),
        Size: r.GetString(5),
        Surface: r.GetString(6),
        IsIndoor: r.GetBoolean(7),
        PricePerHour: r.GetDecimal(8),
        Description: r.IsDBNull(9) ? null : r.GetString(9),
        VenueDescription: r.IsDBNull(10) ? null : r.GetString(10));

    public async Task<(TimeSpan Open, TimeSpan Close)?> GetOpeningHoursAsync(long fieldId, short dayOfWeek)
    {
        const string sql = @"
            SELECT open_time, close_time FROM opening_hours
            WHERE field_id = @fid AND day_of_week = @dow";

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("fid", fieldId);
        cmd.Parameters.AddWithValue("dow", dayOfWeek);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return (r.GetFieldValue<TimeSpan>(0), r.GetFieldValue<TimeSpan>(1));
    }

    /// <summary>Rezervările active ale unui teren care ating intervalul dat.</summary>
    public async Task<List<(DateTime StartUtc, DateTime EndUtc)>> GetTakenAsync(long fieldId, DateTime fromUtc, DateTime toUtc)
    {
        const string sql = @"
            SELECT start_at, end_at FROM bookings
            WHERE field_id = @fid
              AND status <> 'cancelled'
              AND start_at < @toUtc AND end_at > @fromUtc";

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("fid", fieldId);
        cmd.Parameters.AddWithValue("fromUtc", fromUtc);
        cmd.Parameters.AddWithValue("toUtc", toUtc);
        await using var r = await cmd.ExecuteReaderAsync();

        var list = new List<(DateTime, DateTime)>();
        while (await r.ReadAsync())
            list.Add((r.GetFieldValue<DateTime>(0), r.GetFieldValue<DateTime>(1)));
        return list;
    }

    // ---------- Rezervări ----------

    /// <summary>
    /// Salvează rezervarea. Dacă între timp altcineva a luat ora,
    /// PostgreSQL o refuză (constrângerea no_double_booking) și aruncă PostgresException cu codul 23P01.
    /// </summary>
    public async Task<long> CreateBookingAsync(long fieldId, long playerId, DateTime startUtc, DateTime endUtc, decimal price)
    {
        const string sql = @"
            INSERT INTO bookings (field_id, player_id, start_at, end_at, total_price)
            VALUES (@fid, @pid, @startAt, @endAt, @price)
            RETURNING id";

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("fid", fieldId);
        cmd.Parameters.AddWithValue("pid", playerId);
        cmd.Parameters.AddWithValue("startAt", startUtc);
        cmd.Parameters.AddWithValue("endAt", endUtc);
        cmd.Parameters.AddWithValue("price", price);
        return (long)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<List<BookingInfo>> GetBookingsForPlayerAsync(long playerId)
    {
        const string sql = @"
            SELECT b.id, b.field_id, f.name, v.name, v.area, b.start_at, b.end_at,
                   b.total_price, b.status::text
            FROM bookings b
            JOIN fields f ON f.id = b.field_id
            JOIN venues v ON v.id = f.venue_id
            WHERE b.player_id = @pid
            ORDER BY b.start_at";

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("pid", playerId);
        await using var r = await cmd.ExecuteReaderAsync();

        var list = new List<BookingInfo>();
        while (await r.ReadAsync())
        {
            var startUtc = r.GetFieldValue<DateTime>(5);
            var endUtc = r.GetFieldValue<DateTime>(6);
            var startLocal = LocalTime.ToLocal(startUtc);
            var endLocal = LocalTime.ToLocal(endUtc);
            list.Add(new BookingInfo(
                Id: r.GetInt64(0),
                FieldId: r.GetInt64(1),
                FieldName: r.GetString(2),
                VenueName: r.GetString(3),
                Area: r.GetString(4),
                StartUtc: startUtc,
                EndUtc: endUtc,
                Date: startLocal.ToString("yyyy-MM-dd"),
                Start: startLocal.ToString("HH:mm"),
                End: endLocal.ToString("HH:mm"),
                DurationMinutes: (int)(endUtc - startUtc).TotalMinutes,
                TotalPrice: r.GetDecimal(7),
                Status: r.GetString(8)));
        }
        return list;
    }

    /// <summary>Anulează o rezervare viitoare a jucătorului. Întoarce false dacă nu s-a putut.</summary>
    public async Task<bool> CancelBookingAsync(long bookingId, long playerId)
    {
        const string sql = @"
            UPDATE bookings
            SET status = 'cancelled', cancelled_at = now(), cancelled_by = @pid
            WHERE id = @id AND player_id = @pid
              AND status = 'confirmed' AND start_at > now()";

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("id", bookingId);
        cmd.Parameters.AddWithValue("pid", playerId);
        return await cmd.ExecuteNonQueryAsync() == 1;
    }
}
