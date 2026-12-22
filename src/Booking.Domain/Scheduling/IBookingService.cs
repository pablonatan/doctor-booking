// IBookingService.cs
namespace Booking.Domain.Scheduling;

public interface IBookingService
{
    Task<BookedAppointment> BookAsync(int memberId, int slotId, CancellationToken ct);
}