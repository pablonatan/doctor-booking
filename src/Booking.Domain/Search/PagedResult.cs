namespace Booking.Domain.Search;

// The shape of every paginated list in the API contract
public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);