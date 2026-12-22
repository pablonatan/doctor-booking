// ICurrentMember.cs
namespace Booking.Api.Members;

// Who is calling. Today: a header in Development. Post 20: the JWT.
public interface ICurrentMember
{
    int? Id { get; }
}