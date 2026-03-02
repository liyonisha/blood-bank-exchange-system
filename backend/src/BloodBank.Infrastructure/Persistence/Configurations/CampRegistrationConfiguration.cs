using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class CampRegistrationConfiguration : IEntityTypeConfiguration<CampRegistration>
{
    public void Configure(EntityTypeBuilder<CampRegistration> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.RegisteredByName).HasMaxLength(200).IsRequired();
        builder.Property(r => r.RegisteredByEmail).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Status).HasConversion<string>().IsRequired();

        builder.HasOne(r => r.Donor).WithMany().HasForeignKey(r => r.DonorId)
            .OnDelete(DeleteBehavior.SetNull).IsRequired(false);
    }
}
