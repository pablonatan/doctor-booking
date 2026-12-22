namespace Booking.Api.Contracts;

public record BookAppointmentRequest
{
    public required int SlotId { get; init; }   // missing in the JSON -> 400
}