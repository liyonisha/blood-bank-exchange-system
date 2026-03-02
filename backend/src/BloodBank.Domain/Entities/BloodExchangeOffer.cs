using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class BloodExchangeOffer : BaseEntity
{
    public Guid BloodRequestId { get; private set; }
    public Guid OfferingHospitalId { get; private set; }
    public int UnitsOffered { get; private set; }
    public ExchangeOfferStatus Status { get; private set; } = ExchangeOfferStatus.Pending;

    public BloodRequest? BloodRequest { get; private set; }
    public Hospital? OfferingHospital { get; private set; }

    private BloodExchangeOffer() { }

    public static BloodExchangeOffer Create(Guid bloodRequestId, Guid offeringHospitalId, int unitsOffered)
    {
        return new BloodExchangeOffer
        {
            BloodRequestId = bloodRequestId,
            OfferingHospitalId = offeringHospitalId,
            UnitsOffered = unitsOffered
        };
    }

    public void Accept()
    {
        Status = ExchangeOfferStatus.Accepted;
        SetUpdated();
    }

    public void Reject()
    {
        Status = ExchangeOfferStatus.Rejected;
        SetUpdated();
    }

    public void Complete()
    {
        Status = ExchangeOfferStatus.Completed;
        SetUpdated();
    }
}
