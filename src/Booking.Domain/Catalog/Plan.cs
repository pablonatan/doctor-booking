namespace Booking.Domain.Catalog;

public class Plan
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public List<PlanSpecialty> Specialties { get; set; } = [];
}