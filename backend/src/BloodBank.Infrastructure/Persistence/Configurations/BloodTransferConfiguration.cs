using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class BloodTransferConfiguration : IEntityTypeConfiguration<BloodTransfer>
{
    public void Configure(EntityTypeBuilder<BloodTransfer> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.BloodType).HasConversion<string>().IsRequired();
        builder.Property(t => t.ComponentType).HasConversion<string>().IsRequired();
        builder.Property(t => t.Notes).HasMaxLength(500);
        builder.HasIndex(t => t.TransferredAt);

        builder.HasOne(t => t.FromHospital).WithMany().HasForeignKey(t => t.FromHospitalId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.ToHospital).WithMany().HasForeignKey(t => t.ToHospitalId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.BloodExchangeOffer).WithMany().HasForeignKey(t => t.BloodExchangeOfferId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
