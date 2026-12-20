using Booking.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Persistence;

public class EfCatalogRepository(BookingDbContext db) : ICatalogRepository
{
    public async Task<IReadOnlyList<Specialty>> ListSpecialtiesAsync(CancellationToken ct) =>
        await db.Specialties.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct);

    public async Task<Specialty?> FindSpecialtyAsync(int id, CancellationToken ct) =>
        await db.Specialties.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<City>> SearchCitiesAsync(string search, CancellationToken ct) =>
        await db.Cities
            .AsNoTracking()
            .Where(c => EF.Functions.Collate(c.Name, "BINARY_AI").Contains(search))
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
}