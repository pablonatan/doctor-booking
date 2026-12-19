namespace Booking.Domain.Catalog;

public class City
{
    public int Id { get; set; }          // official IBGE code
    public string Name { get; set; } = "";
    public string State { get; set; } = "";
    public string TimeZone { get; set; } = "";
}