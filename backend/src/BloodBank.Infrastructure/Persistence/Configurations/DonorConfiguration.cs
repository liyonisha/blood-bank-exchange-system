using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class DonorConfiguration : IEntityTypeConfiguration<Donor>
{
    public void Configure(EntityTypeBuilder<Donor> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.UserId).HasMaxLength(450).IsRequired();
        builder.HasIndex(d => d.UserId).IsUnique();
        builder.Property(d => d.FullName).HasMaxLength(200).IsRequired();
        builder.Property(d => d.Phone).HasMaxLength(20).IsRequired();
        builder.Property(d => d.BloodType).HasConversion<string>().IsRequired();
        builder.Property(d => d.AvailabilityStatus).HasConversion<string>().IsRequired();
        builder.Property(d => d.PreferredNotificationChannel).HasConversion<string>().IsRequired();
        builder.HasIndex(d => d.BloodType);
        builder.HasIndex(d => d.AvailabilityStatus);
    }
}
