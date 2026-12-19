using Booking.Domain.Catalog;

namespace Booking.Domain.Scheduling;

// One bookable time of one doctor
public class Slot
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public DateTime StartsAt { get; set; }   // always UTC
    public DateTime EndsAt { get; set; }
    public SlotStatus Status { get; set; } = SlotStatus.Available;

    public Doctor Doctor { get; set; } = null!;
}