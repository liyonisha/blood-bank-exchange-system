using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class BloodExchangeOfferConfiguration : IEntityTypeConfiguration<BloodExchangeOffer>
{
    public void Configure(EntityTypeBuilder<BloodExchangeOffer> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Status).HasConversion<string>().IsRequired();

        builder.HasOne(o => o.OfferingHospital).WithMany().HasForeignKey(o => o.OfferingHospitalId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
