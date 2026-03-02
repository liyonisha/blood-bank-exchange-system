using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Events;

namespace BloodBank.Domain.Entities;

public class BloodInventory : BaseEntity
{
    public Guid HospitalId { get; private set; }
    public BloodType BloodType { get; private set; }
    public ComponentType ComponentType { get; private set; }
    public int QuantityUnits { get; private set; }
    public int MinimumThreshold { get; private set; }
    public DateTime LastUpdated { get; private set; } = DateTime.UtcNow;

    public Hospital? Hospital { get; private set; }

    private BloodInventory() { }

    public static BloodInventory Create(Guid hospitalId, BloodType bloodType,
        ComponentType componentType, int minimumThreshold)
    {
        return new BloodInventory
        {
            HospitalId = hospitalId,
            BloodType = bloodType,
            ComponentType = componentType,
            QuantityUnits = 0,
            MinimumThreshold = minimumThreshold
        };
    }

    public void AddUnits(int units)
    {
        QuantityUnits += units;
        LastUpdated = DateTime.UtcNow;
        SetUpdated();
    }

    public bool DeductUnits(int units)
    {
        if (QuantityUnits < units) return false;
        QuantityUnits -= units;
        LastUpdated = DateTime.UtcNow;
        SetUpdated();

        if (IsBelowThreshold())
            AddDomainEvent(new BloodShortageDetectedEvent(HospitalId, BloodType, ComponentType, QuantityUnits, MinimumThreshold));

        return true;
    }

    public bool IsBelowThreshold() => QuantityUnits < MinimumThreshold;

    public void UpdateThreshold(int threshold)
    {
        MinimumThreshold = threshold;
        SetUpdated();
    }
}
