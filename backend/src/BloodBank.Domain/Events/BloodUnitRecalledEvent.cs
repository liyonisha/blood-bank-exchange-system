using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Events;

public record BloodUnitRecalledEvent(
    Guid BloodUnitId,
    Guid HospitalId,
    Guid? DonorId,
    BloodType BloodType) : DomainEventBase;
