// BusinessRuleException.cs
namespace Booking.Domain.Errors;

// The request is valid, but a rule says no (422 in the API contract).
public class BusinessRuleException(string message) : Exception(message);