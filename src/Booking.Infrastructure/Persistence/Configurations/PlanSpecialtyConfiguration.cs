using Booking.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Booking.Infrastructure.Persistence.Configurations;

public class PlanSpecialtyConfiguration : IEntityTypeConfiguration<PlanSpecialty>
{
    public void Configure(EntityTypeBuilder<PlanSpecialty> builder)
    {
        builder.HasKey(ps => new { ps.PlanId, ps.SpecialtyId });
    }
}