using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Events;

public record BloodTransferCompletedEvent(
    Guid TransferId,
    Guid FromHospitalId,
    Guid ToHospitalId,
    BloodType BloodType,
    ComponentType ComponentType,
    int UnitsTransferred) : DomainEventBase;
