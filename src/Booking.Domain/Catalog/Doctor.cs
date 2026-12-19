namespace Booking.Domain.Catalog;

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string License { get; set; } = "";
    public int SpecialtyId { get; set; }
    public int CityId { get; set; }
    public string Address { get; set; } = "";
    public bool Active { get; set; } = true;

    public Specialty Specialty { get; set; } = null!;
    public City City { get; set; } = null!;
}