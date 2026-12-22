using Booking.Domain.Members;

namespace Booking.Domain.Scheduling;

// One member in one slot. Never deleted: a cancel only changes the status.
public class Appointment
{
    public int Id { get; set; }
    public int SlotId { get; set; }
    public int MemberId { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;
    public DateTime BookedAt { get; set; }   // UTC

    public Slot Slot { get; set; } = null!;
    public Member Member { get; set; } = null!;
}