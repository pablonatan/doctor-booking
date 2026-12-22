using Booking.Domain.Catalog;
using Booking.Domain.Scheduling;
using Booking.Domain.Members;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Persistence;

public class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
{
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<PlanSpecialty> PlanSpecialties => Set<PlanSpecialty>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Slot> Slots => Set<Slot>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);
    }
}