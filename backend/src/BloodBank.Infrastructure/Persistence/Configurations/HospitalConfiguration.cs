using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class HospitalConfiguration : IEntityTypeConfiguration<Hospital>
{
    public void Configure(EntityTypeBuilder<Hospital> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Name).HasMaxLength(200).IsRequired();
        builder.Property(h => h.Address).HasMaxLength(300).IsRequired();
        builder.Property(h => h.City).HasMaxLength(100).IsRequired();
        builder.Property(h => h.ContactEmail).HasMaxLength(200).IsRequired();
        builder.Property(h => h.ContactPhone).HasMaxLength(20).IsRequired();
        builder.HasIndex(h => h.City);
        builder.HasIndex(h => h.RegionId);

        builder.HasMany(h => h.Inventory).WithOne(i => i.Hospital).HasForeignKey(i => i.HospitalId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(h => h.BloodRequests).WithOne(r => r.RequestingHospital)
            .HasForeignKey(r => r.RequestingHospitalId).OnDelete(DeleteBehavior.Restrict);
    }
}
