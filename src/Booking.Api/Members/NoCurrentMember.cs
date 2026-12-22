// NoCurrentMember.cs
namespace Booking.Api.Members;

// Every other environment, until login exists: nobody is logged in.
public class NoCurrentMember : ICurrentMember
{
    public int? Id => null;
}