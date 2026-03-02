using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class BloodTransfer : BaseEntity
{
    public Guid FromHospitalId { get; private set; }
    public Guid ToHospitalId { get; private set; }
    public Guid BloodExchangeOfferId { get; private set; }
    public BloodType BloodType { get; private set; }
    public ComponentType ComponentType { get; private set; }
    public int UnitsTransferred { get; private set; }
    public DateTime TransferredAt { get; private set; }
    public bool CrossMatchConfirmed { get; private set; }
    public string? Notes { get; private set; }

    public Hospital? FromHospital { get; private set; }
    public Hospital? ToHospital { get; private set; }
    public BloodExchangeOffer? BloodExchangeOffer { get; private set; }

    private BloodTransfer() { }

    public static BloodTransfer Create(Guid fromHospitalId, Guid toHospitalId,
        Guid offerId, BloodType bloodType, ComponentType componentType,
        int unitsTransferred, string? notes = null)
    {
        return new BloodTransfer
        {
            FromHospitalId = fromHospitalId,
            ToHospitalId = toHospitalId,
            BloodExchangeOfferId = offerId,
            BloodType = bloodType,
            ComponentType = componentType,
            UnitsTransferred = unitsTransferred,
            TransferredAt = DateTime.UtcNow,
            Notes = notes
        };
    }

    public void ConfirmCrossMatch()
    {
        CrossMatchConfirmed = true;
        SetUpdated();
    }
}
