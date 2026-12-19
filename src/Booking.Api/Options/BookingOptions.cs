using System.ComponentModel.DataAnnotations;

namespace Booking.Api.Options;

public class BookingOptions
{
    [Range(1, 168)]
    public int CancelWindowHours { get; set; }
}