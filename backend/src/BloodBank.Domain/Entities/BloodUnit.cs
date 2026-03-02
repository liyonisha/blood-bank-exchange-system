using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Events;

namespace BloodBank.Domain.Entities;

public class BloodUnit : BaseEntity
{
    public string BagSerialNumber { get; private set; } = string.Empty;
    public Guid HospitalId { get; private set; }
    public Guid? DonorId { get; private set; }
    public BloodType BloodType { get; private set; }
    public ComponentType ComponentType { get; private set; }
    public DateTime CollectedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public BloodUnitStatus Status { get; private set; } = BloodUnitStatus.Quarantine;
    public string? StorageLocation { get; private set; }
    public string? Notes { get; private set; }

    public Hospital? Hospital { get; private set; }
    public Donor? Donor { get; private set; }

    private BloodUnit() { }

    public static BloodUnit Create(string bagSerialNumber, Guid hospitalId, Guid? donorId,
        BloodType bloodType, ComponentType componentType, DateTime collectedAt, string? storageLocation = null, string? notes = null)
    {
        var expiresAt = componentType switch
        {
            ComponentType.Platelets => collectedAt.AddDays(7),
            ComponentType.Plasma => collectedAt.AddDays(365),
            ComponentType.RedBloodCells => collectedAt.AddDays(42),
            ComponentType.WholeBlood => collectedAt.AddDays(35),
            ComponentType.Cryoprecipitate => collectedAt.AddDays(365),
            _ => collectedAt.AddDays(42)
        };

        return new BloodUnit
        {
            BagSerialNumber = bagSerialNumber,
            HospitalId = hospitalId,
            DonorId = donorId,
            BloodType = bloodType,
            ComponentType = componentType,
            CollectedAt = collectedAt,
            ExpiresAt = expiresAt,
            StorageLocation = storageLocation,
            Notes = notes
        };
    }

    public void UpdateStatus(BloodUnitStatus status)
    {
        Status = status;
        SetUpdated();
    }

    public void MarkAsRecalled()
    {
        Status = BloodUnitStatus.Recalled;
        SetUpdated();
        AddDomainEvent(new BloodUnitRecalledEvent(Id, HospitalId, DonorId, BloodType));
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;
    public bool IsNearingExpiry(int daysThreshold = 3) =>
        DateTime.UtcNow.AddDays(daysThreshold) >= ExpiresAt && Status == BloodUnitStatus.Available;
}
