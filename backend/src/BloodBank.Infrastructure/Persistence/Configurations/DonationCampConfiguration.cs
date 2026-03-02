using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class DonationCampConfiguration : IEntityTypeConfiguration<DonationCamp>
{
    public void Configure(EntityTypeBuilder<DonationCamp> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Title).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Location).HasMaxLength(300).IsRequired();
        builder.HasIndex(c => c.EventDate);

        builder.HasOne(c => c.Hospital).WithMany().HasForeignKey(c => c.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.Registrations).WithOne(r => r.DonationCamp).HasForeignKey(r => r.DonationCampId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
