using Booking.Domain.Errors;
using Booking.Domain.Scheduling;
using Booking.Domain.Search;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Persistence;

public class EfDoctorSearch(BookingDbContext db) : IDoctorSearch
{
    public async Task<PagedResult<DoctorSummary>> SearchDoctorsAsync(
        int specialtyId, int cityId, int page, int pageSize, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var doctors = db.Doctors
            .Where(d => d.Active)
            .Where(d => d.SpecialtyId == specialtyId && d.CityId == cityId);

        var total = await doctors.CountAsync(ct);

        var items = await doctors
            .OrderBy(d => d.Name)
            .ThenBy(d => d.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DoctorSummary(
                d.Id,
                d.Name,
                d.Specialty.Name,
                d.Address,
                ToLocal(
                    db.Slots
                        .Where(s => s.DoctorId == d.Id && s.Status == SlotStatus.Available && s.StartsAt > now)
                        .Min(s => (DateTime?)s.StartsAt),
                    d.City.TimeZone)))
            .ToListAsync(ct);

        return new PagedResult<DoctorSummary>(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<FreeSlot>> ListFreeSlotsAsync(
        int doctorId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        var timeZone = await db.Doctors
            .Where(d => d.Id == doctorId && d.Active)
            .Select(d => d.City.TimeZone)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Doctor", doctorId);

        // "from" and "to" are days in the doctor's city. The slots are in UTC.
        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        var fromUtc = TimeZoneInfo.ConvertTimeToUtc(from.ToDateTime(TimeOnly.MinValue), zone);
        var toUtc = TimeZoneInfo.ConvertTimeToUtc(to.AddDays(1).ToDateTime(TimeOnly.MinValue), zone);
        var now = DateTime.UtcNow;

        return await db.Slots
            .Where(s => s.DoctorId == doctorId && s.Status == SlotStatus.Available)
            .Where(s => s.StartsAt >= fromUtc && s.StartsAt < toUtc && s.StartsAt > now)
            .OrderBy(s => s.StartsAt)
            .Select(s => new FreeSlot(s.Id, ToLocal(s.StartsAt, timeZone)!.Value, ToLocal(s.EndsAt, timeZone)!.Value))
            .ToListAsync(ct);

    }

    // UTC from the database -> the time in the doctor's city, with its offset (-03:00)
    static DateTimeOffset? ToLocal(DateTime? utc, string timeZone)
    {
        if (utc is null)
            return null;

        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        return TimeZoneInfo.ConvertTime(new DateTimeOffset(utc.Value, TimeSpan.Zero), zone);
    }
}