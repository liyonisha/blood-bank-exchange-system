using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class DonorAlertConfiguration : IEntityTypeConfiguration<DonorAlert>
{
    public void Configure(EntityTypeBuilder<DonorAlert> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Channel).HasConversion<string>().IsRequired();
        builder.Property(a => a.Response).HasConversion<string>().IsRequired();
        builder.HasIndex(a => a.DonorId);
        builder.HasIndex(a => a.SentAt);

        builder.HasOne(a => a.Donor).WithMany().HasForeignKey(a => a.DonorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
