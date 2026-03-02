using BloodBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodBank.Infrastructure.Persistence.Configurations;

public class DonationAppointmentConfiguration : IEntityTypeConfiguration<DonationAppointment>
{
    public void Configure(EntityTypeBuilder<DonationAppointment> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Status).HasConversion<string>().IsRequired();
        builder.Property(a => a.BloodPressure).HasMaxLength(20);
        builder.Property(a => a.Notes).HasMaxLength(500);
        builder.HasIndex(a => a.DonorId);
        builder.HasIndex(a => a.ScheduledAt);

        builder.HasOne(a => a.Donor).WithMany().HasForeignKey(a => a.DonorId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Hospital).WithMany().HasForeignKey(a => a.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.BloodRequest).WithMany().HasForeignKey(a => a.BloodRequestId)
            .OnDelete(DeleteBehavior.SetNull).IsRequired(false);
    }
}
