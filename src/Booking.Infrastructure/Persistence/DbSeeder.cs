using Booking.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Persistence;

public static class DbSeeder
{
    public static void Seed(DbContext db)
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
}