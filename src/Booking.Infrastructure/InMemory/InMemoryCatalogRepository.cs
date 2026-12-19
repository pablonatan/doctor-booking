using Booking.Domain.Catalog;

namespace Booking.Infrastructure.InMemory;

public class InMemoryCatalogRepository : ICatalogRepository
{
    private static readonly List<Specialty> Specialties =
    [
        new() { Id = 1, Name = "Cardiology" },
        new() { Id = 2, Name = "Dermatology" },
        new() { Id = 3, Name = "Pediatrics" },
    ];

    private static readonly List<City> Cities =
    [
        new() { Id = 3509502, Name = "Campinas", State = "SP" },
        new() { Id = 2504009, Name = "Campina Grande", State = "PB" },
        new() { Id = 3550308, Name = "São Paulo", State = "SP" },
        new() { Id = 3170206, Name = "Uberlândia", State = "MG" },
    ];

    public Task<IReadOnlyList<Specialty>> ListSpecialtiesAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Specialty>>(Specialties);

    public Task<Specialty?> FindSpecialtyAsync(int id, CancellationToken ct) =>
        Task.FromResult(Specialties.FirstOrDefault(s => s.Id == id));

    public Task<IReadOnlyList<City>> SearchCitiesAsync(string search, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<City>>(
            Cities.Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList());
}