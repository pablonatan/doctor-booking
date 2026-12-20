namespace Booking.Domain.Search;

// One line of the doctor search, with only what the screen shows
public record DoctorSummary(
    int Id,
    string Name,
    string Specialty,
    string Address,
    DateTimeOffset? NextFreeSlot);