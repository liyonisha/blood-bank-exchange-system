using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Events;

public record BloodShortageDetectedEvent(
    Guid HospitalId,
    BloodType BloodType,
    ComponentType ComponentType,
    int CurrentUnits,
    int Threshold) : DomainEventBase;
