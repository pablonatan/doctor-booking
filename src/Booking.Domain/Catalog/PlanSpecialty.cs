namespace Booking.Domain.Catalog;

// Which specialties each plan covers
public class PlanSpecialty
{
    public int PlanId { get; set; }
    public int SpecialtyId { get; set; }

    public Plan Plan { get; set; } = null!;
    public Specialty Specialty { get; set; } = null!;
}