using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class BloodRequestConfiguration : IEntityTypeConfiguration<BloodRequest>
{
    public void Configure(EntityTypeBuilder<BloodRequest> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.BloodType).HasConversion<string>().IsRequired();
        builder.Property(r => r.ComponentType).HasConversion<string>().IsRequired();
        builder.Property(r => r.PriorityLevel).HasConversion<string>().IsRequired();
        builder.Property(r => r.Status).HasConversion<string>().IsRequired();
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.RequestingHospitalId);

        builder.HasMany(r => r.Offers).WithOne(o => o.BloodRequest).HasForeignKey(o => o.BloodRequestId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(r => r.DonorAlerts).WithOne(a => a.BloodRequest).HasForeignKey(a => a.BloodRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
