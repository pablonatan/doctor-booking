using Booking.Domain.Catalog;

namespace Booking.Domain.Members;

// The person who books (a member of a health plan)
public class Member
{
    public int Id { get; set; }
    public int PlanId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";

    public Plan Plan { get; set; } = null!;
}