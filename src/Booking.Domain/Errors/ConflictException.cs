namespace Booking.Domain.Errors;

// The request lost to the current state of the data (409 in the API contract).
// Code is what the apps switch on, never the message.
public class ConflictException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}