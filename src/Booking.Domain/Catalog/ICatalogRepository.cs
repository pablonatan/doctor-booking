// ICatalogRepository.cs
namespace Booking.Domain.Catalog;

public interface ICatalogRepository
{
    Task<IReadOnlyList<Specialty>> ListSpecialtiesAsync(CancellationToken ct);
    Task<Specialty?> FindSpecialtyAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<City>> SearchCitiesAsync(string search, CancellationToken ct);
}