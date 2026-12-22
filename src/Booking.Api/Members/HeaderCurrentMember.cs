// HeaderCurrentMember.cs
namespace Booking.Api.Members;

// Development only: reads the member id from the X-Member-Id header.
public class HeaderCurrentMember(IHttpContextAccessor http) : ICurrentMember
{
    public int? Id =>
        int.TryParse(http.HttpContext?.Request.Headers["X-Member-Id"], out var id) ? id : null;
}