using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class BloodInventoryConfiguration : IEntityTypeConfiguration<BloodInventory>
{
    public void Configure(EntityTypeBuilder<BloodInventory> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.BloodType).HasConversion<string>().IsRequired();
        builder.Property(i => i.ComponentType).HasConversion<string>().IsRequired();
        builder.HasIndex(i => new { i.HospitalId, i.BloodType, i.ComponentType }).IsUnique();
    }
}
