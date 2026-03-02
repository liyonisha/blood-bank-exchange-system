using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class BloodRequest : BaseEntity
{
    public Guid RequestingHospitalId { get; private set; }
    public BloodType BloodType { get; private set; }
    public ComponentType ComponentType { get; private set; }
    public int UnitsNeeded { get; private set; }
    public int UnitsFulfilled { get; private set; }
    public PriorityLevel PriorityLevel { get; private set; }
    public BloodRequestStatus Status { get; private set; } = BloodRequestStatus.Pending;

    public Hospital? RequestingHospital { get; private set; }

    private readonly List<BloodExchangeOffer> _offers = new();
    public IReadOnlyCollection<BloodExchangeOffer> Offers => _offers.AsReadOnly();

    private readonly List<DonorAlert> _donorAlerts = new();
    public IReadOnlyCollection<DonorAlert> DonorAlerts => _donorAlerts.AsReadOnly();

    private BloodRequest() { }

    public static BloodRequest Create(Guid requestingHospitalId, BloodType bloodType,
        ComponentType componentType, int unitsNeeded, PriorityLevel priorityLevel)
    {
        return new BloodRequest
        {
            RequestingHospitalId = requestingHospitalId,
            BloodType = bloodType,
            ComponentType = componentType,
            UnitsNeeded = unitsNeeded,
            PriorityLevel = priorityLevel
        };
    }

    public void AddFulfilledUnits(int units)
    {
        UnitsFulfilled += units;
        Status = UnitsFulfilled >= UnitsNeeded
            ? BloodRequestStatus.Fulfilled
            : BloodRequestStatus.PartiallyFulfilled;
        SetUpdated();
    }

    public void Cancel()
    {
        Status = BloodRequestStatus.Cancelled;
        SetUpdated();
    }

    public void UpdatePriority(PriorityLevel level)
    {
        PriorityLevel = level;
        SetUpdated();
    }

    public bool IsActive() => Status == BloodRequestStatus.Pending || Status == BloodRequestStatus.PartiallyFulfilled;
}
