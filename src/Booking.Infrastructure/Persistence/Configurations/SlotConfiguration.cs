using Booking.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Booking.Infrastructure.Persistence.Configurations;

public class SlotConfiguration : IEntityTypeConfiguration<Slot>
{
    public void Configure(EntityTypeBuilder<Slot> builder)
    {
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(10)
        .IsConcurrencyToken();  // UPDATE ... WHERE ID = :id AND STATUS = <the value we read>
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_SLOTS_STATUS", "STATUS IN (''Available'', ''Booked'', ''Blocked'')"));
        builder.HasIndex(s => new { s.DoctorId, s.StartsAt }).IsUnique();
        builder.HasIndex(s => new { s.DoctorId, s.StartsAt, s.Status });

        builder.HasOne(s => s.Doctor)
            .WithMany()
            .HasForeignKey(s => s.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}