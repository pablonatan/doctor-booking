// BookedAppointment.cs: what POST /appointments answers
namespace Booking.Domain.Scheduling;

public record BookedAppointment(int Id, int SlotId, string Status, DateTimeOffset StartsAt, DoctorRef Doctor);

public record DoctorRef(int Id, string Name);