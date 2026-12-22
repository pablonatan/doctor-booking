using Booking.Domain.Catalog;
using Booking.Domain.Members;
using Booking.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Persistence;

public static class DbSeeder
{
    public static void Seed(DbContext db)
    {
        SeedCatalog(db);
        SeedSlots(db);
        SeedMembers(db);
    }

    static void SeedSlots(DbContext db)
    {
        if (db.Set<Slot>().Any())
            return;   // already seeded

        // Three more cardiologists in Campinas, so the search has something to page
        var cardiology = db.Set<Specialty>().Single(s => s.Name == "Cardiology");
        db.AddRange(
            new Doctor { Name = "Elisa Prado", License = "CRM-SP 100004", SpecialtyId = cardiology.Id, CityId = 3509502, Address = "Rua Barão de Jaguara, 300" },
            new Doctor { Name = "Fabio Lima", License = "CRM-SP 100005", SpecialtyId = cardiology.Id, CityId = 3509502, Address = "Av. Norte-Sul, 1500" },
            new Doctor { Name = "Gabriel Rocha", License = "CRM-SP 100006", SpecialtyId = cardiology.Id, CityId = 3509502, Address = "Rua Coronel Quirino, 80", Active = false });
        db.SaveChanges();

        var doctors = db.Set<Doctor>().Include(d => d.City).ToList();
        var count = 0;

        foreach (var doctor in doctors.Where(d => d.Name != "Fabio Lima"))   // Fabio has no slots yet
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(doctor.City.TimeZone);
            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTime.UtcNow, zone));

            for (var day = today.AddDays(1); day <= today.AddDays(14); day = day.AddDays(1))
            {
                if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                    continue;

                // 08:00 to 12:00 in the doctor's city, every 30 minutes
                for (var time = new TimeOnly(8, 0); time < new TimeOnly(12, 0); time = time.AddMinutes(30))
                {
                    var startsAt = TimeZoneInfo.ConvertTimeToUtc(day.ToDateTime(time), zone);
                    count++;
                    db.Add(new Slot
                    {
                        DoctorId = doctor.Id,
                        StartsAt = startsAt,
                        EndsAt = startsAt.AddMinutes(30),
                        Status = count % 3 == 0 ? SlotStatus.Booked : SlotStatus.Available,
                    });
                }
            }
        }

        db.SaveChanges();
    }

    static void SeedCatalog(DbContext db)
    {
        if (db.Set<Specialty>().Any())
            return;   // already seeded

        var cardiology = new Specialty { Name = "Cardiology" };
        var dermatology = new Specialty { Name = "Dermatology" };
        var pediatrics = new Specialty { Name = "Pediatrics" };

        var campinas = new City { Id = 3509502, Name = "Campinas", State = "SP", TimeZone = "America/Sao_Paulo" };
        var campinaGrande = new City { Id = 2504009, Name = "Campina Grande", State = "PB", TimeZone = "America/Fortaleza" };
        var saoPaulo = new City { Id = 3550308, Name = "São Paulo", State = "SP", TimeZone = "America/Sao_Paulo" };
        var uberlandia = new City { Id = 3170206, Name = "Uberlândia", State = "MG", TimeZone = "America/Sao_Paulo" };

        db.AddRange(cardiology, dermatology, pediatrics);
        db.AddRange(campinas, campinaGrande, saoPaulo, uberlandia);

        db.AddRange(
            new Plan
            {
                Name = "Basic",
                Specialties = [new() { Specialty = cardiology }, new() { Specialty = pediatrics }],
            },
            new Plan
            {
                Name = "Complete",
                Specialties = [new() { Specialty = cardiology }, new() { Specialty = dermatology }, new() { Specialty = pediatrics }],
            });

        db.AddRange(
            new Doctor { Name = "Ana Ribeiro", License = "CRM-SP 100001", Specialty = cardiology, City = campinas, Address = "Rua das Flores, 100" },
            new Doctor { Name = "Bruno Costa", License = "CRM-SP 100002", Specialty = pediatrics, City = campinas, Address = "Av. Brasil, 2000" },
            new Doctor { Name = "Carla Mendes", License = "CRM-MG 200001", Specialty = dermatology, City = uberlandia, Address = "Rua Goiás, 45" },
            new Doctor { Name = "Diego Alves", License = "CRM-SP 100003", Specialty = cardiology, City = saoPaulo, Address = "Av. Paulista, 900" });

        db.SaveChanges();
    }

    static void SeedMembers(DbContext db)
    {
        if (db.Set<Member>().Any())
            return;   // already seeded

        var basic = db.Set<Plan>().Single(p => p.Name == "Basic");
        var complete = db.Set<Plan>().Single(p => p.Name == "Complete");
        db.AddRange(
            new Member { Name = "Marta Silva", Email = "marta@example.com", PlanId = basic.Id },
            new Member { Name = "Paulo Souza", Email = "paulo@example.com", PlanId = complete.Id });
        db.SaveChanges();
    }

}