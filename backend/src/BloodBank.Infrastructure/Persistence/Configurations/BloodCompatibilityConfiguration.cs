using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class BloodCompatibilityConfiguration : IEntityTypeConfiguration<BloodCompatibility>
{
    public void Configure(EntityTypeBuilder<BloodCompatibility> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.DonorBloodType).HasConversion<string>().IsRequired();
        builder.Property(c => c.RecipientBloodType).HasConversion<string>().IsRequired();
        builder.HasIndex(c => new { c.DonorBloodType, c.RecipientBloodType }).IsUnique();
    }
}
