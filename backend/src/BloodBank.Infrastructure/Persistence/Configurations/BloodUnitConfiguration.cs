using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class BloodUnitConfiguration : IEntityTypeConfiguration<BloodUnit>
{
    public void Configure(EntityTypeBuilder<BloodUnit> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.BagSerialNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(u => u.BagSerialNumber).IsUnique();
        builder.Property(u => u.BloodType).HasConversion<string>().IsRequired();
        builder.Property(u => u.ComponentType).HasConversion<string>().IsRequired();
        builder.Property(u => u.Status).HasConversion<string>().IsRequired();
        builder.Property(u => u.StorageLocation).HasMaxLength(100);
        builder.Property(u => u.Notes).HasMaxLength(500);
        builder.HasIndex(u => u.HospitalId);
        builder.HasIndex(u => u.Status);
        builder.HasIndex(u => u.ExpiresAt);

        builder.HasOne(u => u.Hospital).WithMany().HasForeignKey(u => u.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(u => u.Donor).WithMany().HasForeignKey(u => u.DonorId)
            .OnDelete(DeleteBehavior.SetNull).IsRequired(false);
    }
}
