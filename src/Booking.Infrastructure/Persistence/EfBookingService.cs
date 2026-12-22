using Booking.Domain.Errors;
using Booking.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;

namespace Booking.Infrastructure.Persistence;

public class EfBookingService(BookingDbContext db) : IBookingService
{
    public async Task<BookedAppointment> BookAsync(int memberId, int slotId, CancellationToken ct)
    {
        // 1. Read what the checks need (nothing is changed here)
        var slot = await db.Slots
            .Where(s => s.Id == slotId)
            .Select(s => new
            {
                s.StartsAt,
                DoctorId = s.Doctor.Id,
                DoctorName = s.Doctor.Name,
                s.Doctor.SpecialtyId,
                s.Doctor.City.TimeZone,
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Slot", slotId);

        var planId = await db.Members
            .Where(m => m.Id == memberId)
            .Select(m => (int?)m.PlanId)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Member", memberId);

        // 2. Business rules (422)
        if (slot.StartsAt <= DateTime.UtcNow)
            throw new BusinessRuleException("This time has already passed.");

        var covered = await db.PlanSpecialties
            .AnyAsync(ps => ps.PlanId == planId && ps.SpecialtyId == slot.SpecialtyId, ct);
        if (!covered)
            throw new BusinessRuleException("Your plan does not cover this specialty.");

        // 3. Decide and write in one step, inside one transaction
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var changed = await db.Slots
            .Where(s => s.Id == slotId && s.Status == SlotStatus.Available)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.Status, SlotStatus.Booked), ct);

        if (changed == 0)
            throw SlotTaken(slotId);   // someone was faster (or the slot is blocked)

        var appointment = new Appointment { SlotId = slotId, MemberId = memberId, BookedAt = DateTime.UtcNow };
        db.Appointments.Add(appointment);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException e) when (IsBookedSlotIndex(e))
        {
            throw SlotTaken(slotId);   // the second lock: the unique index
        }

        await transaction.CommitAsync(ct);

        var zone = TimeZoneInfo.FindSystemTimeZoneById(slot.TimeZone);
        return new BookedAppointment(
            appointment.Id, slotId, appointment.Status.ToString(),
            TimeZoneInfo.ConvertTime(new DateTimeOffset(slot.StartsAt, TimeSpan.Zero), zone),
            new DoctorRef(slot.DoctorId, slot.DoctorName));
    }

    static ConflictException SlotTaken(int slotId) =>
        new("SLOT_TAKEN", $"Slot {slotId} was booked by someone else.");

    // ORA-00001 on the "one Booked appointment per slot" index
    static bool IsBookedSlotIndex(DbUpdateException e) =>
        e.InnerException is OracleException { Number: 1 } oracle
        && oracle.Message.Contains("UX_APPOINTMENTS_BOOKED_SLOT");
}