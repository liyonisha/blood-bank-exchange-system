using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class DonationAppointment : BaseEntity
{
    public Guid DonorId { get; private set; }
    public Guid HospitalId { get; private set; }
    public Guid? BloodRequestId { get; private set; }
    public DateTime ScheduledAt { get; private set; }
    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Booked;
    public double? HemoglobinLevel { get; private set; }
    public string? BloodPressure { get; private set; }
    public int? UnitsCollected { get; private set; }
    public string? Notes { get; private set; }

    public Donor? Donor { get; private set; }
    public Hospital? Hospital { get; private set; }
    public BloodRequest? BloodRequest { get; private set; }

    private DonationAppointment() { }

    public static DonationAppointment Create(Guid donorId, Guid hospitalId,
        DateTime scheduledAt, Guid? bloodRequestId = null)
    {
        return new DonationAppointment
        {
            DonorId = donorId,
            HospitalId = hospitalId,
            BloodRequestId = bloodRequestId,
            ScheduledAt = scheduledAt
        };
    }

    public void Complete(double hemoglobin, string bloodPressure, int unitsCollected, string? notes = null)
    {
        Status = AppointmentStatus.Completed;
        HemoglobinLevel = hemoglobin;
        BloodPressure = bloodPressure;
        UnitsCollected = unitsCollected;
        Notes = notes;
        SetUpdated();
    }

    public void Reschedule(Guid hospitalId, DateTime scheduledAt)
    {
        if (Status != AppointmentStatus.Booked)
            throw new InvalidOperationException("Only booked appointments can be rescheduled.");
        HospitalId = hospitalId;
        ScheduledAt = scheduledAt;
        SetUpdated();
    }

    public void Cancel() { Status = AppointmentStatus.Cancelled; SetUpdated(); }
    public void MarkNoShow() { Status = AppointmentStatus.NoShow; SetUpdated(); }
}
