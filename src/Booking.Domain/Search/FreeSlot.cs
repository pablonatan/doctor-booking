namespace Booking.Domain.Search;

public record FreeSlot(int Id, DateTimeOffset StartsAt, DateTimeOffset EndsAt);