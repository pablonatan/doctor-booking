using Booking.Domain.Catalog;
using Booking.Domain.Search;
using Booking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Booking.Domain.Scheduling;

namespace Booking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Oracle")
            ?? throw new InvalidOperationException("Connection string 'Oracle' not found.");

        services.AddDbContext<BookingDbContext>(options => options
            .UseOracle(connectionString)
            .UseUpperSnakeCaseNamingConvention()
            .UseSeeding((db, _) => DbSeeder.Seed(db)));

        services.AddScoped<ICatalogRepository, EfCatalogRepository>();
        services.AddScoped<IDoctorSearch, EfDoctorSearch>();
        services.AddScoped<IBookingService, EfBookingService>();



        return services;
    }
}