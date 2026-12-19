// NotFoundException.cs
namespace Booking.Domain.Errors;

public class NotFoundException(string resource, object id)
    : Exception($"{resource} {id} was not found.");